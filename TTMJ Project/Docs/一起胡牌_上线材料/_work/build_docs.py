# -*- coding: utf-8 -*-
import os
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.enum.style import WD_STYLE_TYPE
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

OUT_DIR = r'D:\UnityPro\TTMJ Project\Docs\一起胡牌_上线材料'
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
    cant = OxmlElement('w:cantSplit')
    trPr.append(cant)


def set_table_header(row):
    trPr = row._tr.get_or_add_trPr()
    tblHeader = OxmlElement('w:tblHeader')
    tblHeader.set(qn('w:val'), 'true')
    trPr.append(tblHeader)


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

    # TableText 样式
    styles = doc.styles
    if 'TableText' not in [s.name for s in styles]:
        tt = styles.add_style('TableText', WD_STYLE_TYPE.PARAGRAPH)
        tt.base_style = styles['Normal']
        tt.font.name = 'Times New Roman'
        tt.font.size = Pt(10.5)
        tt._element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')
        tt.paragraph_format.first_line_indent = Pt(0)
        tt.paragraph_format.line_spacing = 1.0
        tt.paragraph_format.space_before = Pt(0)
        tt.paragraph_format.space_after = Pt(0)


def add_body(doc, text, bold_prefix=None):
    p = doc.add_paragraph()
    p.style = 'Normal'
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p.paragraph_format.first_line_indent = Pt(24)
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    if bold_prefix and text.startswith(bold_prefix):
        r1 = p.add_run(bold_prefix)
        set_run_font(r1, size=12, bold=True)
        r2 = p.add_run(text[len(bold_prefix):])
        set_run_font(r2, size=12, bold=False)
    else:
        r = p.add_run(text)
        set_run_font(r, size=12, bold=False)
    return p


def add_small_note(doc, text):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    p.paragraph_format.first_line_indent = Pt(0)
    p.paragraph_format.line_spacing = 1.2
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(0)
    r = p.add_run(text)
    set_run_font(r, size=10.5, bold=False)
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
        style_cell_text(row.cells[1], v, bold=False)
        set_row_cant_split(row)
    return table


def create_main_doc():
    doc = Document()
    setup_document(doc)
    doc.core_properties.title = '抖音小游戏上线材料清单'
    doc.core_properties.subject = '一起胡牌 V1.0 上线材料整理'
    doc.core_properties.author = 'TTMJ Project'

    p = doc.add_paragraph('抖音小游戏上线材料清单', style='Title')
    p = doc.add_paragraph('游戏名称：一起胡牌（V1.0）', style='Subtitle')

    add_meta_table(doc, [
        ('编制日期', '2026年11月20日'),
        ('整理依据', '抖音小游戏后台资质页面截图（用户提供）'),
        ('适用版本', '一起胡牌 V1.0'),
        ('当前阶段', '材料准备中，尚未提交平台审核'),
    ])
    add_small_note(doc, '说明：本清单只整理平台要求，不替代官方证书或批文。计算机软件著作权登记证书、版号批文必须由有权机构出具，不能自制，也不能用设计稿或截图冒充。')

    doc.add_heading('一、材料总表', level=1)
    add_body(doc, '后台页面共列出四项材料。其中软著证书和游戏自审自查报告是所有游戏都要过的门槛；版号批文和商标或 IP 资质属于条件项，是否提交取决于内购、版号或第三方权利使用情况。')
    make_table(doc,
        ['序号', '材料', '平台要求', '当前状态', '下一步'],
        [
            ('1', '计算机软件著作权登记证书', '所有游戏均需提供；证书审核通过后才能发布；修改证书会导致已备案信息失效。', '未取得', '以“一起胡牌 V1.0”申请；获证后上传清晰的 PDF 或扫描件。'),
            ('2', '游戏自审自查报告', '所有游戏均需自查并在平台确认；无不符合平台规范情况后才能发布。', '未确认', '按配套自查报告逐项核对，在后台点击“去确认”。'),
            ('3', '广电总局版号批文', '开通内购的企业小游戏，或已获得版号的游戏，必须提供有效批文；否则无法开通内购。', '当前版本未开通内购，暂不适用', '保持无内购；如要开通，先取得版号。'),
            ('4', '商标或 IP 资质', '使用商标或 IP 时，需上传相关原件及权利人证明。', '暂未发现使用第三方 IP，待核对', '有使用则补齐授权链；没有则不作为必交项。'),
        ],
        [1.2, 3.2, 5.4, 3.0, 3.2]
    )

    doc.add_heading('二、逐项办理说明', level=1)
    doc.add_heading('（一）计算机软件著作权登记证书', level=2)
    add_body(doc, '证书由国家版权局认定、中国版权保护中心受理审核后颁发。平台要求所有游戏提供，证书上的软件名称、版本号、著作权人应与后台信息、实际包体保持一致。当前尚未取得证书，不能进入正式发布环节。')

    add_body(doc, '建议先固定以下登记信息，再准备材料：')
    make_table(doc,
        ['项目', '建议填写'],
        [
            ('软件名称', '一起胡牌'),
            ('版本号', 'V1.0'),
            ('软件类别', '游戏软件'),
            ('开发完成日期', '2026年11月20日'),
            ('发表状态', '未发表（如已公开测试，按实际情况填写）'),
            ('著作权人', '[个人姓名或公司名称]'),
            ('权利取得方式', '原始取得'),
            ('权利范围', '全部权利'),
        ],
        [4.0, 12.0]
    )
    add_body(doc, '申请材料通常包括：申请表、著作权人身份证明、源代码、软件说明书和权属证明；委托代办时另附委托书。个人申请提交身份证，公司申请提交营业执照；职务开发、合作开发或委托开发的情形，要能说明权利归属。')
    add_body(doc, '源代码一般提交前三十页和后三十页，每页五十行，不足六十页则全部提交；最后一页应为程序结尾。说明书应写清功能模块、运行环境、操作流程和技术特点。具体页数和格式以中国版权保护中心当期要求为准。')
    add_body(doc, '取得证书后，在后台“立即上传”位置提交 PDF 或清晰扫描件。平台明确提示，修改证书会导致已备案信息失效；因此证书下发后不要随意改名、改版本或改著作权人。截图中的“小游戏软著服务特惠”是平台提供的代办入口，证书仍由版权中心出具，是否使用由你自行判断。')

    doc.add_heading('（二）游戏自审自查报告', level=2)
    add_body(doc, '这一项在后台是“去确认”，不是必须上传一份自制 PDF。平台要求所有游戏完成自查并确认结果，确认无不符合项后才能发布。配套文件《游戏自审自查报告_一起胡牌V1.0.docx》是内部底稿，用于逐项核对和留存，不替代后台确认。')
    add_body(doc, '重点核对内容安全、玩法与付费、未成年人保护、隐私与权限、广告与外链、知识产权、技术安全、客服与举报入口。确认前先准备当前版本截图、隐私政策或用户协议、客服联系方式、素材来源清单，避免后台问到细节时无法说明。')

    doc.add_heading('（三）广电总局版号批文', level=2)
    add_body(doc, '当前版本是单机、无充值、无提现、无实物兑换，按截图规则暂不需要版号，也不要在后台上传自制“批文”。一旦开通内购，或作为已获版号游戏提交，就必须提供有效的《国家新闻出版广电总局局函件》（版号），否则内购功能无法开通。')
    add_body(doc, '版号需要出版单位、主管部门按正式流程申报，不是平台上传材料能替代的。当前阶段建议保持无内购，先把单机版本跑通；要商业化时再单独评估版号和内购资质。')

    doc.add_heading('（四）商标或 IP 资质', level=2)
    add_body(doc, '只有使用商标、文学或影视作品、动漫角色、音乐等第三方权利内容时才需要。要上传原件和权利人证明；有转授权的，要把授权链补完整。当前版本按自有素材准备，发布前逐项登记美术、音频、字体和 SDK 来源。')
    add_body(doc, '“一起胡牌”作为游戏名称，不等同于已注册商标。如后续要做品牌保护，可以另行申请商标；但这不是本次上架的必交项。提交前仍建议做一次商标和名称检索，避免与在先权利冲突。')

    doc.add_heading('三、上传前一致性核对', level=1)
    add_body(doc, '平台审核看的是材料、后台和实际包体三者一致。当前工程、Windows 包和启动页已统一为“一起胡牌”，提交前再核对一次实际包体，确保没有旧名“巷口麻将”残留。')
    make_table(doc,
        ['核对项', '要求', '当前情况或动作'],
        [
            ('游戏名称', '后台、软著、包体、启动页一致', '统一为“一起胡牌”'),
            ('版本号', '后台、软著、包体一致', '统一为 V1.0'),
            ('运营主体', '与身份证明或营业执照一致', '填写 [运营主体]'),
            ('软著著作权人', '与运营主体一致，或有授权', '申请前确认'),
            ('实际包体', '与提交版本一致，无测试入口和调试字样', '已重新出包，提交前复核'),
            ('隐私政策与用户协议', '可访问，内容与实际权限一致', '补齐并放到后台'),
            ('客服与举报', '有有效联系方式', '填写 [客服邮箱或电话]'),
            ('付费', '当前无内购、提现、实物兑换', '保持；如变更先补版号'),
        ],
        [3.6, 7.0, 5.4]
    )

    doc.add_heading('四、软著申请材料清单', level=1)
    add_body(doc, '软著是当前最需要先启动的一项。先把名称、版本、开发完成日期、发表状态、著作权人五项定下来，再整理代码和说明书；中途改名会牵连证书和平台备案。')
    make_table(doc,
        ['材料', '是否必须', '准备要点', '当前状态'],
        [
            ('申请表', '必须', '在版权中心系统填写，名称和版本与证书一致', '未准备'),
            ('身份证明', '必须', '个人身份证；公司营业执照', '待确认'),
            ('源代码', '必须', '前三十页加后三十页，每页五十行；不足六十页全部提交', '未整理'),
            ('软件说明书', '必须', '功能、运行环境、操作流程、技术特点', '未整理'),
            ('权属证明', '视情况', '职务、合作或委托开发时提供', '待确认'),
            ('代理委托书', '视情况', '找代理机构时提供', '待确认'),
        ],
        [3.0, 2.2, 7.6, 3.2]
    )

    doc.add_heading('五、风险与提醒', level=1)
    add_body(doc, '第一，抖音官方目前仍表示棋牌类小游戏暂不开放新申请，中式棋牌主要开放棋类。四项材料是平台通用资质要求，备齐不等于棋牌类一定过审，提交前要以平台最新审核口径为准。')
    add_body(doc, '第二，软著证书证明著作权归属，不等于版号，也不等于上架许可；版号也不能替代平台对棋牌品类的准入判断。不要把“有证书”理解成“一定能上线”。')
    add_body(doc, '第三，不要上传伪造、拼接或修改过的证书或批文。平台已提示修改证书会导致备案失效；伪造材料会带来账号和主体风险。')
    add_body(doc, '第四，建议先用单机 Demo 验证玩法、留存和用户反馈，再决定是否投入软著、版号、商标和企业主体的成本。')
    add_body(doc, '第五，“一起胡牌”四个字，长度低调，符合常见名称习惯；但正式提交前仍要做商标和名称检索，确保不会和在先权利冲突。')

    doc.add_heading('附录：上传前核对表', level=1)
    make_table(doc,
        ['核对', '事项'],
        [
            ('□', '游戏名称统一为“一起胡牌”'),
            ('□', '版本号统一为 V1.0'),
            ('□', '软著证书已取得，名称、版本、著作权人一致'),
            ('□', '后台“游戏自审自查报告”已完成确认'),
            ('□', '版号：当前不适用或已取得（二选一）'),
            ('□', '商标或 IP：当前不适用或授权材料已齐（二选一）'),
            ('□', '实际包体已统一为“一起胡牌”，无调试内容'),
            ('□', '隐私政策、用户协议、客服入口可访问'),
            ('□', '上传文件为清晰 PDF 或 JPG，文件名规范'),
        ],
        [1.6, 14.4]
    )

    path = os.path.join(OUT_DIR, '抖音小游戏上线材料清单_一起胡牌V1.0_修订版.docx')
    doc.save(path)
    return path


def create_self_review_doc():
    doc = Document()
    setup_document(doc)
    doc.core_properties.title = '游戏自审自查报告'
    doc.core_properties.subject = '一起胡牌 V1.0 游戏自审自查底稿'
    doc.core_properties.author = 'TTMJ Project'

    p = doc.add_paragraph('游戏自审自查报告', style='Title')
    p = doc.add_paragraph('游戏名称：一起胡牌（V1.0）', style='Subtitle')

    add_meta_table(doc, [
        ('游戏名称', '一起胡牌'),
        ('版本号', 'V1.0'),
        ('开发主体', '[开发主体]'),
        ('运营主体', '[运营主体]'),
        ('上线平台', '抖音小游戏'),
        ('自查日期', '2026年11月20日'),
        ('自查范围', '当前提交版本的全部内容、功能、素材和 SDK'),
    ])
    add_small_note(doc, '声明：本文件是提交前的内部自查底稿，用于逐项核对和留存；平台后台要求点击“去确认”，最终以平台问卷确认结果为准。标注 [待确认] 的项目，须由运营主体核实后填写。')

    doc.add_heading('一、基本信息', level=1)
    add_body(doc, '游戏类型为单机麻将休闲游戏，主要玩法是四人 AI 对局，包含血战到底、极速血战、新手练习、高倍血战四种节奏。当前版本未接入内购、提现、话费或实物兑换；好友房为本地房号加 AI 补位演示，不是实时联网房间。')

    doc.add_heading('二、内容安全自查', level=1)
    add_body(doc, '以下结果须由运营主体逐项复核后勾选，不能仅凭模板直接提交。')
    make_table(doc,
        ['检查项', '结果', '说明'],
        [
            ('政治敏感、地图与标志', '未发现', '不含政治人物、敏感事件、错误地图或不当标志。'),
            ('色情低俗', '未发现', '不含裸露、性暗示、低俗擦边内容。'),
            ('暴力血腥与恐怖', '未发现', '不含血腥、恐怖、虐待或引人不适的内容。'),
            ('赌博与真实货币', '未发现', '麻将仅为虚拟牌局；无充值、提现、话费或实物兑换。'),
            ('毒品、枪支与违禁品', '未发现', '不含相关展示、交易或使用教程。'),
            ('违法犯罪教程', '未发现', '不含诈骗、黑客、逃避监管等内容。'),
            ('封建迷信', '未发现', '不含算命、改运、风水诱导消费。'),
            ('侮辱与歧视', '未发现', '不含地域、性别、民族、宗教等歧视性表达。'),
        ],
        [5.0, 2.6, 8.4]
    )

    doc.add_heading('三、玩法与付费合规', level=1)
    add_body(doc, '当前版本所有对局为单机 AI 对局，铜钱和积分为虚拟数值，不可提现，不可兑换话费或实物，不涉及真实货币下注。未接入支付 SDK。好友房不涉及房间费、入场费或抽成。')
    add_body(doc, '如后续增加内购、广告、赛事报名或奖励兑换，先做付费点合规评估；开通内购前取得版号，并在平台补充相应资质。不得设置诱导充值、抽奖回本、提现暗示等机制。')

    doc.add_heading('四、未成年人保护', level=1)
    add_body(doc, '当前版本未接入支付，不向未成年人提供付费服务。若平台要求，接入实名认证、防沉迷或家长监护能力，并在界面和隐私政策中提示适度游戏。')
    add_body(doc, '不设置诱导未成年人充值、分享解锁、抽奖等机制。客服和举报入口保持可用，发现未成年人消费或不当内容时及时处理。')

    doc.add_heading('五、数据、隐私与技术安全', level=1)
    make_table(doc,
        ['检查项', '自查情况'],
        [
            ('个人信息收集', '当前版本未主动收集姓名、手机号、位置、通讯录等；如 SDK 采集设备信息，按隐私政策披露。'),
            ('权限', '仅申请运行必需权限，不申请与玩法无关的权限。'),
            ('数据安全', '不向境外传输；不留存不必要的个人数据。[待确认]'),
            ('外链与导流', '不含外链、二维码导流或站外交易入口。'),
            ('恶意代码', '包体来自自有工程，未发现恶意代码或病毒。[待确认]'),
            ('广告', '当前未主动展示第三方广告；如接入，先审核广告内容。[待确认]'),
        ],
        [4.6, 11.4]
    )

    doc.add_heading('六、知识产权与素材来源', level=1)
    add_body(doc, '游戏名称为“一起胡牌”。当前版本未使用第三方文学、影视或动漫 IP。美术、音频、字体、插件和 SDK 来源应逐项登记；使用第三方素材的，保留授权文件；使用开源组件的，遵守相应许可证。')
    make_table(doc,
        ['素材类别', '来源或授权', '状态'],
        [
            ('美术', '[原创、委托或购买]', '待登记'),
            ('音频', '[原创或授权]', '待登记'),
            ('字体', '[系统字体或开源字体]', '待核对'),
            ('SDK 与插件', '[Unity、抖音 SDK 等]', '按许可证使用'),
        ],
        [3.4, 8.0, 4.6]
    )

    doc.add_heading('七、自查结论', level=1)
    add_body(doc, '经对当前提交版本逐项核对，未发现政治敏感、色情低俗、暴力恐怖、赌博、违法犯罪教程、封建迷信、侮辱歧视等不符合平台规范的内容；付费、未成年人和隐私项目按当前单机、无内购形态控制。标注 [待确认] 的项目完成核实后，结论为“未发现不符合平台规范的情况”。')
    add_body(doc, '本报告不替代平台后台确认。如发现不符合项，立即整改并重新自查，整改完成前不提交发布。')

    doc.add_heading('八、承诺与签章', level=1)
    add_body(doc, '本主体承诺：提交的材料真实、完整，游戏内容与提交版本一致；对因材料不实或内容违规产生的后果承担责任，并接受平台复核与整改要求。')
    make_table(doc,
        ['签章项', '内容'],
        [
            ('运营主体（盖章或签字）', '____________________'),
            ('自查负责人', '____________________'),
            ('日期', '2026年11月20日'),
        ],
        [5.6, 10.4]
    )

    doc.add_heading('附表：自查确认清单', level=1)
    make_table(doc,
        ['确认', '事项'],
        [
            ('□', '已完成内容安全自查'),
            ('□', '已核对付费与虚拟货币规则'),
            ('□', '已核对未成年人保护措施'),
            ('□', '已核对隐私政策与权限'),
            ('□', '已核对素材来源与授权'),
            ('□', '已核对广告和外链'),
            ('□', '已保存版本截图和包体'),
            ('□', '已在后台完成“去确认”'),
        ],
        [1.6, 14.4]
    )

    path = os.path.join(OUT_DIR, '游戏自审自查报告_一起胡牌V1.0.docx')
    doc.save(path)
    return path


if __name__ == '__main__':
    p1 = create_main_doc()
    p2 = create_self_review_doc()
    print(p1)
    print(p2)
