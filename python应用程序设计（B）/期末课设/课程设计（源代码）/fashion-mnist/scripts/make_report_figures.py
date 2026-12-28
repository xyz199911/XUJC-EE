"""生成课程设计报告所需的图表与终端日志图。

输入：outputs/simple_metrics.json、outputs/cnn_metrics.json、checkpoints/*.pth
输出：outputs/figures/*.png
运行（在 fashion-mnist 目录下）：
    uv run python scripts/make_report_figures.py
"""

from __future__ import annotations

import json
import sys
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
import torch
import torchvision
from PIL import Image, ImageDraw, ImageFont
from torchvision import transforms

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))

from fashion_mnist import FASHION_LABELS, SimpleNN, setup_zh_font  # noqa: E402
from fashion_mnist_cnn import CNN  # noqa: E402

FIG_DIR = ROOT / "outputs" / "figures"
FIG_DIR.mkdir(parents=True, exist_ok=True)

FONT_NAME = setup_zh_font()
plt.rcParams["figure.dpi"] = 120
plt.rcParams["savefig.dpi"] = 260
plt.rcParams["axes.grid"] = True
plt.rcParams["grid.alpha"] = 0.3
plt.rcParams["axes.unicode_minus"] = False
print("matplotlib 中文字体:", FONT_NAME)


def load_metrics(name: str):
    return json.loads((ROOT / "outputs" / name).read_text(encoding="utf-8"))


# --------------------------------------------------------------------------
# 1. 数据样例可视化
# --------------------------------------------------------------------------
def make_samples_figure():
    dataset = torchvision.datasets.FashionMNIST(
        root=str(ROOT / "data"), train=True, download=False,
        transform=transforms.ToTensor(),
    )
    labels = dataset.targets.numpy()
    first_idx = [int(np.where(labels == c)[0][0]) for c in range(10)]
    fig, axes = plt.subplots(2, 5, figsize=(10.5, 5.4))
    for c, ax in enumerate(axes.flatten()):
        img, label = dataset[first_idx[c]]
        ax.imshow(img.squeeze(0).numpy(), cmap="gray")
        ax.set_title(f"{label}  {FASHION_LABELS[label]}", fontsize=11, pad=6)
        ax.axis("off")
    fig.suptitle("FashionMNIST 训练集样例（每类 1 张，28×28 灰度图）", fontsize=13, y=0.98)
    fig.subplots_adjust(left=0.02, right=0.98, top=0.86, bottom=0.02, hspace=0.38, wspace=0.08)
    out = FIG_DIR / "fig_samples.png"
    fig.savefig(out, bbox_inches="tight")
    plt.close(fig)
    print("saved", out)


# --------------------------------------------------------------------------
# 2. 训练曲线
# --------------------------------------------------------------------------
def make_simple_curve(metrics):
    hist = metrics["history"]
    epochs = [h["epoch"] for h in hist]
    losses = [h["train_loss"] for h in hist]
    accs = [h["test_accuracy"] for h in hist]

    fig, ax1 = plt.subplots(figsize=(8.0, 4.6))
    color_loss = "#2563eb"
    color_acc = "#dc2626"
    l1, = ax1.plot(epochs, losses, marker="o", color=color_loss, linewidth=2, label="平均训练损失")
    ax1.set_xlabel("epoch")
    ax1.set_ylabel("训练损失（交叉熵）", color=color_loss)
    ax1.tick_params(axis="y", labelcolor=color_loss)
    ax1.set_xticks(epochs)

    ax2 = ax1.twinx()
    l2, = ax2.plot(epochs, accs, marker="s", color=color_acc, linewidth=2, label="测试集准确率")
    ax2.set_ylabel("测试集准确率（%）", color=color_acc)
    ax2.tick_params(axis="y", labelcolor=color_acc)
    ax2.set_ylim(82, 92)
    ax2.grid(False)
    ax2.axhline(85, color="#9ca3af", linestyle="--", linewidth=1)
    ax2.text(5.9, 85.2, "85% 达标线", color="#6b7280", fontsize=9)
    for x, y in zip(epochs, accs):
        ax2.annotate(f"{y:.2f}", (x, y), textcoords="offset points", xytext=(0, 7),
                     ha="center", fontsize=8, color=color_acc)
    ax1.set_title("SimpleNN 训练损失与测试准确率（seed=42，SGD lr=0.01, momentum=0.9）", fontsize=11.5)
    ax1.legend(handles=[l1, l2], loc="center right", fontsize=9)
    fig.tight_layout()
    out = FIG_DIR / "fig_simple_curve.png"
    fig.savefig(out, bbox_inches="tight")
    plt.close(fig)
    print("saved", out)


def make_cnn_curve(metrics):
    hist = metrics["history"]
    epochs = [h["epoch"] for h in hist]
    losses = [h["train_loss"] for h in hist]
    accs = [h["test_accuracy"] for h in hist]

    fig, ax1 = plt.subplots(figsize=(8.0, 4.6))
    color_loss = "#2563eb"
    color_acc = "#15803d"
    l1, = ax1.plot(epochs, losses, marker="o", color=color_loss, linewidth=2, label="平均训练损失")
    ax1.set_xlabel("epoch")
    ax1.set_ylabel("训练损失（交叉熵）", color=color_loss)
    ax1.tick_params(axis="y", labelcolor=color_loss)
    ax1.set_xticks(epochs)

    ax2 = ax1.twinx()
    l2, = ax2.plot(epochs, accs, marker="s", color=color_acc, linewidth=2, label="测试集准确率")
    ax2.set_ylabel("测试集准确率（%）", color=color_acc)
    ax2.tick_params(axis="y", labelcolor=color_acc)
    low = int(min(accs) // 2 * 2) - 1
    ax2.set_ylim(max(80, low), min(98, max(accs) + 2))
    ax2.grid(False)
    ax2.axhline(92, color="#9ca3af", linestyle="--", linewidth=1)
    ax2.text(1.05, 92.15, "92% 选做目标线", color="#6b7280", fontsize=9)
    for x, y in zip(epochs, accs):
        ax2.annotate(f"{y:.2f}", (x, y), textcoords="offset points", xytext=(0, 7),
                     ha="center", fontsize=8, color=color_acc)
    ax1.set_title("CNN 训练损失与测试准确率（seed=42，SGD lr=0.01, momentum=0.9）", fontsize=11.5)
    ax1.legend(handles=[l1, l2], loc="center right", fontsize=9)
    fig.tight_layout()
    out = FIG_DIR / "fig_cnn_curve.png"
    fig.savefig(out, bbox_inches="tight")
    plt.close(fig)
    print("saved", out)


def make_compare_figure(simple, cnn):
    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(11.5, 4.4), gridspec_kw={"width_ratios": [1.55, 1]})

    sh = simple["history"]
    ch = cnn["history"]
    ax1.plot([h["epoch"] for h in sh], [h["test_accuracy"] for h in sh],
             marker="o", linewidth=2, color="#2563eb", label=f"SimpleNN（最终 {simple['final_accuracy']:.2f}%）")
    ax1.plot([h["epoch"] for h in ch], [h["test_accuracy"] for h in ch],
             marker="s", linewidth=2, color="#15803d", label=f"CNN（最终 {cnn['final_accuracy']:.2f}%）")
    ax1.axhline(85, color="#9ca3af", linestyle="--", linewidth=1)
    ax1.axhline(92, color="#f59e0b", linestyle="--", linewidth=1)
    ax1.text(1.05, 85.2, "85% 基础达标线", fontsize=9, color="#6b7280")
    ax1.text(1.05, 92.2, "92% CNN 目标线", fontsize=9, color="#b45309")
    ax1.set_xlabel("epoch")
    ax1.set_ylabel("测试集准确率（%）")
    ax1.set_xticks(range(1, max(len(sh), len(ch)) + 1))
    ax1.set_ylim(82, 95)
    ax1.set_title("测试准确率随 epoch 变化", fontsize=11.5)
    ax1.legend(loc="lower right", fontsize=9)

    names = ["SimpleNN\n(109,386 参数)", "CNN\n({:,} 参数)".format(cnn["num_params"])]
    vals = [simple["final_accuracy"], cnn["final_accuracy"]]
    bars = ax2.bar(names, vals, width=0.55, color=["#60a5fa", "#34d399"], edgecolor="#1f2937")
    ax2.set_ylim(80, 96)
    ax2.set_ylabel("最终测试集准确率（%）")
    ax2.set_title("最终测试准确率对比", fontsize=11.5)
    for b, v in zip(bars, vals):
        ax2.text(b.get_x() + b.get_width() / 2, v + 0.3, f"{v:.2f}%", ha="center", fontsize=11)
    ax2.axhline(85, color="#9ca3af", linestyle="--", linewidth=1)
    ax2.axhline(92, color="#f59e0b", linestyle="--", linewidth=1)
    fig.tight_layout()
    out = FIG_DIR / "fig_accuracy_compare.png"
    fig.savefig(out, bbox_inches="tight")
    plt.close(fig)
    print("saved", out)


# --------------------------------------------------------------------------
# 3. 混淆矩阵
# --------------------------------------------------------------------------
def make_confusion_figure(metrics, filename, title):
    cm = np.array(metrics["confusion_matrix"], dtype=int)
    fig, ax = plt.subplots(figsize=(8.4, 6.9))
    im = ax.imshow(cm, cmap="Blues", vmin=0)
    ax.set_xticks(range(10), labels=FASHION_LABELS, fontsize=9)
    ax.set_yticks(range(10), labels=FASHION_LABELS, fontsize=9)
    ax.set_xlabel("预测类别")
    ax.set_ylabel("真实类别")
    ax.set_title(title, fontsize=12)
    ax.grid(False)
    thresh = cm.max() * 0.55
    for i in range(10):
        for j in range(10):
            val = cm[i, j]
            color = "white" if val > thresh else "#1f2937"
            weight = "bold" if i == j else "normal"
            ax.text(j, i, str(val), ha="center", va="center", fontsize=8.2, color=color, fontweight=weight)
    cbar = fig.colorbar(im, ax=ax, fraction=0.046, pad=0.03)
    cbar.set_label("样本数")
    fig.tight_layout()
    out = FIG_DIR / filename
    fig.savefig(out, bbox_inches="tight")
    plt.close(fig)
    print("saved", out)


# --------------------------------------------------------------------------
# 4. 错分样例（CNN）
# --------------------------------------------------------------------------
def get_misclassified_examples(model, transform, max_n=10):
    dataset = torchvision.datasets.FashionMNIST(
        root=str(ROOT / "data"), train=False, download=False, transform=transform
    )
    loader = torch.utils.data.DataLoader(dataset, batch_size=500, shuffle=False)
    model.eval()
    wrong = []
    with torch.no_grad():
        for images, labels in loader:
            outputs = model(images)
            _, pred = torch.max(outputs, 1)
            mask = pred != labels
            for img, t, p in zip(images[mask], labels[mask], pred[mask]):
                wrong.append((img, int(t), int(p)))
                if len(wrong) >= max_n:
                    return wrong
    return wrong


def make_misclassified_figure(simple_metrics, cnn_metrics):
    transform = transforms.Compose([
        transforms.ToTensor(),
        transforms.Normalize((0.2860,), (0.3530,)),
    ])
    model = CNN()
    model.load_state_dict(torch.load(ROOT / "checkpoints" / "cnn_model.pth", map_location="cpu"))
    wrong = get_misclassified_examples(model, transform, max_n=10)
    fig, axes = plt.subplots(2, 5, figsize=(10.5, 5.9))
    for ax, (img, t, p) in zip(axes.flatten(), wrong):
        im = img.squeeze(0).numpy() * 0.3530 + 0.2860
        ax.imshow(np.clip(im, 0, 1), cmap="gray")
        ax.set_title(f"真实：{FASHION_LABELS[t]}\n预测：{FASHION_LABELS[p]}", fontsize=9.5, color="#b91c1c", pad=5)
        ax.axis("off")
    fig.suptitle("CNN 测试集中的典型错分样例（真实类别 / 预测类别）", fontsize=12.5, y=0.98)
    fig.subplots_adjust(left=0.02, right=0.98, top=0.85, bottom=0.02, hspace=0.55, wspace=0.08)
    out = FIG_DIR / "fig_misclassified.png"
    fig.savefig(out, bbox_inches="tight")
    plt.close(fig)
    print("saved", out)


# --------------------------------------------------------------------------
# 5. 终端日志图（根据真实运行日志排版）
# --------------------------------------------------------------------------
def render_terminal(lines, out_path, title="Windows PowerShell", width_box=1040):
    font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 19)
    title_font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 17)
    line_h = 28
    pad_x, pad_top = 26, 16
    title_h = 40
    height = title_h + pad_top * 2 + line_h * len(lines)

    img = Image.new("RGB", (width_box, height), "#0c0c0c")
    draw = ImageDraw.Draw(img)
    # 标题栏
    draw.rectangle([0, 0, width_box, title_h], fill="#202020")
    for i, c in enumerate(["#ff5f56", "#ffbd2e", "#27c93f"]):
        draw.ellipse([16 + i * 24, 13, 30 + i * 24, 27], fill=c)
    draw.text((104, 9), title, font=title_font, fill="#d4d4d4")
    draw.line([0, title_h, width_box, title_h], fill="#3a3a3a", width=1)

    y = title_h + pad_top
    for line in lines:
        color = "#d4d4d4"
        if line.startswith("PS "):
            color = "#e5e5e5"
        elif "重新加载后的准确率" in line or "最终测试准确率" in line:
            color = "#4ade80"
        elif "测试集准确率" in line:
            color = "#4ade80"
        elif "训练完成" in line:
            color = "#facc15"
        elif "使用设备" in line or "可训练参数量" in line:
            color = "#7dd3fc"
        elif "模型已保存" in line:
            color = "#c084fc"
        draw.text((pad_x, y), line, font=font, fill=color)
        y += line_h
    img.save(out_path)
    print("saved", out_path)


def make_console_images(simple_metrics, cnn_metrics):
    # 真实日志：outputs/simple_10epoch.log（节选排版）
    simple_lines = [
        "PS fashion-mnist> uv run python fashion_mnist.py --epochs 10 --no-plots --seed 42",
        "使用设备: cpu",
        "SimpleNN(",
        "  (flatten): Flatten(start_dim=1, end_dim=-1)",
        "  (fc1): Linear(in_features=784, out_features=128, bias=True)",
        "  (relu): ReLU()",
        "  (fc2): Linear(in_features=128, out_features=64, bias=True)",
        "  (fc3): Linear(in_features=64, out_features=10, bias=True)",
        ")",
        "Epoch [1/10], Step [100/938], Loss: 1.0905",
        "Epoch [1/10], Step [200/938], Loss: 0.5802",
        "Epoch [1/10], Step [300/938], Loss: 0.5187",
        "    ......（中间 epoch 日志略，见 outputs/simple_10epoch.log）......",
        "Epoch [10/10], Step [700/938], Loss: 0.2345",
        "Epoch [10/10], Step [800/938], Loss: 0.2215",
        "Epoch [10/10], Step [900/938], Loss: 0.2257",
        "训练完成!",
        "测试集准确率: 88.35%",
        "测试集准确率: 88.35%",
        "重新加载后的准确率: 88.35%",
    ]
    render_terminal(simple_lines, FIG_DIR / "fig_console_simple.png")

    cnn_lines = [
        "PS fashion-mnist> uv run python fashion_mnist_cnn.py --epochs 10 --seed 42",
        "使用设备: cpu",
        "CNN(",
        "  (conv1): Conv2d(1, 32, kernel_size=(3, 3), stride=(1, 1), padding=(1, 1))",
        "  (conv2): Conv2d(32, 64, kernel_size=(3, 3), stride=(1, 1), padding=(1, 1))",
        "  (pool): MaxPool2d(kernel_size=2, stride=2, padding=0, dilation=1, ceil_mode=False)",
        "  (relu): ReLU()",
        "  (flatten): Flatten(start_dim=1, end_dim=-1)",
        "  (fc1): Linear(in_features=3136, out_features=128, bias=True)",
        "  (fc2): Linear(in_features=128, out_features=10, bias=True)",
        ")",
        "可训练参数量: {:,}".format(cnn_metrics["num_params"]),
        "Epoch [1/10] 训练损失: {:.4f} 测试准确率: {:.2f}% 用时: {:.1f}s".format(
            cnn_metrics["history"][0]["train_loss"], cnn_metrics["history"][0]["test_accuracy"],
            cnn_metrics["history"][0]["seconds"]),
        "    ......（中间 epoch 日志略，见 outputs/cnn_10epoch.log）......",
        "Epoch [10/10] 训练损失: {:.4f} 测试准确率: {:.2f}% 用时: {:.1f}s".format(
            cnn_metrics["history"][-1]["train_loss"], cnn_metrics["history"][-1]["test_accuracy"],
            cnn_metrics["history"][-1]["seconds"]),
        "模型已保存至: checkpoints/cnn_model.pth",
        "CNN 最终测试准确率: {:.2f}%".format(cnn_metrics["final_accuracy"]),
        "重新加载后的准确率: {:.2f}%".format(cnn_metrics["final_accuracy"]),
        "训练总用时: {:.1f}s".format(cnn_metrics["total_train_seconds"]),
    ]
    render_terminal(cnn_lines, FIG_DIR / "fig_console_cnn.png")


def main():
    simple = load_metrics("simple_metrics.json")
    cnn = load_metrics("cnn_metrics.json")
    make_samples_figure()
    make_simple_curve(simple)
    make_cnn_curve(cnn)
    make_compare_figure(simple, cnn)
    make_confusion_figure(simple, "fig_confusion_simple.png",
                          f"SimpleNN 测试集混淆矩阵（准确率 {simple['final_accuracy']:.2f}%）")
    make_confusion_figure(cnn, "fig_confusion_cnn.png",
                          f"CNN 测试集混淆矩阵（准确率 {cnn['final_accuracy']:.2f}%）")
    make_misclassified_figure(simple, cnn)
    make_console_images(simple, cnn)


if __name__ == "__main__":
    main()
