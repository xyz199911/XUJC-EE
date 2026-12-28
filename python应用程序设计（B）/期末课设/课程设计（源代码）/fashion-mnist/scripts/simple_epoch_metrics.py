"""复现 SimpleNN 的 10 个 epoch 训练过程，并记录逐 epoch 的损失、准确率与混淆矩阵。

训练逻辑与 fashion_mnist.py 中的 train() 完全一致（同一随机种子、同一模型初始化、
同一优化器与数据顺序），只在每个 epoch 结束后额外做一次测试集评测，用于生成报告中的
逐 epoch 曲线与混淆矩阵。最终准确率应与 `python fashion_mnist.py --epochs 10` 的输出一致。

运行（在 fashion-mnist 目录下）：
    uv run python scripts/simple_epoch_metrics.py
"""

from __future__ import annotations

import json
import sys
import time
from pathlib import Path

import torch
import torch.nn as nn
import torch.optim as optim

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))

from fashion_mnist import FASHION_LABELS, SimpleNN, load_dataloaders, set_seed  # noqa: E402


@torch.no_grad()
def evaluate_with_confusion(model, test_loader, device):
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
    return 100.0 * correct / total, confusion


def main():
    device = torch.device("cuda:0" if torch.cuda.is_available() else "cpu")
    epochs = 10
    batch_size = 64

    set_seed(42)
    train_loader, test_loader = load_dataloaders(batch_size, str(ROOT / "data"))
    model = SimpleNN().to(device)
    criterion = nn.CrossEntropyLoss()
    optimizer = optim.SGD(model.parameters(), lr=0.01, momentum=0.9)

    history = []
    start = time.time()
    for epoch in range(epochs):
        model.train()
        running = 0.0
        total_loss = 0.0
        num_batches = 0
        for inputs, labels in train_loader:
            inputs, labels = inputs.to(device), labels.to(device)
            optimizer.zero_grad()
            outputs = model(inputs)
            loss = criterion(outputs, labels)
            loss.backward()
            optimizer.step()
            running += loss.item()
            total_loss += loss.item()
            num_batches += 1
        train_loss = total_loss / num_batches
        # 注意：创建 test_loader 的迭代器也会从全局 RNG 取一个种子；评测后恢复 RNG 状态，
        # 保证下一个 epoch 的 shuffle 顺序与官方 train() 完全一致（不影响模型参数）。
        rng_state = torch.get_rng_state()
        accuracy, confusion = evaluate_with_confusion(model, test_loader, device)
        torch.set_rng_state(rng_state)
        history.append({
            "epoch": epoch + 1,
            "train_loss": round(train_loss, 4),
            "test_accuracy": round(accuracy, 2),
        })
        print(f"Epoch {epoch + 1:2d}/{epochs} | 平均训练损失 {train_loss:.4f} | 测试准确率 {accuracy:.2f}%")

    total_time = time.time() - start
    final_accuracy, confusion = evaluate_with_confusion(model, test_loader, device)
    per_class = []
    for c in range(10):
        class_total = int(confusion[c].sum().item())
        class_correct = int(confusion[c, c].item())
        per_class.append({
            "label": FASHION_LABELS[c],
            "accuracy": round(100.0 * class_correct / class_total, 2),
        })

    num_params = sum(p.numel() for p in model.parameters() if p.requires_grad)
    metrics = {
        "model": "SimpleNN",
        "device": str(device),
        "seed": 42,
        "epochs": epochs,
        "batch_size": batch_size,
        "optimizer": "SGD(lr=0.01, momentum=0.9)",
        "num_params": num_params,
        "history": history,
        "final_accuracy": round(final_accuracy, 2),
        "total_train_seconds": round(total_time, 1),
        "per_class_accuracy": per_class,
        "confusion_matrix": confusion.tolist(),
    }
    out = ROOT / "outputs" / "simple_metrics.json"
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(metrics, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"最终测试准确率: {final_accuracy:.2f}%（可训练参数 {num_params:,}）")
    print(f"总用时: {total_time:.1f}s，结果已写入 {out}")

    # 与官方脚本 10-epoch 训练日志中的最终准确率交叉校验
    log_path = ROOT / "outputs" / "simple_10epoch.log"
    if log_path.exists():
        log_text = log_path.read_text(encoding="utf-8", errors="replace")
        import re
        m = re.findall(r"重新加载后的准确率: ([0-9.]+)%", log_text)
        if m:
            official = float(m[-1])
            print(f"官方 fashion_mnist.py --epochs 10 重载准确率: {official:.2f}% -> "
                  f"{'一致' if abs(official - final_accuracy) < 0.005 else '不一致!'}")


if __name__ == "__main__":
    main()
