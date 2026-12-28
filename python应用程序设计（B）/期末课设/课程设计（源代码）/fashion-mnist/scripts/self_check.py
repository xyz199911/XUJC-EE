"""课程设计自检脚本：逐项验证数据结构、模型维度、保存/加载一致性与准确率。

运行（在 fashion-mnist 目录下）：
    uv run python scripts/self_check.py
"""

from __future__ import annotations

import os
import sys
import tempfile
from pathlib import Path

import torch

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))

from fashion_mnist import SimpleNN, evaluate, load_dataloaders, load_model, save_model, set_seed  # noqa: E402
from fashion_mnist_cnn import CNN  # noqa: E402

device = torch.device("cuda:0" if torch.cuda.is_available() else "cpu")
set_seed(42)
train_loader, test_loader = load_dataloaders(64, str(ROOT / "data"))

# 1) 数据形状
images, labels = next(iter(train_loader))
assert tuple(images.shape) == (64, 1, 28, 28), images.shape
assert tuple(labels.shape) == (64,), labels.shape
print(f"[OK] 训练批张量形状: images={tuple(images.shape)}, labels={tuple(labels.shape)}")
print(f"     归一化后一个 batch 的均值={images.mean().item():.3f}, 标准差={images.std().item():.3f}（应接近 0 与 1）")

# 2) 模型结构与维度
simple = SimpleNN().to(device)
n_simple = sum(p.numel() for p in simple.parameters() if p.requires_grad)
out = simple(images.to(device))
assert tuple(out.shape) == (64, 10), out.shape
assert n_simple == 109386, n_simple
print(f"[OK] SimpleNN 输出形状={tuple(out.shape)}, 可训练参数={n_simple:,}")

cnn = CNN().to(device)
n_cnn = sum(p.numel() for p in cnn.parameters() if p.requires_grad)
out_cnn = cnn(images.to(device))
assert tuple(out_cnn.shape) == (64, 10), out_cnn.shape
assert n_cnn == 421642, n_cnn
print(f"[OK] CNN 输出形状={tuple(out_cnn.shape)}, 可训练参数={n_cnn:,}")

# 3) 保存 / 加载一致性（同一输入输出完全一致）
simple.eval()
with torch.no_grad():
    before = simple(images.to(device))
with tempfile.TemporaryDirectory() as tmp:
    path = os.path.join(tmp, "roundtrip.pth")
    save_model(simple, path)
    reloaded = SimpleNN()
    load_model(reloaded, path)
    reloaded.to(device).eval()
    with torch.no_grad():
        after = reloaded(images.to(device))
diff = (before - after).abs().max().item()
assert diff == 0.0, diff
print(f"[OK] 保存→加载后同一 batch 输出最大差值: {diff}")

# 4) 已训练模型在测试集上的准确率
for name, model, ckpt in [
    ("SimpleNN", SimpleNN(), ROOT / "checkpoints" / "fashion_model.pth"),
    ("CNN", CNN(), ROOT / "checkpoints" / "cnn_model.pth"),
]:
    load_model(model, str(ckpt))
    model.to(device).eval()
    acc = evaluate(model, test_loader, device)
    print(f"[OK] {name} 测试集准确率: {acc:.2f}%（{ckpt.relative_to(ROOT)}）")

print("全部自检通过。")
