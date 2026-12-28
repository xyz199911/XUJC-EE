# 基于 FashionMNIST 的时尚服饰图像分类

- 课程：Python 应用程序设计（B）期末课程设计
- 学号 / 姓名：已脱敏 / 已脱敏
- 专业班级：电子信息工程

用 PyTorch 完成 10 类服饰灰度图（28×28）的自动分类：必做部分补全 `fashion_mnist.py` 的 TODO 1–9（三层全连接网络 SimpleNN），选做部分实现两层卷积的 CNN（`fashion_mnist_cnn.py`），并给出可复现的训练、评测与模型保存/加载流程。

## 结果一览

| 模型 | 结构 | 参数量 | epoch | 测试集准确率 | 训练用时（CPU） |
|---|---|---|---|---|---|
| SimpleNN（必做） | 784→128→64→10 | 109,386 | 10 | **88.35%** | 110.5 s |
| CNN（选做） | conv32→pool→conv64→pool→fc128→fc10 | 421,642 | 10 | **92.24%** | 251.4 s |

- 固定随机种子 `seed=42`；归一化 `mean=0.2860, std=0.3530`；损失 `CrossEntropyLoss`；优化器 `SGD(lr=0.01, momentum=0.9)`；batch_size=64。
- 模型保存后重新加载，准确率与保存前完全一致（88.35% / 92.24%，差值 0.00）。
- 默认 5 epoch 时 SimpleNN 准确率为 87.48%，仍满足 ≥85% 门槛。

## 目录结构

```
fashion-mnist/
├── fashion_mnist.py            # 必做：TODO 1–9 全部实现（数据、SimpleNN、训练、评测、保存/加载）
├── fashion_mnist_cnn.py        # 选做：CNN 模型与训练评测脚本，输出 cnn_metrics.json
├── scripts/
│   ├── self_check.py           # 自检：形状、参数量、保存/加载一致性、两个模型的准确率
│   ├── simple_epoch_metrics.py # 逐 epoch 评测 SimpleNN，产出 simple_metrics.json
│   └── make_report_figures.py  # 生成报告插图（outputs/figures/*.png）
├── checkpoints/
│   ├── fashion_model.pth       # SimpleNN 训练好的参数（10 epoch，88.35%）
│   └── cnn_model.pth           # CNN 训练好的参数（10 epoch，92.24%）
├── outputs/
│   ├── simple_metrics.json     # SimpleNN 逐轮损失/准确率/混淆矩阵/每类准确率
│   ├── cnn_metrics.json        # CNN 逐轮指标
│   ├── *_10epoch.log           # 完整训练日志
│   └── figures/                # 报告用图（曲线、混淆矩阵、对比图、错分样例等）
└── pyproject.toml / uv.lock    # 依赖声明
```

## 运行方法

环境：Python 3.14 + PyTorch 2.15.0+cpu + torchvision + matplotlib（由 `pyproject.toml` 管理）。

```bash
cd fashion-mnist
uv sync                       # 首次安装依赖（自动创建 .venv 并安装依赖）

# 必做：训练 + 评测 + 保存/重载验证（默认 5 epoch；10 epoch 结果见报告）
uv run fashion_mnist.py --epochs 10 --seed 42 --no-plots
uv run fashion_mnist_cnn.py --epochs 10 --seed 42

# 快速自检（约 10 秒，不重新训练）
uv run python scripts/self_check.py
```

> 已执行 `uv sync` 后，也可用 `.venv\Scripts\python.exe fashion_mnist.py --epochs 10 --no-plots` 直接运行；首次运行会自动下载 FashionMNIST 数据集到 `./data`。
> `--no-plots` 跳过样例图弹窗，适合无图形界面或脚本批处理。

## 复现说明

- `set_seed(42)` 同时控制参数初始化与 DataLoader 打乱顺序。
- 数据集本地不存在时 `download=True` 自动下载到 `./data`。
- 评测顺序固定（测试集 `shuffle=False`），重载模型准确率与评测时一致。
- 逐轮评测脚本在调用评测前保存并恢复 `torch.get_rng_state()`，避免测试集迭代消耗全局随机数、改变下一轮训练集 shuffle 顺序。

## AI 工具使用说明

AI 工具仅用于辅助补全代码、编写实验/绘图脚本与报告排版，使用范围、关键提示词与验证修改记录见课程设计报告第七节“AI 使用与诚信声明”。所有代码与数据均已逐项运行验证，可现场讲解与复现。