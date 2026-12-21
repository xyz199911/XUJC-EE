# -*- coding: utf-8 -*-
"""生成层次化设计作业 Word 文档"""
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn

OUT = "层次化设计作业.docx"

# ---------- Verilog 代码 ----------
AND2_V = """\
//==========================================================
// 模块名：and2
// 功能：二输入与门  y = a & b
// 文件名：and2.v
//==========================================================
module and2(
    input  a,      // 输入端口 a
    input  b,      // 输入端口 b
    output y       // 输出端口 y = a & b
);

    assign y = a & b;

endmodule
"""

OR2_V = """\
//==========================================================
// 模块名：or2
// 功能：二输入或门  y = a | b
// 文件名：or2.v
//==========================================================
module or2(
    input  a,      // 输入端口 a
    input  b,      // 输入端口 b
    output y       // 输出端口 y = a | b
);

    assign y = a | b;

endmodule
"""

ZUOYE3_V = """\
//==========================================================
// 模块名：zuoye3（顶层）
// 功能：层次化设计
//       cout = (a & b) | (c & d)
//       例化两个 and2 和一个 or2
// 文件名：zuoye3.v
//==========================================================
module zuoye3(
    input  a,        // 外部输入 a
    input  b,        // 外部输入 b
    input  c,        // 外部输入 c
    input  d,        // 外部输入 d
    output cout      // 输出 cout
);

    // 内部连线
    wire m1;         // 第一个与门输出：m1 = a & b
    wire m2;         // 第二个与门输出：m2 = c & d

    //-----------------------------
    // 例化第 1 个与门：u1 (a & b -> m1)
    //-----------------------------
    and2 u1(
        .a(a),
        .b(b),
        .y(m1)
    );

    //-----------------------------
    // 例化第 2 个与门：u2 (c & d -> m2)
    //-----------------------------
    and2 u2(
        .a(c),
        .b(d),
        .y(m2)
    );

    //-----------------------------
    // 例化或门：u3 (m1 | m2 -> cout)
    //-----------------------------
    or2 u3(
        .a(m1),
        .b(m2),
        .y(cout)
    );

endmodule
"""

# ---------- 工具函数 ----------
def set_run_font(run, cn_font="宋体", en_font="Times New Roman", size=12, bold=False, color=None):
    run.font.name = en_font
    run.font.size = Pt(size)
    run.font.bold = bold
    if color:
        run.font.color.rgb = color
    r = run._element
    r.rPr.rFonts.set(qn('w:eastAsia'), cn_font)

def add_title(doc, text):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run(text)
    set_run_font(run, cn_font="黑体", en_font="Times New Roman", size=18, bold=True)
    p.paragraph_format.space_after = Pt(18)
    return p

def add_heading1(doc, text):
    p = doc.add_paragraph()
    run = p.add_run(text)
    set_run_font(run, cn_font="黑体", en_font="Times New Roman", size=16, bold=True)
    p.paragraph_format.space_before = Pt(14)
    p.paragraph_format.space_after = Pt(6)
    return p

def add_heading2(doc, text):
    p = doc.add_paragraph()
    run = p.add_run(text)
    set_run_font(run, cn_font="黑体", en_font="Times New Roman", size=14, bold=True)
    p.paragraph_format.space_before = Pt(11)
    p.paragraph_format.space_after = Pt(5)
    return p

def add_body(doc, text):
    p = doc.add_paragraph()
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.first_line_indent = Cm(0.74)  # 约2字符
    run = p.add_run(text)
    set_run_font(run, size=12)
    return p

def add_code_block(doc, code_text):
    """以等宽字体逐行添加代码块，浅灰底纹效果用段落边框近似"""
    for line in code_text.split("\n"):
        p = doc.add_paragraph()
        p.paragraph_format.line_spacing = 1.15
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(0)
        # 首行缩进清零
        p.paragraph_format.first_line_indent = Cm(0)
        run = p.add_run(line if line else " ")
        set_run_font(run, cn_font="Consolas", en_font="Consolas", size=10.5)

# ---------- 构建文档 ----------
doc = Document()

# 页面设置 A4 + 2.5cm 边距
section = doc.sections[0]
section.page_height = Cm(29.7)
section.page_width = Cm(21.0)
section.top_margin = Cm(2.5)
section.bottom_margin = Cm(2.5)
section.left_margin = Cm(2.5)
section.right_margin = Cm(2.5)

# 默认样式
style = doc.styles['Normal']
style.font.name = 'Times New Roman'
style.font.size = Pt(12)
style.element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')

# 标题
add_title(doc, "层次化设计作业")

# 一、电路说明
add_heading1(doc, "一、电路功能说明")
add_body(doc, "根据作业题图，电路由两个二输入与门和一个二输入或门构成，顶层模块名为 zuoye3。")
add_body(doc, "输入端口为 a、b、c、d，输出端口为 cout。两个与门分别对 (a,b) 和 (c,d) 做与运算，结果 m1、m2 再送入或门，最终输出逻辑表达式为：")
p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p.paragraph_format.line_spacing = 1.5
run = p.add_run("cout = (a & b) | (c & d)")
set_run_font(run, cn_font="Consolas", en_font="Consolas", size=12, bold=True)

add_body(doc, "按层次化设计要求，将与门、或门分别封装为独立模块（and2.v、or2.v），在顶层 zuoye3 中通过模块例化的方式调用，共例化 3 次：u1、u2 为两个与门，u3 为或门。")

# 二、源代码
add_heading1(doc, "二、源代码")

add_heading2(doc, "1. and2.v（二输入与门）")
add_code_block(doc, AND2_V)

add_heading2(doc, "2. or2.v（二输入或门）")
add_code_block(doc, OR2_V)

add_heading2(doc, "3. zuoye3.v（顶层模块）")
add_code_block(doc, ZUOYE3_V)

doc.save(OUT)
print("OK:", OUT)
