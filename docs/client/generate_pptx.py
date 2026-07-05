"""Generate CoachForge.pptx from the slide content in presentation.md."""
from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.enum.shapes import MSO_SHAPE
import re
from pathlib import Path

INPUT = Path("docs/client/presentation.md")
OUTPUT = Path("docs/client/CoachForge.pptx")

# Dark theme palette
BG = RGBColor(0x0E, 0x12, 0x1A)         # near-black background
ACCENT = RGBColor(0x4F, 0xE5, 0xA4)     # mint green accent (CoachForge brand)
TEXT_PRIMARY = RGBColor(0xF4, 0xF6, 0xF8)
TEXT_SECONDARY = RGBColor(0xA8, 0xB2, 0xC0)
ACCENT_2 = RGBColor(0x7B, 0xC9, 0xF2)   # light blue for secondary highlights
DANGER = RGBColor(0xFF, 0x6B, 0x6B)
DIVIDER = RGBColor(0x2A, 0x2F, 0x3A)

prs = Presentation()
prs.slide_width = Inches(13.333)
prs.slide_height = Inches(7.5)
SLIDE_W = prs.slide_width
SLIDE_H = prs.slide_height

BLANK = prs.slide_layouts[6]


def set_bg(slide, color):
    bg = slide.background
    fill = bg.fill
    fill.solid()
    fill.fore_color.rgb = color


def add_accent_bar(slide):
    bar = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, 0, SLIDE_W, Inches(0.08))
    bar.line.fill.background()
    bar.fill.solid()
    bar.fill.fore_color.rgb = ACCENT
    bar.shadow.inherit = False


def add_textbox(slide, left, top, width, height, text, font_size=18, color=TEXT_PRIMARY, bold=False, align=PP_ALIGN.LEFT, anchor=MSO_ANCHOR.TOP):
    tb = slide.shapes.add_textbox(left, top, width, height)
    tf = tb.text_frame
    tf.word_wrap = True
    tf.margin_left = 0
    tf.margin_right = 0
    tf.vertical_anchor = anchor
    p = tf.paragraphs[0]
    p.alignment = align
    run = p.add_run()
    run.text = text
    run.font.size = Pt(font_size)
    run.font.color.rgb = color
    run.font.bold = bold
    run.font.name = "Helvetica Neue"
    return tb


def add_multiline(slide, left, top, width, height, lines, default_size=18, color=TEXT_PRIMARY):
    """lines: list of (text, size, color, bold) tuples; or just strings."""
    tb = slide.shapes.add_textbox(left, top, width, height)
    tf = tb.text_frame
    tf.word_wrap = True
    tf.margin_left = 0
    tf.margin_right = 0
    for i, line in enumerate(lines):
        if i == 0:
            p = tf.paragraphs[0]
        else:
            p = tf.add_paragraph()
        if isinstance(line, str):
            text, size, c, bold = line, default_size, color, False
        else:
            text, size, c, bold = line[0], line[1], (line[2] if len(line) > 2 else color), (line[3] if len(line) > 3 else False)
        run = p.add_run()
        run.text = text
        run.font.size = Pt(size)
        run.font.color.rgb = c
        run.font.bold = bold
        run.font.name = "Helvetica Neue"
    return tb


def add_pill(slide, left, top, width, height, text, color=ACCENT):
    pill = slide.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, width, height)
    pill.adjustments[0] = 0.5
    pill.line.fill.background()
    pill.fill.solid()
    pill.fill.fore_color.rgb = color
    tf = pill.text_frame
    tf.margin_left = Inches(0.1)
    tf.margin_right = Inches(0.1)
    tf.vertical_anchor = MSO_ANCHOR.MIDDLE
    p = tf.paragraphs[0]
    p.alignment = PP_ALIGN.CENTER
    run = p.add_run()
    run.text = text
    run.font.size = Pt(11)
    run.font.color.rgb = BG
    run.font.bold = True
    run.font.name = "Helvetica Neue"
    return pill


def add_slide_title(slide, title, subtitle=None):
    add_textbox(slide, Inches(0.6), Inches(0.4), Inches(12), Inches(0.7), title, font_size=36, color=TEXT_PRIMARY, bold=True)
    if subtitle:
        add_textbox(slide, Inches(0.6), Inches(1.1), Inches(12), Inches(0.4), subtitle, font_size=16, color=TEXT_SECONDARY)
    add_textbox(slide, Inches(0.6), Inches(7.1), Inches(8), Inches(0.3), "CoachForge", font_size=10, color=ACCENT, bold=True)


def add_divider(slide, top):
    line = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0.6), top, Inches(12.1), Inches(0.02))
    line.line.fill.background()
    line.fill.solid()
    line.fill.fore_color.rgb = DIVIDER
    line.shadow.inherit = False


# -------- Slide 1: Cover --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)

# Big mark
mark = s.shapes.add_shape(MSO_SHAPE.OVAL, Inches(0.6), Inches(2.5), Inches(0.8), Inches(0.8))
mark.line.fill.background()
mark.fill.solid()
mark.fill.fore_color.rgb = ACCENT
mark.shadow.inherit = False

add_textbox(s, Inches(1.7), Inches(2.6), Inches(11), Inches(0.8), "CoachForge", font_size=56, color=TEXT_PRIMARY, bold=True)
add_textbox(s, Inches(0.6), Inches(3.6), Inches(12), Inches(0.6), "AI training-program builder with athlete memory for online coaches",
            font_size=24, color=ACCENT)
add_textbox(s, Inches(0.6), Inches(4.5), Inches(12), Inches(0.5), "A multi-tenant SaaS for online fitness coaches.",
            font_size=18, color=TEXT_SECONDARY)

# Author line
add_textbox(s, Inches(0.6), Inches(6.4), Inches(12), Inches(0.4), "CoachForge Product Team  ·  2026-07-02",
            font_size=14, color=TEXT_SECONDARY)


# -------- Slide 2: The problem --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "The problem", "Online coaches run their practice on three disconnected tools.")
add_divider(s, Inches(1.6))

bullets = [
    "Spreadsheet for athlete profiles",
    "Standalone program template",
    "Chat for check-ins",
    "Separate dashboard for wearable data",
    "Email for approvals",
]
add_multiline(s, Inches(0.6), Inches(2.0), Inches(7), Inches(3.5),
              [("• " + b, 20, TEXT_PRIMARY) for b in bullets])

# Right-side cost box
box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(8.0), Inches(2.0), Inches(4.7), Inches(4.5))
box.adjustments[0] = 0.05
box.line.color.rgb = DANGER
box.line.width = Pt(1.5)
box.fill.solid()
box.fill.fore_color.rgb = RGBColor(0x1F, 0x18, 0x1A)
box.shadow.inherit = False

add_textbox(s, Inches(8.2), Inches(2.2), Inches(4.4), Inches(0.5), "THE COST", font_size=14, color=DANGER, bold=True)
add_multiline(s, Inches(8.2), Inches(2.8), Inches(4.4), Inches(3.5), [
    ("Coaches lose context", 16, DANGER, True),
    ("no single record per athlete", 12, TEXT_SECONDARY),
    (" ", 8, TEXT_SECONDARY),
    ("Programs don't adapt", 16, DANGER, True),
    ("soreness data sits in chat,", 12, TEXT_SECONDARY),
    ("never feeds back", 12, TEXT_SECONDARY),
    (" ", 8, TEXT_SECONDARY),
    ("Linear scaling", 16, DANGER, True),
    ("every new athlete adds hours", 12, TEXT_SECONDARY),
])


# -------- Slide 3: Before / after --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Before / after", "Same coach, different tooling.")
add_divider(s, Inches(1.6))

# Two columns
col1_left = Inches(0.6)
col2_left = Inches(6.95)
col_width = Inches(6.0)
col_top = Inches(2.0)
col_height = Inches(4.7)

# Before column
box1 = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, col1_left, col_top, col_width, col_height)
box1.adjustments[0] = 0.05
box1.line.color.rgb = DANGER
box1.line.width = Pt(1.5)
box1.fill.solid()
box1.fill.fore_color.rgb = RGBColor(0x1F, 0x18, 0x1A)
box1.shadow.inherit = False
add_textbox(s, col1_left + Inches(0.3), col_top + Inches(0.2), col_width - Inches(0.6), Inches(0.5), "TODAY", font_size=18, color=DANGER, bold=True)
add_multiline(s, col1_left + Inches(0.3), col_top + Inches(0.9), col_width - Inches(0.6), col_height - Inches(1.0), [
    ("30 athletes, 30 weekly program decisions", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Read every check-in, summarize by hand", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Decide progressive overload from memory", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Watch wearable provider go down", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Lose context when a chat scrolls", 14, TEXT_PRIMARY),
])

# After column
box2 = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, col2_left, col_top, col_width, col_height)
box2.adjustments[0] = 0.05
box2.line.color.rgb = ACCENT
box2.line.width = Pt(1.5)
box2.fill.solid()
box2.fill.fore_color.rgb = RGBColor(0x12, 0x21, 0x1A)
box2.shadow.inherit = False
add_textbox(s, col2_left + Inches(0.3), col_top + Inches(0.2), col_width - Inches(0.6), Inches(0.5), "COACHFORGE", font_size=18, color=ACCENT, bold=True)
add_multiline(s, col2_left + Inches(0.3), col_top + Inches(0.9), col_width - Inches(0.6), col_height - Inches(1.0), [
    ("30 athletes, 5 review sessions", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Read 30-second AI summary", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("System suggests, coach approves", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Staleness indicator, last-known data", 14, TEXT_PRIMARY),
    (" ", 8, TEXT_SECONDARY),
    ("Longitudinal record per athlete", 14, TEXT_PRIMARY),
])


# -------- Slide 4: Who it's for --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Who it's for")
add_divider(s, Inches(1.6))

# Primary user card
card1 = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), Inches(2.0), Inches(6.0), Inches(2.5))
card1.adjustments[0] = 0.05
card1.line.color.rgb = ACCENT
card1.line.width = Pt(1.5)
card1.fill.solid()
card1.fill.fore_color.rgb = RGBColor(0x12, 0x21, 0x1A)
card1.shadow.inherit = False
add_textbox(s, Inches(0.9), Inches(2.2), Inches(5.5), Inches(0.5), "PRIMARY USER", font_size=12, color=ACCENT, bold=True)
add_textbox(s, Inches(0.9), Inches(2.7), Inches(5.5), Inches(0.5), "The online coach", font_size=22, color=TEXT_PRIMARY, bold=True)
add_multiline(s, Inches(0.9), Inches(3.3), Inches(5.5), Inches(1.3), [
    ("• Independent or small-practice", 14, TEXT_SECONDARY),
    ("• Strength / hypertrophy / endurance", 14, TEXT_SECONDARY),
    ("• Managing 5 to 200 athletes", 14, TEXT_SECONDARY),
    ("• Looking to scale without burning out", 14, TEXT_SECONDARY),
])

# Secondary user card
card2 = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.95), Inches(2.0), Inches(6.0), Inches(2.5))
card2.adjustments[0] = 0.05
card2.line.color.rgb = ACCENT_2
card2.line.width = Pt(1.5)
card2.fill.solid()
card2.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
card2.shadow.inherit = False
add_textbox(s, Inches(7.25), Inches(2.2), Inches(5.5), Inches(0.5), "SECONDARY USER", font_size=12, color=ACCENT_2, bold=True)
add_textbox(s, Inches(7.25), Inches(2.7), Inches(5.5), Inches(0.5), "The athlete", font_size=22, color=TEXT_PRIMARY, bold=True)
add_multiline(s, Inches(7.25), Inches(3.3), Inches(5.5), Inches(1.3), [
    ("• Mobile-friendly web view", 14, TEXT_SECONDARY),
    ("• See current program", 14, TEXT_SECONDARY),
    ("• Log workouts, submit weekly check-ins", 14, TEXT_SECONDARY),
])

# Out of scope
add_textbox(s, Inches(0.6), Inches(5.0), Inches(12.1), Inches(0.5), "OUT OF SCOPE (MVP)", font_size=12, color=TEXT_SECONDARY, bold=True)
add_textbox(s, Inches(0.6), Inches(5.5), Inches(12.1), Inches(0.5), "Assistant coaches · in-app messaging · payments · native mobile apps",
            font_size=14, color=TEXT_SECONDARY)


# -------- Slide 5: The athlete has memory --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "The athlete has memory")
add_divider(s, Inches(1.6))

# Center: a card with the memory diagram
center = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(2.0), Inches(2.0), Inches(9.3), Inches(4.5))
center.adjustments[0] = 0.05
center.line.color.rgb = ACCENT
center.line.width = Pt(1.5)
center.fill.solid()
center.fill.fore_color.rgb = RGBColor(0x12, 0x21, 0x1A)
center.shadow.inherit = False

add_textbox(s, Inches(2.3), Inches(2.2), Inches(9.0), Inches(0.4), "ATHLETE MEMORY", font_size=14, color=ACCENT, bold=True)
add_multiline(s, Inches(2.3), Inches(2.8), Inches(9.0), Inches(1.5), [
    ("• Programs   (every one, every phase, every deload)", 16, TEXT_PRIMARY),
    ("• Check-ins  (every week, with AI summaries)", 16, TEXT_PRIMARY),
    ("• Workouts   (every set, rep, load actually performed)", 16, TEXT_PRIMARY),
    ("• Wearable   (HRV, sleep, activity, recovery signals)", 16, TEXT_PRIMARY),
])

# Divider inside the card
inner = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(2.5), Inches(4.7), Inches(8.3), Inches(0.02))
inner.line.fill.background()
inner.fill.solid()
inner.fill.fore_color.rgb = DIVIDER
inner.shadow.inherit = False

add_textbox(s, Inches(2.3), Inches(4.8), Inches(9.0), Inches(0.4), "DRIVES", font_size=12, color=ACCENT, bold=True)
add_multiline(s, Inches(2.3), Inches(5.2), Inches(9.0), Inches(1.4), [
    ("1.  Personalized program generation", 14, TEXT_PRIMARY),
    ("2.  Check-in summarization", 14, TEXT_PRIMARY),
    ("3.  Adherence-driven adjustment suggestions", 14, TEXT_PRIMARY),
    ("4.  Wearable-aware readiness", 14, TEXT_PRIMARY),
])


# -------- Slide 6: Six features --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "What CoachForge does", "Six core features. All ship in MVP.")
add_divider(s, Inches(1.6))

features = [
    ("01", "Athlete profile & goal intake", "P1", "Onboard in <3 min", ACCENT),
    ("02", "Periodized program generation", "P1", "AI-built, coach-approved", ACCENT),
    ("03", "Progress tracking & auto-adjustment", "P2", "Adherence-driven suggestions", ACCENT_2),
    ("04", "Exercise library with substitutions", "P2", "Equipment + injury-aware", ACCENT_2),
    ("05", "Check-in summarization", "P3", "Coach-ready in 30 seconds", TEXT_SECONDARY),
    ("06", "Wearable data ingestion", "P3", "Apple Health, Garmin, Fitbit", TEXT_SECONDARY),
]

card_w = Inches(4.0)
card_h = Inches(1.6)
positions = [
    (Inches(0.6), Inches(2.0)),
    (Inches(4.7), Inches(2.0)),
    (Inches(8.8), Inches(2.0)),
    (Inches(0.6), Inches(3.8)),
    (Inches(4.7), Inches(3.8)),
    (Inches(8.8), Inches(3.8)),
]
for (num, title, prio, sub, color), (left, top) in zip(features, positions):
    card = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, card_w, card_h)
    card.adjustments[0] = 0.05
    card.line.color.rgb = color
    card.line.width = Pt(1.0)
    card.fill.solid()
    card.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
    card.shadow.inherit = False

    add_textbox(s, left + Inches(0.25), top + Inches(0.15), Inches(0.7), Inches(0.4), num, font_size=22, color=color, bold=True)
    add_pill(s, left + Inches(2.9), top + Inches(0.2), Inches(0.8), Inches(0.3), prio, color=color)
    add_textbox(s, left + Inches(0.25), top + Inches(0.65), card_w - Inches(0.5), Inches(0.4), title, font_size=15, color=TEXT_PRIMARY, bold=True)
    add_textbox(s, left + Inches(0.25), top + Inches(1.05), card_w - Inches(0.5), Inches(0.4), sub, font_size=11, color=TEXT_SECONDARY)

add_textbox(s, Inches(0.6), Inches(5.8), Inches(12.1), Inches(0.4), "P1 = must-have · P2 = should-have · P3 = nice-to-have",
            font_size=12, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)


# -------- Slide 7: Program lifecycle --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Program lifecycle", "Every program moves through these states.")
add_divider(s, Inches(1.6))

stages = [
    ("Draft", "Created by AI", ACCENT_2),
    ("InReview", "Presented to coach", ACCENT),
    ("Approved", "Coach has approved", ACCENT),
    ("Active", "Athlete is following", ACCENT),
    ("Completed", "Last session logged", ACCENT_2),
    ("Archived", "Retained per policy", TEXT_SECONDARY),
]

# Render as connected pill row
pill_w = Inches(1.85)
pill_h = Inches(1.4)
gap = Inches(0.1)
start_left = (SLIDE_W - (pill_w * 6 + gap * 5)) / 2
top = Inches(3.0)

for i, (stage, sub, color) in enumerate(stages):
    left = start_left + (pill_w + gap) * i
    pill = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, pill_w, pill_h)
    pill.adjustments[0] = 0.15
    pill.line.color.rgb = color
    pill.line.width = Pt(1.5)
    pill.fill.solid()
    pill.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
    pill.shadow.inherit = False

    add_textbox(s, left, top + Inches(0.15), pill_w, Inches(0.4), stage, font_size=15, color=color, bold=True, align=PP_ALIGN.CENTER)
    add_textbox(s, left, top + Inches(0.55), pill_w, Inches(0.6), sub, font_size=10, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)

    if i < len(stages) - 1:
        # Arrow
        arrow = s.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW, left + pill_w - Inches(0.05), top + Inches(0.5), gap + Inches(0.1), Inches(0.4))
        arrow.line.fill.background()
        arrow.fill.solid()
        arrow.fill.fore_color.rgb = color
        arrow.shadow.inherit = False

# Reject branch
add_textbox(s, Inches(0.6), Inches(5.0), Inches(12.1), Inches(0.5),
            "Reject: coach returns InReview → Draft for revisions.",
            font_size=14, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)
add_textbox(s, Inches(0.6), Inches(5.5), Inches(12.1), Inches(0.5),
            "Illegal transitions (e.g. archive an Active program) return 422 to the API.",
            font_size=12, color=DANGER, align=PP_ALIGN.CENTER)


# -------- Slide 8: Adjustment triggers --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Adjustment triggers", "The system suggests. The coach decides.")
add_divider(s, Inches(1.6))

# Banner
banner = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), Inches(2.0), Inches(12.1), Inches(0.7))
banner.adjustments[0] = 0.4
banner.line.fill.background()
banner.fill.solid()
banner.fill.fore_color.rgb = ACCENT
banner.shadow.inherit = False
add_textbox(s, Inches(0.6), Inches(2.0), Inches(12.1), Inches(0.7),
            "Every suggestion is logged in the audit trail. The coach approves or dismisses.",
            font_size=16, color=BG, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

# Table-like layout
triggers = [
    ("Adherence > 90%", "Progressive overload (load +2.5–5%)", ACCENT),
    ("Adherence 50–75%", "Extend current phase by one week", ACCENT_2),
    ("Adherence < 50%", "Deload week", DANGER),
    ("Athlete exceeds prescribed load", "Progression adjustments", ACCENT_2),
    ("Missed week", "Compensatory adjustments", ACCENT_2),
]

row_h = Inches(0.7)
row_top = Inches(3.0)
for i, (cond, sugg, color) in enumerate(triggers):
    top = row_top + row_h * i
    # Condition
    add_textbox(s, Inches(0.8), top, Inches(4.5), row_h, "▶  " + cond, font_size=14, color=TEXT_PRIMARY, anchor=MSO_ANCHOR.MIDDLE)
    # Arrow
    add_textbox(s, Inches(5.3), top, Inches(0.6), row_h, "→", font_size=18, color=color, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)
    # Suggestion
    add_textbox(s, Inches(6.0), top, Inches(6.7), row_h, sugg, font_size=14, color=color, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    # Divider
    if i < len(triggers) - 1:
        line = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0.8), top + row_h - Inches(0.02), Inches(11.5), Inches(0.01))
        line.line.fill.background()
        line.fill.solid()
        line.fill.fore_color.rgb = DIVIDER
        line.shadow.inherit = False


# -------- Slide 9: Degradation behavior --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Degradation behavior", "The system keeps working when a provider is down.")
add_divider(s, Inches(1.6))

# Two flows side by side
flow_y = Inches(2.2)
flow_h = Inches(3.2)

# Normal flow
box_n = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), flow_y, Inches(6.0), flow_h)
box_n.adjustments[0] = 0.03
box_n.line.color.rgb = ACCENT
box_n.line.width = Pt(1.0)
box_n.fill.solid()
box_n.fill.fore_color.rgb = RGBColor(0x12, 0x21, 0x1A)
box_n.shadow.inherit = False
add_textbox(s, Inches(0.8), flow_y + Inches(0.1), Inches(5.6), Inches(0.4), "NORMAL FLOW", font_size=12, color=ACCENT, bold=True)

normal_steps = [
    ("Coach", Inches(0.8)),
    ("API", Inches(2.0)),
    ("Apple Health", Inches(3.2)),
]
for label, x in normal_steps:
    box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, x, flow_y + Inches(0.7), Inches(1.4), Inches(0.7))
    box.adjustments[0] = 0.2
    box.line.color.rgb = ACCENT
    box.line.width = Pt(1.0)
    box.fill.solid()
    box.fill.fore_color.rgb = RGBColor(0x14, 0x21, 0x18)
    box.shadow.inherit = False
    add_textbox(s, x, flow_y + Inches(0.7), Inches(1.4), Inches(0.7), label, font_size=11, color=TEXT_PRIMARY, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

# Arrows in normal flow
for x in [Inches(2.2), Inches(3.4)]:
    arr = s.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW, x, flow_y + Inches(0.85), Inches(0.7), Inches(0.4))
    arr.line.fill.background()
    arr.fill.solid()
    arr.fill.fore_color.rgb = ACCENT
    arr.shadow.inherit = False

# Healthy indicator
add_textbox(s, Inches(0.8), flow_y + Inches(1.7), Inches(5.6), Inches(0.4), "→ Live data", font_size=14, color=ACCENT, bold=True)
add_textbox(s, Inches(0.8), flow_y + Inches(2.2), Inches(5.6), Inches(0.8),
            "Coach sees: today's metrics,\ncurrent state of every athlete.",
            font_size=12, color=TEXT_SECONDARY)

# Outage flow
box_o = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.95), flow_y, Inches(6.0), flow_h)
box_o.adjustments[0] = 0.03
box_o.line.color.rgb = DANGER
box_o.line.width = Pt(1.0)
box_o.fill.solid()
box_o.fill.fore_color.rgb = RGBColor(0x1F, 0x18, 0x1A)
box_o.shadow.inherit = False
add_textbox(s, Inches(7.15), flow_y + Inches(0.1), Inches(5.6), Inches(0.4), "OUTAGE", font_size=12, color=DANGER, bold=True)

outage_steps = [
    ("Coach", Inches(7.15)),
    ("API", Inches(8.35)),
    ("Apple ✗", Inches(9.55)),
]
for label, x in outage_steps:
    color = DANGER if "✗" in label else ACCENT
    box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, x, flow_y + Inches(0.7), Inches(1.4), Inches(0.7))
    box.adjustments[0] = 0.2
    box.line.color.rgb = color
    box.line.width = Pt(1.0)
    box.fill.solid()
    box.fill.fore_color.rgb = RGBColor(0x1A, 0x14, 0x14) if "✗" in label else RGBColor(0x14, 0x21, 0x18)
    box.shadow.inherit = False
    add_textbox(s, x, flow_y + Inches(0.7), Inches(1.4), Inches(0.7), label, font_size=11, color=color, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

for x in [Inches(8.55), Inches(9.75)]:
    arr = s.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW, x, flow_y + Inches(0.85), Inches(0.7), Inches(0.4))
    arr.line.fill.background()
    arr.fill.solid()
    arr.fill.fore_color.rgb = color
    arr.shadow.inherit = False

# Down arrow + staleness
down = s.shapes.add_shape(MSO_SHAPE.DOWN_ARROW, Inches(11.0), flow_y + Inches(1.5), Inches(0.6), Inches(0.6))
down.line.fill.background()
down.fill.solid()
down.fill.fore_color.rgb = DANGER
down.shadow.inherit = False
add_textbox(s, Inches(7.15), flow_y + Inches(1.7), Inches(5.6), Inches(0.4), "Circuit OPEN · staleness indicator", font_size=14, color=DANGER, bold=True)
add_textbox(s, Inches(7.15), flow_y + Inches(2.2), Inches(5.6), Inches(0.8),
            "Coach sees: \"last sync 14 min ago\".\nOutbox replays missed work on recovery.",
            font_size=12, color=TEXT_SECONDARY)

# Bottom note
add_textbox(s, Inches(0.6), Inches(6.0), Inches(12.1), Inches(0.5),
            "Outbound calls flow through Polly circuit breakers. Failed requests are enqueued in the transactional outbox.",
            font_size=12, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)


# -------- Slide 10: Coach's day --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "A coach's day", "The system handles the plumbing. The coach reviews and approves.")
add_divider(s, Inches(1.6))

blocks = [
    ("Morning · 5 min", "Read 4 AI check-in summaries", "Each summary < 30s after submission. Note 1 athlete with 50% adherence drop.", ACCENT),
    ("Morning · 10 min", "Review 1 athlete, approve suggestion", "Adherence < 50% → deload week. Coach approves. Program advances Approved → Active.", ACCENT_2),
    ("Lunch · 15 min", "Onboard new athlete, generate program", "Profile + goals + equipment. Generate 12-week program (AI: 18s). Review, tweak, approve.", ACCENT),
    ("Afternoon", "Wearable recovers automatically", "Apple Health down 20 min — staleness shown, last-known data. Connection recovers. Outbox replays 4 missed syncs. Coach does nothing.", TEXT_SECONDARY),
]

card_h = Inches(1.1)
top = Inches(2.1)
for i, (when, what, detail, color) in enumerate(blocks):
    left = Inches(0.6)
    t = top + card_h * i + Inches(0.1) * i
    # Time pill
    add_pill(s, left, t, Inches(1.7), Inches(0.5), when, color=color)
    # Title
    add_textbox(s, left + Inches(2.0), t, Inches(10.5), Inches(0.4), what, font_size=15, color=TEXT_PRIMARY, bold=True)
    # Detail
    add_textbox(s, left + Inches(2.0), t + Inches(0.45), Inches(10.5), Inches(0.6), detail, font_size=12, color=TEXT_SECONDARY)


# -------- Slide 11: Architecture --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Architecture", "Three layers, one database, one message bus.")
add_divider(s, Inches(1.6))

# Top row: Blazor WASM and AI
def small_box(left, top, w, h, label, color, sub=""):
    box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, w, h)
    box.adjustments[0] = 0.05
    box.line.color.rgb = color
    box.line.width = Pt(1.0)
    box.fill.solid()
    box.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
    box.shadow.inherit = False
    add_textbox(s, left, top + Inches(0.1), w, Inches(0.4), label, font_size=12, color=color, bold=True, align=PP_ALIGN.CENTER)
    if sub:
        add_textbox(s, left, top + Inches(0.5), w, Inches(0.4), sub, font_size=9, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)
    return box


# Layer 1: Frontend
small_box(Inches(0.6), Inches(2.0), Inches(2.4), Inches(0.9), "Blazor WASM", ACCENT, "(PWA — coach + athlete)")

# Center: API
api_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(4.2), Inches(2.0), Inches(4.8), Inches(2.4))
api_box.adjustments[0] = 0.05
api_box.line.color.rgb = ACCENT
api_box.line.width = Pt(1.5)
api_box.fill.solid()
api_box.fill.fore_color.rgb = RGBColor(0x14, 0x21, 0x18)
api_box.shadow.inherit = False
add_textbox(s, Inches(4.2), Inches(2.1), Inches(4.8), Inches(0.4), "ASP.NET Core API", font_size=16, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)
add_multiline(s, Inches(4.4), Inches(2.6), Inches(4.4), Inches(1.7), [
    ("• MediatR CQRS", 11, TEXT_PRIMARY),
    ("• FluentValidation", 11, TEXT_PRIMARY),
    ("• OpenTelemetry", 11, TEXT_PRIMARY),
    ("• Serilog", 11, TEXT_PRIMARY),
])

# AI service
small_box(Inches(10.0), Inches(2.0), Inches(2.7), Inches(0.9), "Python AI", ACCENT_2, "LangChain · LlamaIndex")

# Middle row: PostgreSQL + Redis
pg_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), Inches(4.7), Inches(8.5), Inches(2.0))
pg_box.adjustments[0] = 0.05
pg_box.line.color.rgb = ACCENT
pg_box.line.width = Pt(1.5)
pg_box.fill.solid()
pg_box.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
pg_box.shadow.inherit = False
add_textbox(s, Inches(0.6), Inches(4.8), Inches(8.5), Inches(0.4), "PostgreSQL 16  +  pgvector", font_size=14, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)
add_multiline(s, Inches(0.8), Inches(5.3), Inches(8.1), Inches(1.4), [
    ("• Row-level security (RLS) — tenant isolation at the database", 12, TEXT_PRIMARY),
    ("• Append-only audit log (database rejects UPDATE/DELETE)", 12, TEXT_PRIMARY),
    ("• Transactional outbox table", 12, TEXT_PRIMARY),
    ("• Vector embeddings for athlete memory retrieval", 12, TEXT_PRIMARY),
])

redis_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(9.4), Inches(4.7), Inches(3.4), Inches(2.0))
redis_box.adjustments[0] = 0.05
redis_box.line.color.rgb = ACCENT_2
redis_box.line.width = Pt(1.5)
redis_box.fill.solid()
redis_box.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
redis_box.shadow.inherit = False
add_textbox(s, Inches(9.4), Inches(4.8), Inches(3.4), Inches(0.4), "Redis", font_size=14, color=ACCENT_2, bold=True, align=PP_ALIGN.CENTER)
add_multiline(s, Inches(9.6), Inches(5.3), Inches(3.0), Inches(1.4), [
    ("• Idempotency keys", 12, TEXT_PRIMARY),
    ("• Session cache", 12, TEXT_PRIMARY),
])

# Bottom: Service bus
bus_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), Inches(6.9), Inches(12.1), Inches(0.5))
bus_box.adjustments[0] = 0.3
bus_box.line.fill.background()
bus_box.fill.solid()
bus_box.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
bus_box.shadow.inherit = False
add_textbox(s, Inches(0.6), Inches(6.9), Inches(12.1), Inches(0.5), "Azure Service Bus  (MassTransit outbox publisher)", font_size=12, color=ACCENT, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

# Arrows from API to AI and to PG/Redis
arr = s.shapes.add_shape(MSO_SHAPE.LEFT_RIGHT_ARROW, Inches(9.0), Inches(2.3), Inches(0.9), Inches(0.4))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT_2
arr.shadow.inherit = False
arr = s.shapes.add_shape(MSO_SHAPE.DOWN_ARROW, Inches(4.9), Inches(4.5), Inches(0.5), Inches(0.5))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT
arr.shadow.inherit = False
arr = s.shapes.add_shape(MSO_SHAPE.LEFT_RIGHT_ARROW, Inches(2.9), Inches(2.3), Inches(1.2), Inches(0.4))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT
arr.shadow.inherit = False
arr = s.shapes.add_shape(MSO_SHAPE.DOWN_ARROW, Inches(10.9), Inches(4.5), Inches(0.5), Inches(0.5))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT_2
arr.shadow.inherit = False
arr = s.shapes.add_shape(MSO_SHAPE.DOWN_ARROW, Inches(6.5), Inches(6.6), Inches(0.5), Inches(0.4))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT
arr.shadow.inherit = False


# -------- Slide 12: Tenant isolation --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Tenant isolation — by construction", "PostgreSQL RLS at the database, not just the application.")
add_divider(s, Inches(1.6))

# Two columns
left_x = Inches(0.6)
right_x = Inches(6.95)
col_w = Inches(6.0)
col_h = Inches(4.5)
col_y = Inches(2.0)

# App layer
app_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left_x, col_y, col_w, col_h)
app_box.adjustments[0] = 0.03
app_box.line.color.rgb = ACCENT
app_box.line.width = Pt(1.0)
app_box.fill.solid()
app_box.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
app_box.shadow.inherit = False
add_textbox(s, left_x, col_y + Inches(0.2), col_w, Inches(0.4), "APPLICATION LAYER", font_size=12, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)
add_textbox(s, left_x + Inches(0.3), col_y + Inches(0.9), col_w - Inches(0.6), Inches(0.5), "Coach A: query athletes", font_size=18, color=TEXT_PRIMARY, align=PP_ALIGN.CENTER)
add_textbox(s, left_x + Inches(0.3), col_y + Inches(1.7), col_w - Inches(0.6), Inches(0.5), "↓", font_size=24, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)
add_textbox(s, left_x + Inches(0.3), col_y + Inches(2.4), col_w - Inches(0.6), Inches(1.6),
            "Even a buggy WHERE clause\ncan't leak data.\nThe database refuses.",
            font_size=14, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

# DB layer
db_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, right_x, col_y, col_w, col_h)
db_box.adjustments[0] = 0.03
db_box.line.color.rgb = ACCENT_2
db_box.line.width = Pt(1.0)
db_box.fill.solid()
db_box.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
db_box.shadow.inherit = False
add_textbox(s, right_x, col_y + Inches(0.2), col_w, Inches(0.4), "DATABASE LAYER", font_size=12, color=ACCENT_2, bold=True, align=PP_ALIGN.CENTER)
add_textbox(s, right_x + Inches(0.3), col_y + Inches(0.9), col_w - Inches(0.6), Inches(0.5), "Policy:", font_size=18, color=TEXT_PRIMARY, align=PP_ALIGN.CENTER)
add_textbox(s, right_x + Inches(0.3), col_y + Inches(1.6), col_w - Inches(0.6), Inches(1.6),
            "WHERE tenant_id =\n       current_setting(\n         'app.tenant_id', true)\n\n(set by middleware per request)",
            font_size=13, color=ACCENT_2, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

# Footer
add_textbox(s, Inches(0.6), Inches(6.8), Inches(12.1), Inches(0.4),
            "No code path can read across coaches. Automated isolation tests verify this in CI.",
            font_size=12, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)


# -------- Slide 13: Audit + outbox --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Audit + outbox", "Every state change leaves a paper trail.")
add_divider(s, Inches(1.6))

# Top: Aggregate
top_y = Inches(2.0)
aggr = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(5.0), top_y, Inches(3.3), Inches(0.8))
aggr.adjustments[0] = 0.1
aggr.line.color.rgb = ACCENT
aggr.line.width = Pt(1.5)
aggr.fill.solid()
aggr.fill.fore_color.rgb = RGBColor(0x14, 0x21, 0x18)
aggr.shadow.inherit = False
add_textbox(s, Inches(5.0), top_y, Inches(3.3), Inches(0.8), "Aggregate root mutates", font_size=14, color=TEXT_PRIMARY, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

# Arrow
arr = s.shapes.add_shape(MSO_SHAPE.DOWN_ARROW, Inches(6.3), top_y + Inches(0.9), Inches(0.6), Inches(0.4))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT
arr.shadow.inherit = False
add_textbox(s, Inches(7.0), top_y + Inches(0.9), Inches(3.5), Inches(0.4), "same DB transaction", font_size=10, color=TEXT_SECONDARY)

# Middle: audit + outbox
mid_y = Inches(3.6)
audit = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), mid_y, Inches(6.0), Inches(1.4))
audit.adjustments[0] = 0.05
audit.line.color.rgb = ACCENT
audit.line.width = Pt(1.0)
audit.fill.solid()
audit.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
audit.shadow.inherit = False
add_textbox(s, Inches(0.8), mid_y + Inches(0.1), Inches(5.6), Inches(0.4), "audit_events", font_size=14, color=ACCENT, bold=True)
add_textbox(s, Inches(0.8), mid_y + Inches(0.5), Inches(5.6), Inches(0.5), "Append-only · database rejects UPDATE/DELETE", font_size=11, color=TEXT_SECONDARY)

outbox = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.95), mid_y, Inches(6.0), Inches(1.4))
outbox.adjustments[0] = 0.05
outbox.line.color.rgb = ACCENT_2
outbox.line.width = Pt(1.0)
outbox.fill.solid()
outbox.fill.solid()
outbox.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
outbox.shadow.inherit = False
add_textbox(s, Inches(7.15), mid_y + Inches(0.1), Inches(5.6), Inches(0.4), "outbox_messages", font_size=14, color=ACCENT_2, bold=True)
add_textbox(s, Inches(7.15), mid_y + Inches(0.5), Inches(5.6), Inches(0.5), "Enqueues the domain event for the relay", font_size=11, color=TEXT_SECONDARY)

# Arrow down
arr = s.shapes.add_shape(MSO_SHAPE.DOWN_ARROW, Inches(6.3), mid_y + Inches(1.5), Inches(0.6), Inches(0.4))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT
arr.shadow.inherit = False
add_textbox(s, Inches(7.0), mid_y + Inches(1.5), Inches(3.5), Inches(0.4), "outbox relay (background)", font_size=10, color=TEXT_SECONDARY)

# Bottom: Service Bus + Consumer
bot_y = Inches(5.7)
bus = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(2.5), bot_y, Inches(4.0), Inches(0.8))
bus.adjustments[0] = 0.1
bus.line.color.rgb = ACCENT
bus.line.width = Pt(1.0)
bus.fill.solid()
bus.fill.fore_color.rgb = RGBColor(0x14, 0x21, 0x18)
bus.shadow.inherit = False
add_textbox(s, Inches(2.5), bot_y, Inches(4.0), Inches(0.8), "Azure Service Bus", font_size=14, color=ACCENT, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

arr = s.shapes.add_shape(MSO_SHAPE.RIGHT_ARROW, Inches(6.7), bot_y + Inches(0.2), Inches(0.6), Inches(0.4))
arr.line.fill.background()
arr.fill.solid()
arr.fill.fore_color.rgb = ACCENT
arr.shadow.inherit = False

cons = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(7.5), bot_y, Inches(4.5), Inches(0.8))
cons.adjustments[0] = 0.1
cons.line.color.rgb = ACCENT_2
cons.line.width = Pt(1.0)
cons.fill.solid()
cons.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
cons.shadow.inherit = False
add_textbox(s, Inches(7.5), bot_y, Inches(4.5), Inches(0.8), "MassTransit consumer", font_size=14, color=ACCENT_2, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)
add_textbox(s, Inches(7.5), bot_y + Inches(0.5), Inches(4.5), Inches(0.4), "idempotent · DLQ on failure", font_size=10, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)

# Guarantee banner
add_textbox(s, Inches(0.6), Inches(6.8), Inches(12.1), Inches(0.4),
            "Guarantee: an event is never published without the underlying state change committing first.",
            font_size=12, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)


# -------- Slide 14: Tech stack --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Tech stack")
add_divider(s, Inches(1.6))

stack = [
    ("Backend", ".NET 10, ASP.NET Core, EF Core, MediatR, MassTransit", ACCENT),
    ("Frontend", "Blazor WebAssembly (PWA — installable on iOS/Android)", ACCENT),
    ("AI services", "Python 3.12, LangChain, LlamaIndex, Semantic Kernel", ACCENT_2),
    ("Database", "PostgreSQL 16 + pgvector", ACCENT),
    ("Resilience", "Polly v8 per-provider circuit breakers", ACCENT_2),
    ("Observability", "OpenTelemetry → Azure Monitor", ACCENT),
    ("Container orchestration", "Azure Kubernetes Service", ACCENT_2),
    ("CI/CD", "GitHub Actions (native, OIDC for cloud deploys)", ACCENT),
]

row_h = Inches(0.5)
top = Inches(2.0)
for i, (label, desc, color) in enumerate(stack):
    t = top + row_h * i
    # Label
    add_textbox(s, Inches(0.6), t, Inches(2.5), row_h, label, font_size=12, color=color, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    # Description
    add_textbox(s, Inches(3.2), t, Inches(9.5), row_h, desc, font_size=12, color=TEXT_PRIMARY, anchor=MSO_ANCHOR.MIDDLE)
    # Divider
    if i < len(stack) - 1:
        line = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0.6), t + row_h - Inches(0.02), Inches(12.1), Inches(0.01))
        line.line.fill.background()
        line.fill.solid()
        line.fill.fore_color.rgb = DIVIDER
        line.shadow.inherit = False


# -------- Slide 15: Performance & scale --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Performance & scale", "MVP target: 1,000 coaches × 50 athletes = 50,000 athletes")
add_divider(s, Inches(1.6))

# Big number banner
banner = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), Inches(2.0), Inches(12.1), Inches(0.8))
banner.adjustments[0] = 0.4
banner.line.fill.background()
banner.fill.solid()
banner.fill.fore_color.rgb = ACCENT
banner.shadow.inherit = False
add_textbox(s, Inches(0.6), Inches(2.0), Inches(12.1), Inches(0.8), "50,000 athletes  ·  1,000 concurrent coaches  ·  0 cross-tenant access",
            font_size=18, color=BG, bold=True, align=PP_ALIGN.CENTER, anchor=MSO_ANCHOR.MIDDLE)

metrics = [
    ("< 200ms", "API read (p95)"),
    ("< 400ms", "API write (p95)"),
    ("< 30s", "Program generation (p95)"),
    ("< 30s", "Check-in summary (p95)"),
    ("< 5s", "Adherence dashboard (p95)"),
    ("0", "Cross-tenant access (automated test)"),
    ("7 years", "Athlete history retention"),
]

cols = 4
card_w = Inches(2.9)
card_h = Inches(1.5)
start_left = (SLIDE_W - (card_w * cols + Inches(0.3) * (cols - 1))) / 2
top = Inches(3.4)
for i, (value, label) in enumerate(metrics):
    col = i % cols
    row = i // cols
    if i == 6:
        # Center the last one
        left = (SLIDE_W - card_w) / 2
        top_y = top + card_h + Inches(0.3)
    else:
        left = start_left + (card_w + Inches(0.3)) * col
        top_y = top + card_h * row + Inches(0.3) * row
    card = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top_y, card_w, card_h)
    card.adjustments[0] = 0.05
    card.line.color.rgb = ACCENT_2
    card.line.width = Pt(1.0)
    card.fill.solid()
    card.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
    card.shadow.inherit = False
    add_textbox(s, left, top_y + Inches(0.2), card_w, Inches(0.6), value, font_size=28, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)
    add_textbox(s, left, top_y + Inches(0.85), card_w, Inches(0.5), label, font_size=11, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)


# -------- Slide 16: Security & privacy --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Security & privacy")
add_divider(s, Inches(1.6))

practices = [
    ("Authentication", "Microsoft Entra ID (OIDC/OAuth2)"),
    ("Tenant isolation", "PostgreSQL RLS, not just application"),
    ("Encryption in transit", "TLS 1.3"),
    ("Encryption at rest", "PII columns encrypted with AES-GCM, key in Azure Key Vault"),
    ("Audit trail", "Append-only, database-rejected UPDATE/DELETE"),
    ("GDPR / CCPA", "Per-tenant export and deletion"),
    ("Secrets", "All in Azure Key Vault, never in code or images"),
    ("OWASP Top 10", "Input validation, output encoding, rate limiting, WAF"),
    ("AI evaluation gating", "Every prompt change passes a regression test"),
]

row_h = Inches(0.4)
top = Inches(2.0)
for i, (label, desc) in enumerate(practices):
    t = top + row_h * i
    add_textbox(s, Inches(0.6), t, Inches(3.0), row_h, label, font_size=12, color=ACCENT, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    add_textbox(s, Inches(3.7), t, Inches(9.0), row_h, desc, font_size=12, color=TEXT_PRIMARY, anchor=MSO_ANCHOR.MIDDLE)
    if i < len(practices) - 1:
        line = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0.6), t + row_h - Inches(0.02), Inches(12.1), Inches(0.01))
        line.line.fill.background()
        line.fill.solid()
        line.fill.fore_color.rgb = DIVIDER
        line.shadow.inherit = False


# -------- Slide 17: Why different --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Why CoachForge is different", "Three structural differences.")
add_divider(s, Inches(1.6))

# Three big cards
diffs = [
    ("1.", "The athlete has memory", "Every program, check-in, workout, and wearable metric in one longitudinal record.", ACCENT),
    ("2.", "The coach is the gatekeeper", "AI suggests. The coach decides. The system never modifies an athlete's program unilaterally.", ACCENT_2),
    ("3.", "The system degrades gracefully", "Never blocks on a third party. Staleness indicators, last-known data, outbox replay on recovery.", ACCENT),
]

card_w = Inches(4.0)
card_h = Inches(3.5)
gap = Inches(0.2)
start_left = (SLIDE_W - (card_w * 3 + gap * 2)) / 2
top = Inches(2.2)

for i, (num, title, desc, color) in enumerate(diffs):
    left = start_left + (card_w + gap) * i
    card = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, card_w, card_h)
    card.adjustments[0] = 0.05
    card.line.color.rgb = color
    card.line.width = Pt(1.5)
    card.fill.solid()
    card.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
    card.shadow.inherit = False

    # Big number
    add_textbox(s, left, top + Inches(0.3), card_w, Inches(0.8), num, font_size=48, color=color, bold=True, align=PP_ALIGN.CENTER)
    # Title
    add_textbox(s, left + Inches(0.2), top + Inches(1.4), card_w - Inches(0.4), Inches(0.6), title, font_size=16, color=TEXT_PRIMARY, bold=True, align=PP_ALIGN.CENTER)
    # Description
    add_textbox(s, left + Inches(0.3), top + Inches(2.1), card_w - Inches(0.6), Inches(1.2), desc, font_size=12, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)


# -------- Slide 18: Roadmap --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Roadmap")
add_divider(s, Inches(1.6))

# Two columns: in MVP / post-MVP
col_w = Inches(6.0)
col_h = Inches(4.5)
col_y = Inches(2.0)

# In MVP
mvp_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.6), col_y, col_w, col_h)
mvp_box.adjustments[0] = 0.05
mvp_box.line.color.rgb = ACCENT
mvp_box.line.width = Pt(1.5)
mvp_box.fill.solid()
mvp_box.fill.fore_color.rgb = RGBColor(0x12, 0x21, 0x1A)
mvp_box.shadow.inherit = False
add_textbox(s, Inches(0.8), col_y + Inches(0.2), col_w - Inches(0.4), Inches(0.4), "IN MVP", font_size=14, color=ACCENT, bold=True)
add_multiline(s, Inches(0.8), col_y + Inches(0.7), col_w - Inches(0.4), col_h - Inches(1.0), [
    ("✓ Six core features", 14, TEXT_PRIMARY),
    ("✓ Athlete profile, program,", 13, TEXT_PRIMARY),
    ("  progress, library, check-in, wearable", 13, TEXT_PRIMARY),
    ("✓ Multi-tenant isolation", 14, TEXT_PRIMARY),
    ("✓ Audit trail", 14, TEXT_PRIMARY),
    ("✓ AI evaluation gating", 14, TEXT_PRIMARY),
    ("✓ Graceful degradation", 14, TEXT_PRIMARY),
])

# Post-MVP
post_box = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.95), col_y, col_w, col_h)
post_box.adjustments[0] = 0.05
post_box.line.color.rgb = ACCENT_2
post_box.line.width = Pt(1.5)
post_box.fill.solid()
post_box.fill.fore_color.rgb = RGBColor(0x12, 0x1A, 0x21)
post_box.shadow.inherit = False
add_textbox(s, Inches(7.15), col_y + Inches(0.2), col_w - Inches(0.4), Inches(0.4), "POST-MVP  (next 6–12 months)", font_size=14, color=ACCENT_2, bold=True)
add_multiline(s, Inches(7.15), col_y + Inches(0.7), col_w - Inches(0.4), col_h - Inches(1.0), [
    ("• Assistant-coach roles (shared rosters)", 13, TEXT_PRIMARY),
    ("• In-app messaging", 13, TEXT_PRIMARY),
    ("• Payments & subscriptions (Stripe)", 13, TEXT_PRIMARY),
    ("• Native mobile apps (iOS, Android —", 13, TEXT_PRIMARY),
    ("  built on the PWA)", 13, TEXT_PRIMARY),
    ("• White-label for gym chains", 13, TEXT_PRIMARY),
    ("• Video form analysis", 13, TEXT_PRIMARY),
    ("• Nutrition tracker integrations", 13, TEXT_PRIMARY),
])


# -------- Slide 19: Pricing --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)
add_slide_title(s, "Pricing & packaging", "Beta pricing — final GA pricing set after pilot.")
add_divider(s, Inches(1.6))

tiers = [
    ("Solo", "$39 / mo", "1 coach", "≤ 50 athletes", "Full feature set", ACCENT),
    ("Practice", "$89 / mo", "1 coach", "≤ 200 athletes", "Priority support, advanced analytics", ACCENT_2),
    ("Studio", "$249 / mo", "1–5 coaches", "≤ 1,000 athletes", "Multi-coach practices (post-MVP), SSO", ACCENT),
]

card_w = Inches(4.0)
card_h = Inches(4.0)
gap = Inches(0.2)
start_left = (SLIDE_W - (card_w * 3 + gap * 2)) / 2
top = Inches(2.0)

for i, (name, price, coaches, athletes, features, color) in enumerate(tiers):
    left = start_left + (card_w + gap) * i
    card = s.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, left, top, card_w, card_h)
    card.adjustments[0] = 0.05
    card.line.color.rgb = color
    card.line.width = Pt(1.5)
    card.fill.solid()
    card.fill.fore_color.rgb = RGBColor(0x14, 0x18, 0x22)
    card.shadow.inherit = False

    # Tier name
    add_textbox(s, left, top + Inches(0.3), card_w, Inches(0.5), name, font_size=22, color=color, bold=True, align=PP_ALIGN.CENTER)
    # Price
    add_textbox(s, left, top + Inches(0.9), card_w, Inches(0.7), price, font_size=32, color=TEXT_PRIMARY, bold=True, align=PP_ALIGN.CENTER)
    # Divider
    line = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, left + Inches(0.5), top + Inches(1.8), card_w - Inches(1.0), Inches(0.02))
    line.line.fill.background()
    line.fill.solid()
    line.fill.fore_color.rgb = color
    line.shadow.inherit = False
    # Details
    add_multiline(s, left + Inches(0.3), top + Inches(2.0), card_w - Inches(0.6), Inches(1.8), [
        (coaches, 13, TEXT_PRIMARY),
        (athletes, 13, TEXT_PRIMARY),
        (" ", 8, TEXT_SECONDARY),
        (features, 12, TEXT_SECONDARY),
    ])

# Note
add_textbox(s, Inches(0.6), Inches(6.2), Inches(12.1), Inches(0.4), "Beta program opens Q4 2026.", font_size=14, color=ACCENT, bold=True, align=PP_ALIGN.CENTER)
add_textbox(s, Inches(0.6), Inches(6.6), Inches(12.1), Inches(0.4), "Pilot cohort: 10 coaches, 30 days, weekly feedback.", font_size=12, color=TEXT_SECONDARY, align=PP_ALIGN.CENTER)


# -------- Slide 20: Next steps --------
s = prs.slides.add_slide(BLANK)
set_bg(s, BG)
add_accent_bar(s)

# Big title
add_textbox(s, Inches(0.6), Inches(1.5), Inches(12.1), Inches(1.0), "Thank you.", font_size=64, color=TEXT_PRIMARY, bold=True, align=PP_ALIGN.CENTER)
add_textbox(s, Inches(0.6), Inches(2.5), Inches(12.1), Inches(0.6), "Questions?", font_size=32, color=ACCENT, align=PP_ALIGN.CENTER)

# Action items
add_multiline(s, Inches(0.6), Inches(4.0), Inches(12.1), Inches(2.5), [
    ("", 8, TEXT_SECONDARY),
    ("Pilot program  ·  coachforge.example/pilot", 18, TEXT_PRIMARY, True),
    ("", 8, TEXT_SECONDARY),
    ("Office hours  ·  every Friday 12:00 PT", 18, TEXT_PRIMARY, True),
    ("", 8, TEXT_SECONDARY),
    ("hello@coachforge.example  ·  @CoachForgeApp", 18, TEXT_PRIMARY, True),
], default_size=18)

# Final accent bar at bottom
final_bar = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, SLIDE_H - Inches(0.3), SLIDE_W, Inches(0.3))
final_bar.line.fill.background()
final_bar.fill.solid()
final_bar.fill.fore_color.rgb = ACCENT
final_bar.shadow.inherit = False


prs.save(str(OUTPUT))
print(f"Saved: {OUTPUT}")
print(f"Slides: {len(prs.slides)}")
