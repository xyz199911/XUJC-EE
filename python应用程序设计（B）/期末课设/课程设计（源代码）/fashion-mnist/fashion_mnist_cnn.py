"""Fashion MNIST 选做部分：卷积神经网络（CNN）分类。

结构（与 README 选做要求一致）：
    conv(1→32, 3×3) → ReLU → MaxPool2d(2) → conv(32→64, 3×3) → ReLU → MaxPool2d(2)
    → Flatten(64×7×7=3136) → fc(3136→128) → ReLU → fc(128→10)

运行：
    uv run fashion_mnist_cnn.py --epochs 10
"""

from __future__ import annotations

import argparse
import json
import time
from pathlib import Path

import torch
import torch.nn as nn
import torch.optim as optim

from fashion_mnist import FASHION_LABELS, load_dataloaders, save_model, set_seed


class CNN(nn.Module):
    """两层卷积 + 两层全连接的小型卷积网络。

    输入 [B, 1, 28, 28]：
      conv1(1→32, padding=1) → ReLU → MaxPool(2) 得到 [B, 32, 14, 14]
      conv2(32→64, padding=1) → ReLU → MaxPool(2) 得到 [B, 64, 7, 7]
      Flatten 得到 [B, 3136] → fc1(3136→128) → ReLU → fc2(128→10) 输出 logits
    """

    def __init__(self):
        super().__init__()
        self.conv1 = nn.Conv2d(1, 32, kernel_size=3, padding=1)
        self.conv2 = nn.Conv2d(32, 64, kernel_size=3, padding=1)
        self.pool = nn.MaxPool2d(kernel_size=2, stride=2)
        self.relu = nn.ReLU()
        self.flatten = nn.Flatten()
        self.fc1 = nn.Linear(64 * 7 * 7, 128)
        self.fc2 = nn.Linear(128, 10)

    def forward(self, x):
        x = self.pool(self.relu(self.conv1(x)))
        x = self.pool(self.relu(self.conv2(x)))
        x = self.flatten(x)
        x = self.relu(self.fc1(x))
        x = self.fc2(x)
        return x


@torch.no_grad()
def evaluate_with_confusion(model, test_loader, device):
    """返回测试集准确率（%）与 10×10 混淆矩阵（行=真实类别，列=预测类别）。"""
    model.eval()
    confusion = torch.zeros(10, 10, dtype=torch.int64)
    correct = 0
    total = 0
    for images, labels in test_loader:
        images, labels = images.to(device), labels.to(device)
        outputs = model(images)
        _, predicted = torch.max(outputs, 1)
        for t, p in zip(labels.cpu().tolist(), predicted.cpu().tolist()):
            confusion[t, p] += 1
        correct += (predicted == labels).sum().item()
        total += labels.size(0)
    accuracy = 100.0 * correct / total
    return accuracy, confusion


def main():
    parser = argparse.ArgumentParser(description="Fashion MNIST 选做 CNN 分类")
    parser.add_argument("--epochs", type=int, default=10)
    parser.add_argument("--batch-size", type=int, default=64)
    parser.add_argument("--data-root", default="./data")
    parser.add_argument("--save-path", default="checkpoints/cnn_model.pth")
    parser.add_argument("--seed", type=int, default=42)
    parser.add_argument("--lr", type=float, default=0.01)
    parser.add_argument("--momentum", type=float, default=0.9)
    parser.add_argument("--metrics-path", default="outputs/cnn_metrics.json")
    args = parser.parse_args()

    set_seed(args.seed)
    device = torch.device("cuda:0" if torch.cuda.is_available() else "cpu")
    print(f"使用设备: {device}")

    train_loader, test_loader = load_dataloaders(args.batch_size, args.data_root)

    model = CNN().to(device)
    criterion = nn.CrossEntropyLoss()
    optimizer = optim.SGD(model.parameters(), lr=args.lr, momentum=args.momentum)
    num_params = sum(p.numel() for p in model.parameters() if p.requires_grad)
    print(model)
    print(f"可训练参数量: {num_params:,}")

    epoch_losses = []
    epoch_accs = []
    history = []
    start = time.time()
    for epoch in range(args.epochs):
        t0 = time.time()
        model.train()
        running_loss = 0.0
        total_loss = 0.0
        num_batches = 0
        for i, (inputs, labels) in enumerate(train_loader):
            inputs, labels = inputs.to(device), labels.to(device)
            optimizer.zero_grad()
            outputs = model(inputs)
            loss = criterion(outputs, labels)
            loss.backward()
            optimizer.step()

            running_loss += loss.item()
            total_loss += loss.item()
            num_batches += 1
            if (i + 1) % 200 == 0:
                print(f"Epoch [{epoch + 1}/{args.epochs}], Step [{i + 1}/{len(train_loader)}], "
                      f"Loss: {running_loss / 200:.4f}")
                running_loss = 0.0

        train_loss = total_loss / num_batches
        accuracy, _ = evaluate_with_confusion(model, test_loader, device)
        elapsed = time.time() - t0
        epoch_losses.append(train_loss)
        epoch_accs.append(accuracy)
        history.append({
            "epoch": epoch + 1,
            "train_loss": round(train_loss, 4),
            "test_accuracy": round(accuracy, 2),
            "seconds": round(elapsed, 1),
        })
        print(f"Epoch [{epoch + 1}/{args.epochs}] 训练损失: {train_loss:.4f} "
              f"测试准确率: {accuracy:.2f}% 用时: {elapsed:.1f}s")

    total_time = time.time() - start
    final_accuracy, confusion = evaluate_with_confusion(model, test_loader, device)
    per_class = []
    for c in range(10):
        class_total = int(confusion[c].sum().item())
        class_correct = int(confusion[c, c].item())
        per_class.append({
            "label": FASHION_LABELS[c],
            "accuracy": round(100.0 * class_correct / class_total, 2) if class_total else 0.0,
        })

    Path(args.save_path).parent.mkdir(parents=True, exist_ok=True)
    save_model(model, args.save_path)
    print(f"模型已保存至: {args.save_path}")

    metrics = {
        "model": "CNN",
        "device": str(device),
        "seed": args.seed,
        "epochs": args.epochs,
        "batch_size": args.batch_size,
        "optimizer": f"SGD(lr={args.lr}, momentum={args.momentum})",
        "num_params": num_params,
        "history": history,
        "epoch_losses": [round(x, 4) for x in epoch_losses],
        "epoch_accuracies": [round(x, 2) for x in epoch_accs],
        "final_accuracy": round(final_accuracy, 2),
        "total_train_seconds": round(total_time, 1),
        "per_class_accuracy": per_class,
        "confusion_matrix": confusion.tolist(),
    }
    Path(args.metrics_path).parent.mkdir(parents=True, exist_ok=True)
    Path(args.metrics_path).write_text(json.dumps(metrics, ensure_ascii=False, indent=2), encoding="utf-8")

    # 重新加载验证：与 SimpleNN 相同的保存 / 加载流程
    loaded = CNN()
    loaded.load_state_dict(torch.load(args.save_path, map_location="cpu"))
    loaded.to(device).eval()
    loaded_accuracy, _ = evaluate_with_confusion(loaded, test_loader, device)
    print(f"CNN 最终测试准确率: {final_accuracy:.2f}%")
    print(f"重新加载后的准确率: {loaded_accuracy:.2f}%")
    print(f"训练总用时: {total_time:.1f}s")


if __name__ == "__main__":
    main()
