# -*- coding: utf-8 -*-
import os
import pathlib
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.enum.style import WD_STYLE_TYPE
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.enum.text import WD_BREAK

OUT_DIR = r'D:\UnityPro\TTMJ Project\Docs\一起胡牌_上线材料'
SRC_DIR = r'D:\UnityPro\TTMJ Project\Assets\Mahjong\Scripts'
os.makedirs(OUT_DIR, exist_ok=True)


def set_run_font(run, east='宋体', ascii_font='Times New Roman', size=12, bold=None, color=None):
    run.font.name = ascii_font
    run.font.size = Pt(size)
    if bold is not None:
        run.font.bold = bold
    if color is not None:
        run.font.color.rgb = color
    r = run._element
    rPr = r.get_or_add_rPr()
    rFonts = rPr.find(qn('w:rFonts'))
    if rFonts is None:
        rFonts = OxmlElement('w:rFonts')
        rPr.append(rFonts)
    rFonts.set(qn('w:ascii'), ascii_font)
    rFonts.set(qn('w:hAnsi'), ascii_font)
    rFonts.set(qn('w:eastAsia'), east)


def set_cell_shading(cell, fill):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement('w:shd')
    shd.set(qn('w:fill'), fill)
    tcPr.append(shd)


def set_row_cant_split(row):
    trPr = row._tr.get_or_add_trPr()
    trPr.append(OxmlElement('w:cantSplit'))


def set_table_header(row):
    trPr = row._tr.get_or_add_trPr()
    h = OxmlElement('w:tblHeader')
    h.set(qn('w:val'), 'true')
    trPr.append(h)


def set_cell_margins(table, top=80, start=100, bottom=80, end=100):
    tblPr = table._tbl.tblPr
    mar = OxmlElement('w:tblCellMar')
    for tag, val in [('top', top), ('start', start), ('bottom', bottom), ('end', end)]:
        node = OxmlElement('w:' + tag)
        node.set(qn('w:w'), str(val))
        node.set(qn('w:type'), 'dxa')
        mar.append(node)
    tblPr.append(mar)


def style_cell_text(cell, text, bold=False, align=WD_ALIGN_PARAGRAPH.LEFT, size=10.5):
    cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
    p = cell.paragraphs[0]
    p.alignment = align
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.left_indent = Pt(0)
    p.paragraph_format.right_indent = Pt(0)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    p.paragraph_format.line_spacing = 1.0
    run = p.add_run(text)
    set_run_font(run, size=size, bold=bold)


def make_table(doc, headers, rows, widths, header_fill='D9D9D9'):
    table = doc.add_table(rows=1, cols=len(headers))
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False
    table.style = 'Table Grid'
    set_cell_margins(table)
    hdr = table.rows[0]
    set_table_header(hdr)
    set_row_cant_split(hdr)
    for i, h in enumerate(headers):
        cell = hdr.cells[i]
        cell.width = Cm(widths[i])
        style_cell_text(cell, h, bold=True, align=WD_ALIGN_PARAGRAPH.CENTER)
        set_cell_shading(cell, header_fill)
    for row_data in rows:
        row = table.add_row()
        set_row_cant_split(row)
        for i, val in enumerate(row_data):
            cell = row.cells[i]
            cell.width = Cm(widths[i])
            align = WD_ALIGN_PARAGRAPH.CENTER if i == 0 else WD_ALIGN_PARAGRAPH.LEFT
            style_cell_text(cell, val, align=align)
    return table


def setup_document(doc):
    sec = doc.sections[0]
    sec.page_width = Cm(21)
    sec.page_height = Cm(29.7)
    sec.top_margin = Cm(2.5)
    sec.bottom_margin = Cm(2.5)
    sec.left_margin = Cm(2.5)
    sec.right_margin = Cm(2.5)

    normal = doc.styles['Normal']
    normal.font.name = 'Times New Roman'
    normal.font.size = Pt(12)
    normal.font.color.rgb = RGBColor(0, 0, 0)
    normal._element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')
    normal.paragraph_format.line_spacing = 1.5
    normal.paragraph_format.space_before = Pt(0)
    normal.paragraph_format.space_after = Pt(0)

    title = doc.styles['Title']
    title.font.name = 'Times New Roman'
    title.font.size = Pt(18)
    title.font.bold = True
    title.font.color.rgb = RGBColor(0, 0, 0)
    title._element.rPr.rFonts.set(qn('w:eastAsia'), '黑体')
    title.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    title.paragraph_format.space_after = Pt(18)

    subtitle = doc.styles['Subtitle']
    subtitle.font.name = 'Times New Roman'
    subtitle.font.size = Pt(12)
    subtitle.font.color.rgb = RGBColor(0, 0, 0)
    subtitle._element.rPr.rFonts.set(qn('w:eastAsia'), '楷体')
    subtitle.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    subtitle.paragraph_format.space_after = Pt(12)

    h1 = doc.styles['Heading 1']
    h1.font.name = 'Times New Roman'
    h1.font.size = Pt(16)
    h1.font.bold = True
    h1.font.color.rgb = RGBColor(0, 0, 0)
    h1._element.rPr.rFonts.set(qn('w:eastAsia'), '黑体')
    h1.paragraph_format.space_before = Pt(14)
    h1.paragraph_format.space_after = Pt(6)
    h1.paragraph_format.first_line_indent = Pt(0)

    h2 = doc.styles['Heading 2']
    h2.font.name = 'Times New Roman'
    h2.font.size = Pt(14)
    h2.font.bold = True
    h2.font.color.rgb = RGBColor(0, 0, 0)
    h2._element.rPr.rFonts.set(qn('w:eastAsia'), '黑体')
    h2.paragraph_format.space_before = Pt(11)
    h2.paragraph_format.space_after = Pt(5)
    h2.paragraph_format.first_line_indent = Pt(0)


def add_body(doc, text):
    p = doc.add_paragraph()
    p.style = 'Normal'
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p.paragraph_format.first_line_indent = Pt(24)
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    r = p.add_run(text)
    set_run_font(r, size=12)
    return p


def add_note(doc, text):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.line_spacing = 1.2
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    r = p.add_run(text)
    set_run_font(r, size=10.5)
    return p


def add_meta_table(doc, pairs):
    table = doc.add_table(rows=0, cols=2)
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False
    table.style = 'Table Grid'
    set_cell_margins(table)
    for k, v in pairs:
        row = table.add_row()
        row.cells[0].width = Cm(4.0)
        row.cells[1].width = Cm(12.0)
        style_cell_text(row.cells[0], k, bold=True)
        style_cell_text(row.cells[1], v)
        set_row_cant_split(row)
    return table


def add_page_number_footer(doc):
    sec = doc.sections[0]
    footer = sec.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run('第 ')
    set_run_font(run, size=9)
    fldChar = OxmlElement('w:fldChar')
    fldChar.set(qn('w:fldCharType'), 'begin')
    instrText = OxmlElement('w:instrText')
    instrText.set(qn('xml:space'), 'preserve')
    instrText.text = ' PAGE '
    fldEnd = OxmlElement('w:fldChar')
    fldEnd.set(qn('w:fldCharType'), 'end')
    run2 = p.add_run()
    set_run_font(run2, size=9)
    run2._r.append(fldChar)
    run2._r.append(instrText)
    run2._r.append(fldEnd)
    run3 = p.add_run(' 页')
    set_run_font(run3, size=9)


def create_description():
    doc = Document()
    setup_document(doc)
    doc.core_properties.title = '软件说明书'
    doc.core_properties.subject = '一起胡牌 V1.0 软件说明书'
    doc.add_paragraph('软件说明书', style='Title')
    doc.add_paragraph('软件名称：一起胡牌（V1.0）', style='Subtitle')

    add_meta_table(doc, [
        ('软件名称', '一起胡牌'),
        ('版本号', 'V1.0'),
        ('软件类别', '游戏软件'),
        ('开发语言', 'C#'),
        ('运行平台', 'Windows 10/11 64 位；抖音小游戏 WebGL'),
        ('开发完成日期', '2026年11月20日'),
    ])
    add_note(doc, '说明：本说明书用于计算机软件著作权登记，也可作为平台资质审核的辅助材料；正式提交时以中国版权保护中心当期要求为准。')

    doc.add_heading('一、软件概述', level=1)
    add_body(doc, '《一起胡牌》是一款低调的横屏单机麻将休闲游戏，品牌语为“一桌老友，慢慢打”。软件以四人麻将牌桌为核心，玩家与三名 AI 牌搭子对局，完成定缺、摸牌、出牌、鸣牌、胡牌和结算的完整流程。')
    add_body(doc, '软件面向希望利用零碎时间轻松打一局麻将的用户，强调低压力、短对局和清晰的操作反馈。当前版本为单机形态，不接入充值、提现、话费或实物兑换，不设置真实货币下注。')

    doc.add_heading('二、运行环境', level=1)
    make_table(doc,
        ['项目', '要求'],
        [
            ('操作系统', 'Windows 10/11 64 位；抖音小游戏运行于平台 WebGL 环境。'),
            ('硬件', '双核以上 CPU；4 GB 以上内存；约 200 MB 可用磁盘空间；支持 1600×900 横屏显示。'),
            ('输入', '鼠标、键盘；触屏设备按平台适配。'),
            ('网络', '单机对局不依赖网络；抖音小游戏启动与平台能力按平台要求联网。'),
            ('开发环境', 'Unity 2022.3.62t18、C#、DOTween；Windows x64 与抖音 MiniGame 两个构建目标。'),
        ],
        [3.6, 12.4]
    )

    doc.add_heading('三、主要功能', level=1)
    add_body(doc, '软件由启动页、大厅、牌桌和结算四个主要场景组成，功能模块如下：')
    make_table(doc,
        ['模块', '功能说明'],
        [
            ('启动与大厅', '品牌启动页、玩家信息、铜钱与钻石展示、模式入口、好友房入口、任务、商城、设置、个人和规则页面。'),
            ('玩法选择', '血战到底、极速血战、新手练习、高倍血战四种模式；规则核心一致，底分和出牌、鸣牌时限不同。'),
            ('牌桌对局', '四人座位、定缺、摸牌、出牌、碰、杠、胡、过、牌河、副露、余牌数、倒计时和托管。'),
            ('结算', '胡牌印章、番型与分数展示、再来一局和返回大厅。'),
            ('辅助功能', '听牌提示、规则说明、按钮反馈、发牌与出牌动画、胡牌粒子效果。'),
        ],
        [3.6, 12.4]
    )

    doc.add_heading('四、操作流程', level=1)
    add_body(doc, '第一步，启动软件，进入大厅，选择一种玩法或直接点击“开局”。第二步，进入牌桌后完成自动定缺，按提示选择手牌出牌；轮到鸣牌时选择碰、杠、胡或过。第三步，一局结束后查看胡牌结算，选择再来一局或返回大厅。第四步，在大厅可进入玩法、好友房、任务、商城、设置、个人和规则页面。')
    add_body(doc, '桌面端支持空格出牌、P 过牌、A 开关托管、R 重开和 Esc 返回大厅；触屏端按界面按钮操作。')

    doc.add_heading('五、技术特点', level=1)
    add_body(doc, '软件采用数据驱动的规则配置，四种玩法共用一套核心对局状态机，通过 RuleSet 调整底分和时限；对局使用固定种子，便于复现和测试。AI 玩家根据手牌、牌河和当前状态决定出牌与鸣牌，托管功能可自动完成剩余对局。')
    add_body(doc, '界面以代码构建为主，减少场景预制体依赖；大厅和牌桌使用 DOTween 实现淡入、缩放、发牌和结算动画。运行时通过事件订阅同步牌桌状态，避免界面与规则逻辑耦合。软件当前不依赖服务器，单机即可完成完整对局。')

    doc.add_heading('六、模块结构', level=1)
    make_table(doc,
        ['模块', '主要文件', '职责'],
        [
            ('核心对局', 'MahjongMatch.cs、RuleConfig.cs、MahjongRule.cs', '牌墙、手牌、牌河、鸣牌、胡牌和结算状态。'),
            ('牌桌界面', 'TTMJGameController.cs、TileView.cs、ClaimBar.cs', '牌桌交互、出牌、鸣牌按钮、倒计时和结算面板。'),
            ('大厅界面', 'MvpLobbyController.cs、MetaUI.cs', '启动页、首页、模式页和子页面。'),
            ('辅助计算', 'TingCalculator.cs、MahjongAI.cs', '听牌计算与 AI 出牌决策。'),
            ('表现层', 'UIButtonFX.cs、TTMJAudio.cs', '按钮反馈、音效和动效。'),
        ],
        [3.2, 7.4, 5.4]
    )

    doc.add_heading('七、版本与声明', level=1)
    add_body(doc, '当前版本为 V1.0，开发完成日期为 2026年11月20日。软件为独立开发的单机麻将游戏，未使用第三方文学、影视或动漫 IP；使用的开源组件和平台 SDK 按其许可证使用。')
    add_body(doc, '本说明书描述当前提交版本的功能与运行环境；后续版本如增加内购、联网房间或广告，应同步更新说明书并补充相应资质。')

    path = os.path.join(OUT_DIR, '软件说明书_一起胡牌V1.0.docx')
    doc.save(path)
    return path


def create_registration_info():
    doc = Document()
    setup_document(doc)
    doc.core_properties.title = '计算机软件著作权登记信息表'
    doc.core_properties.subject = '一起胡牌 V1.0 软著登记信息'
    doc.add_paragraph('计算机软件著作权登记信息表', style='Title')
    doc.add_paragraph('软件名称：一起胡牌（V1.0）', style='Subtitle')
    add_note(doc, '本表是申请底稿，用于整理登记信息和核对材料；正式提交以中国版权保护中心系统填写为准。带 [ ] 的内容需由申请人补充。')

    doc.add_heading('一、软件基本信息', level=1)
    make_table(doc,
        ['项目', '填写内容'],
        [
            ('软件全称', '一起胡牌'),
            ('软件简称', '一起胡牌'),
            ('版本号', 'V1.0'),
            ('软件类别', '游戏软件'),
            ('开发完成日期', '2026年11月20日'),
            ('发表状态', '未发表（如已公开测试，按实际日期填写）'),
            ('开发方式', '独立开发'),
            ('权利取得方式', '原始取得'),
            ('权利范围', '全部权利'),
            ('著作权人', '[个人姓名或公司名称]'),
            ('证件类型与号码', '[身份证号或统一社会信用代码]'),
            ('联系人及电话', '[联系人、电话]'),
        ],
        [4.8, 11.2]
    )

    doc.add_heading('二、软件技术信息', level=1)
    make_table(doc,
        ['项目', '填写内容'],
        [
            ('编程语言', 'C#'),
            ('源程序量', '约 8614 行（以提交版本实际统计为准）'),
            ('开发环境', 'Unity 2022.3.62t18、DOTween'),
            ('运行平台', 'Windows 10/11 64 位；抖音小游戏 WebGL'),
            ('主要功能', '单机四人麻将对局、四种节奏、AI 对局、结算、单机大厅与本地好友房演示'),
            ('技术特点', '数据驱动规则、固定种子对局、AI 出牌、代码构建 UI、动效与音效'),
        ],
        [4.8, 11.2]
    )

    doc.add_heading('三、申请材料核对', level=1)
    make_table(doc,
        ['材料', '要求', '状态'],
        [
            ('软件著作权登记申请表', '在版权中心系统在线填写并提交', '待填写'),
            ('著作权人身份证明', '个人身份证；公司营业执照', '[待补充]'),
            ('源程序', '前三十页加后三十页，每页五十行；不足六十页全部提交', '已整理初稿'),
            ('软件说明书', '功能、运行环境、操作流程、技术特点', '已整理初稿'),
            ('权属证明', '职务、合作或委托开发时提供', '[视情况]'),
            ('代理委托书', '委托代理机构时提供', '[视情况]'),
        ],
        [4.6, 8.0, 3.4]
    )

    doc.add_heading('四、办理流程', level=1)
    add_body(doc, '第一步，在中国版权保护中心登记系统注册账号并完成实名认证。第二步，按本表填写软件信息，上传身份证明、源程序、说明书和权属证明。第三步，提交后等待受理；如收到补正通知，按要求修改后重新提交。第四步，审核通过后取得《计算机软件著作权登记证书》。第五步，在抖音小游戏后台“立即上传”证书的清晰 PDF 或扫描件。')
    add_body(doc, '证书上的软件名称、版本号和著作权人必须与后台、实际包体一致。平台提示修改证书会导致备案信息失效，因此获证后不要随意改名或改版本。')

    doc.add_heading('五、提交前提醒', level=1)
    add_body(doc, '当前游戏已统一改名为“一起胡牌”，Windows 包和抖音包需使用同一名称和 V1.0 版本。提交前再次核对启动页、大厅标题、应用名称和软著名称，避免出现旧名“巷口麻将”。')
    add_body(doc, '软著证书由官方机构颁发，不能自制；版号批文也不能用设计稿替代。若通过平台“小游戏软著服务”办理，证书仍由版权中心出具，平台入口只是代办通道。')

    path = os.path.join(OUT_DIR, '计算机软件著作权登记信息表_一起胡牌V1.0.docx')
    doc.save(path)
    return path


def collect_source_lines():
    files = sorted(pathlib.Path(SRC_DIR).rglob('*.cs'))
    lines = []
    for f in files:
        lines.append('// ============================================================')
        lines.append('// File: ' + str(f.relative_to(pathlib.Path(SRC_DIR))).replace('\\', '/'))
        lines.append('// ============================================================')
        try:
            content = f.read_text(encoding='utf-8', errors='ignore').splitlines()
        except Exception:
            content = []
        lines.extend(content)
    return lines


def create_source_code_doc():
    all_lines = collect_source_lines()
    selected = all_lines[:1500] + all_lines[-1500:]
    doc = Document()
    sec = doc.sections[0]
    sec.page_width = Cm(21)
    sec.page_height = Cm(29.7)
    sec.top_margin = Cm(1.8)
    sec.bottom_margin = Cm(1.8)
    sec.left_margin = Cm(1.8)
    sec.right_margin = Cm(1.8)

    normal = doc.styles['Normal']
    normal.font.name = 'Times New Roman'
    normal.font.size = Pt(8.5)
    normal._element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')
    normal.paragraph_format.first_line_indent = Pt(0)
    normal.paragraph_format.left_indent = Pt(0)
    normal.paragraph_format.right_indent = Pt(0)
    normal.paragraph_format.space_before = Pt(0)
    normal.paragraph_format.space_after = Pt(0)
    normal.paragraph_format.line_spacing = Pt(10.5)

    header = sec.header
    hp = header.paragraphs[0]
    hp.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = hp.add_run('一起胡牌 V1.0 源程序')
    set_run_font(run, size=9)

    footer = sec.footer
    fp = footer.paragraphs[0]
    fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = fp.add_run('第 ')
    set_run_font(r, size=9)
    fldChar = OxmlElement('w:fldChar'); fldChar.set(qn('w:fldCharType'), 'begin')
    instrText = OxmlElement('w:instrText'); instrText.set(qn('xml:space'), 'preserve'); instrText.text = ' PAGE '
    fldEnd = OxmlElement('w:fldChar'); fldEnd.set(qn('w:fldCharType'), 'end')
    r2 = fp.add_run(); set_run_font(r2, size=9)
    r2._r.append(fldChar); r2._r.append(instrText); r2._r.append(fldEnd)
    r3 = fp.add_run(' 页'); set_run_font(r3, size=9)

    for i, line in enumerate(selected):
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Pt(0)
        p.paragraph_format.left_indent = Pt(0)
        p.paragraph_format.right_indent = Pt(0)
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(0)
        p.paragraph_format.line_spacing = Pt(10.5)
        r = p.add_run(line if line else ' ')
        set_run_font(r, size=8.5)
        if (i + 1) % 50 == 0 and (i + 1) < len(selected):
            p.add_run().add_break(WD_BREAK.PAGE)

    path = os.path.join(OUT_DIR, '源程序_一起胡牌V1.0.docx')
    doc.save(path)

    # 同时导出一份纯文本，便于核对行数和内容
    txt_path = os.path.join(OUT_DIR, '源程序_一起胡牌V1.0.txt')
    with open(txt_path, 'w', encoding='utf-8') as f:
        f.write('\n'.join(selected))
    return path, txt_path, len(all_lines), len(selected)


if __name__ == '__main__':
    p1 = create_description()
    p2 = create_registration_info()
    p3, p4, total, selected = create_source_code_doc()
    print(p1)
    print(p2)
    print(p3)
    print(p4)
    print('all_lines=%d selected=%d' % (total, selected))
