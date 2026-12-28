"""Fashion MNIST 图像分类课程设计。

本文件在课程模板的基础上补全了全部 9 处待实现代码：
数据加载与归一化、三层全连接网络、训练循环、测试评测以及模型保存 / 加载。

运行：
    uv run fashion_mnist.py
"""

from __future__ import annotations

import argparse
from pathlib import Path

import matplotlib
import matplotlib.font_manager as fm
import matplotlib.pyplot as plt
import torch
import torch.nn as nn
import torch.optim as optim
import torchvision
import torchvision.transforms as transforms
from torch.utils.data import DataLoader


def setup_zh_font():
    """把可用的中文字体设为 matplotlib 默认字体，避免中文标签显示为方框/告警。"""
    candidates = [
        "PingFang SC", "Heiti SC", "Arial Unicode MS", "Songti SC",
        "Hiragino Sans GB", "WenQuanYi Zen Hei", "Noto Sans CJK SC",
        "Microsoft YaHei", "SimHei",
    ]
    installed = {f.name for f in fm.fontManager.ttflist}
    for name in candidates:
        if name in installed:
            plt.rcParams["font.family"] = name
            plt.rcParams["axes.unicode_minus"] = False
            return name
    return None


setup_zh_font()

# Fashion MNIST 的 10 个类别（按类别索引排序）。
FASHION_LABELS = [
    "T恤/上衣", "裤子", "套头衫", "连衣裙", "外套",
    "凉鞋", "衬衫", "运动鞋", "包", "短靴",
]


def set_seed(seed: int = 42) -> None:
    """固定随机种子，保证参数初始化与数据打乱顺序可复现。"""
    torch.manual_seed(seed)
    if torch.cuda.is_available():
        torch.cuda.manual_seed_all(seed)


# --------------------------------------------------------------------------
# 步骤 1：加载数据
# --------------------------------------------------------------------------

def load_dataloaders(batch_size: int, data_root: str = "./data"):
    """构建 FashionMNIST 训练 / 测试 DataLoader。

    - transform：ToTensor() 把 PIL 图转为 [1, 28, 28]、范围 [0, 1] 的张量，
      再按 FashionMNIST 的标准统计量 mean=0.2860、std=0.3530 归一化。
    - 训练集 shuffle=True 打乱样本顺序，测试集 shuffle=False 保持固定顺序。
    """
    # 1) 定义 transform：Compose + ToTensor + Normalize
    transform = transforms.Compose([
        transforms.ToTensor(),
        transforms.Normalize((0.2860,), (0.3530,)),
    ])

    # 2) 创建训练集 / 测试集（download=True 表示本地无数据时自动下载）
    train_dataset = torchvision.datasets.FashionMNIST(
        root=data_root, train=True, download=True, transform=transform
    )
    test_dataset = torchvision.datasets.FashionMNIST(
        root=data_root, train=False, download=True, transform=transform
    )

    # 3) 创建 DataLoader：训练集打乱，测试集不打乱
    train_loader = DataLoader(train_dataset, batch_size=batch_size, shuffle=True)
    test_loader = DataLoader(test_dataset, batch_size=batch_size, shuffle=False)
    return train_loader, test_loader


# --------------------------------------------------------------------------
# 步骤 2：可视化样例（已给出，无需修改）
# --------------------------------------------------------------------------

def show_images(images, labels, rows=2, cols=5):
    fig, axes = plt.subplots(rows, cols, figsize=(10, 4 * rows))
    axes = axes.flatten()
    for i in range(min(len(images), rows * cols)):
        axes[i].imshow(images[i].reshape(28, 28), cmap="gray")
        axes[i].set_title(FASHION_LABELS[labels[i]])
        axes[i].axis("off")
    plt.tight_layout()
    plt.show()


# --------------------------------------------------------------------------
# 步骤 3：定义模型
# --------------------------------------------------------------------------

class SimpleNN(nn.Module):
    """前馈网络：三个全连接层。

    输入：784 维（28×28）向量；输出：10 个类别得分（logits）。
    """

    def __init__(self):
        super().__init__()
        # 4) 补齐模型结构：Flatten 把 28×28 展平为 784；
        #    两层隐藏层使用 ReLU；输出层不加激活（直接输出 logits）。
        self.flatten = nn.Flatten()
        self.fc1 = nn.Linear(784, 128)
        self.relu = nn.ReLU()
        self.fc2 = nn.Linear(128, 64)
        self.fc3 = nn.Linear(64, 10)

    def forward(self, x):
        # 5) 前向传播：把 x 依次经过各层，返回 10 维 logits
        x = self.flatten(x)
        x = self.relu(self.fc1(x))
        x = self.relu(self.fc2(x))
        x = self.fc3(x)
        return x


# --------------------------------------------------------------------------
# 步骤 4：训练循环
# --------------------------------------------------------------------------

def train(model, train_loader, num_epochs, device):
    criterion = nn.CrossEntropyLoss()
    optimizer = optim.SGD(model.parameters(), lr=0.01, momentum=0.9)

    train_losses = []
    for epoch in range(num_epochs):
        running_loss = 0.0
        for i, (inputs, labels) in enumerate(train_loader):
            inputs, labels = inputs.to(device), labels.to(device)

            # 6) 一个训练 step：清空梯度 → 前向 → 损失 → 反向传播 → 更新参数
            optimizer.zero_grad()
            outputs = model(inputs)
            loss = criterion(outputs, labels)
            loss.backward()
            optimizer.step()

            running_loss += loss.item()
            if (i + 1) % 100 == 0:
                avg = running_loss / 100
                print(f"Epoch [{epoch + 1}/{num_epochs}], "
                      f"Step [{i + 1}/{len(train_loader)}], Loss: {avg:.4f}")
                train_losses.append(avg)
                running_loss = 0.0

    print("训练完成!")
    return train_losses


# --------------------------------------------------------------------------
# 步骤 5：评估准确率
# --------------------------------------------------------------------------

def evaluate(model, test_loader, device):
    """在测试集上计算准确率（%），并打印。"""
    # 7) 评测：model.eval() 切换到评测模式；torch.no_grad() 关闭梯度计算；
    #    用 torch.max 取每行最大得分对应的类别，累计 correct / total。
    model.eval()
    correct = 0
    total = 0
    with torch.no_grad():
        for images, labels in test_loader:
            images, labels = images.to(device), labels.to(device)
            outputs = model(images)
            _, predicted = torch.max(outputs.data, 1)
            total += labels.size(0)
            correct += (predicted == labels).sum().item()

    accuracy = 100.0 * correct / total
    print(f"测试集准确率: {accuracy:.2f}%")
    return accuracy


# --------------------------------------------------------------------------
# 步骤 6：保存 / 加载模型
# --------------------------------------------------------------------------

def save_model(model, path: str):
    # 8) 只保存模型参数（state_dict），不保存网络结构
    Path(path).parent.mkdir(parents=True, exist_ok=True)
    torch.save(model.state_dict(), path)


def load_model(model, path: str):
    # 9) 先建好同结构模型，再把参数加载进去
    state_dict = torch.load(path, map_location="cpu")
    model.load_state_dict(state_dict)


# --------------------------------------------------------------------------
# 入口
# --------------------------------------------------------------------------

def main():
    parser = argparse.ArgumentParser(description="Fashion MNIST 分类")
    parser.add_argument("--epochs", type=int, default=5)
    parser.add_argument("--batch-size", type=int, default=64)
    parser.add_argument("--data-root", default="./data")
    parser.add_argument("--save-path", default="checkpoints/fashion_model.pth")
    parser.add_argument("--seed", type=int, default=42, help="随机种子（默认 42）")
    parser.add_argument("--no-plots", action="store_true", help="跳过弹窗（无显示环境）")
    args = parser.parse_args()

    set_seed(args.seed)

    device = torch.device("cuda:0" if torch.cuda.is_available() else "cpu")
    print(f"使用设备: {device}")

    train_loader, test_loader = load_dataloaders(args.batch_size, args.data_root)

    if not args.no_plots:
        images, labels = next(iter(train_loader))
        show_images(images[:10], labels[:10])

    model = SimpleNN()
    print(model)
    model.to(device)

    train_losses = train(model, train_loader, args.epochs, device)

    evaluate(model, test_loader, device)

    Path(args.save_path).parent.mkdir(exist_ok=True)
    save_model(model, args.save_path)

    loaded = SimpleNN()
    load_model(loaded, args.save_path)
    loaded.to(device).eval()
    print("重新加载后的准确率: %.2f%%" % evaluate(loaded, test_loader, device))


if __name__ == "__main__":
    main()
