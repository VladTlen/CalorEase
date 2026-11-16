from PIL import Image, ImageDraw, ImageFont
import textwrap
import os

W, H = 1900, 1380
BG = "#F6F8FB"
INK = "#152238"
MUTED = "#5B6B7F"
ACCENT = "#1F4E79"

GREEN = ("#E8F5E9", "#2E7D32", "#1B5E20")
AMBER = ("#FFF8E1", "#F9A825", "#6D4C00")
GRAY = ("#ECEFF1", "#78909C", "#37474F")
BLUE = ("#E3F2FD", "#1565C0", "#0D3C61")

img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)

font_dir = r"C:\Windows\Fonts"
def load(name, size):
    for f in [os.path.join(font_dir, name), os.path.join(font_dir, "arial.ttf")]:
        try:
            return ImageFont.truetype(f, size)
        except Exception:
            pass
    return ImageFont.load_default()

f_title = load("segoeuib.ttf", 46)
f_sub = load("segoeui.ttf", 22)
f_h = load("segoeuib.ttf", 24)
f_box_title = load("segoeuib.ttf", 21)
f_box = load("segoeui.ttf", 17)
f_small = load("segoeui.ttf", 16)
f_pipe = load("segoeuib.ttf", 17)
f_metric_num = load("segoeuib.ttf", 30)
f_metric_label = load("segoeui.ttf", 16)

def text_size(text, font):
    b = d.textbbox((0, 0), text, font=font)
    return b[2] - b[0], b[3] - b[1]

def wrap(text, font, width):
    words = text.split()
    lines = []
    cur = ""
    for w in words:
        t = (cur + " " + w).strip()
        if text_size(t, font)[0] <= width:
            cur = t
        else:
            if cur:
                lines.append(cur)
            cur = w
    if cur:
        lines.append(cur)
    return lines

def rounded_box(x, y, w, h, fill, outline, width=2, radius=16):
    d.rounded_rectangle([x, y, x + w, y + h], radius=radius, fill=fill, outline=outline, width=width)

def draw_pipeline_box(x, y, w, h, title, body, colors):
    fill, outline, text = colors
    rounded_box(x, y, w, h, fill, outline)
    lines = wrap(title, f_pipe, w - 24)
    yy = y + 12
    for line in lines[:2]:
        d.text((x + 12, yy), line, font=f_pipe, fill=text)
        yy += 22
    b_lines = wrap(body, f_small, w - 24)
    yy += 2
    for line in b_lines[:3]:
        d.text((x + 12, yy), line, font=f_small, fill=MUTED)
        yy += 20

def arrow(x1, y1, x2, y2, color="#607D8B"):
    d.line([(x1, y1), (x2, y2)], fill=color, width=3)
    # right-pointing arrowhead
    d.polygon([(x2, y2), (x2 - 10, y2 - 6), (x2 - 10, y2 + 6)], fill=color)

def draw_card(x, y, w, h, title, body, colors):
    fill, outline, text = colors
    rounded_box(x, y, w, h, fill, outline)
    # left accent
    d.rounded_rectangle([x, y, x + 7, y + h], radius=4, fill=outline)
    d.text((x + 18, y + 12), title, font=f_box_title, fill=text)
    lines = wrap(body, f_box, w - 36)
    yy = y + 44
    for line in lines:
        if yy > y + h - 22:
            break
        d.text((x + 18, yy), line, font=f_box, fill=MUTED)
        yy += 23

# Title
d.text((54, 32), "CalorEase — что уже работает и что осталось", font=f_title, fill=INK)
d.text((56, 92), "Telegram-first учет покупок и КБЖУ · состояние на 16 ноября 2026", font=f_sub, fill=MUTED)

# Legend
lx = 1260
for label, colors in [("работает", GREEN), ("частично", AMBER), ("не сделано", GRAY)]:
    fill, outline, _ = colors
    d.rounded_rectangle([lx, 100, lx + 22, 122], radius=6, fill=fill, outline=outline, width=2)
    d.text((lx + 30, 101), label, font=f_small, fill=MUTED)
    lx += 150

# Pipeline
d.text((56, 142), "ТЕКУЩИЙ ПАЙПЛАЙН", font=f_h, fill=ACCENT)
py = 178
ph = 86
pw = 218
gap = 22
px = 56
boxes = [
    ("Gmail", "входящие письма", GREEN),
    ("EmailFetchWorker", "IMAP → письма", GREEN),
    ("Парсер + матчер", "чеки → ReceiptItems", GREEN),
    ("PostgreSQL", "EF Core, миграции", GREEN),
    ("Кандидаты", "сбор + non-food фильтр", GREEN),
    ("Filler", "Tavily → free OpenRouter", AMBER),
    ("Products", "KBJU + привязка позиций", GREEN),
]
for i, (t, b, c) in enumerate(boxes):
    draw_pipeline_box(px, py, pw, ph, t, b, c)
    if i < len(boxes) - 1:
        arrow(px + pw + 2, py + ph // 2, px + pw + gap - 2, py + ph // 2)
    px += pw + gap

# Columns
col_y = 310
col_h_header = 54
card_x = 56
card_w = 560
second_x = 660
second_w = 500
third_x = 1200
third_w = 640

def column_header(x, w, title, colors):
    fill, outline, text = colors
    d.rounded_rectangle([x, col_y, x + w, col_y + col_h_header], radius=12, fill=outline)
    d.text((x + 18, col_y + 13), title, font=f_h, fill="white")

column_header(card_x, card_w, "РЕАЛИЗОВАНО И РАБОТАЕТ", GREEN)
column_header(second_x, second_w, "ЧАСТИЧНО / ОГРАНИЧЕНО", AMBER)
column_header(third_x, third_w, "ЕЩЁ ПРЕДСТОИТ", GRAY)

y = col_y + col_h_header + 18
card_h = 98
green_cards = [
    ("Telegram-бот", "/start, /help, /date, /receipts, /receipts_calendar, /month, /unmatched. Читает PostgreSQL напрямую."),
    ("Почтовый конвейер", "EmailFetchWorker → IMAP → письма → парсинг чеков → ReceiptItems."),
    ("База и миграции", "PostgreSQL, EF Core, EmailAccounts, Users, Receipts, Products. Миграции применяются при старте API."),
    ("Каталог и матчер", "199 продуктов, ProductMatcher и ProductNameNormalizer, привязка позиций к продуктам."),
    ("Очередь кандидатов", "ProductCandidates, нормализация, non-food фильтр: 15 непищевых в Ignored, /unmatched работает."),
    ("Filler", "Tavily + бесплатный openrouter/free. Уже создано 9 продуктов, 1 NeedsReview, 68 Pending."),
    ("Счётчики API", "Tavily: 24/1000. OpenRouter: 21/50 за UTC-сутки, осталось 29."),
]
for title, body in green_cards:
    draw_card(card_x, y, card_w, card_h, title, body, GREEN)
    y += card_h + 12

y = col_y + col_h_header + 18
amber_cards = [
    ("Filler-очередь", "68 кандидатов Pending. Free-модели медленные, бывают 429; кандидат откладывается и повторяется позже."),
    ("NeedsReview", "Продукт виден в /unmatched, но нет ручного подтверждения/редактирования. Сейчас 1 позиция."),
    ("Статистика /month", "Считает покупки, а не съеденное. /day и /week пока отсутствуют."),
]
for title, body in amber_cards:
    draw_card(second_x, y, second_w, 155, title, body, AMBER)
    y += 155 + 14

y = col_y + col_h_header + 18
gray_cards = [
    ("/day и /week", "Отдельные команды статистики КБЖУ за день и неделю."),
    ("Съеденное, не купленное", "Модель Consumption / оценки потребления. Сейчас аналитика только по покупкам."),
    ("Анализ паттернов", "Фоновый анализ покупательских привычек и регулярности."),
    ("Онбординг почты", "Подключение ящика через бота по app password. Сейчас только env/launchSettings."),
    ("Повтор Failed-чеков", "Нет статуса письма и ретрая для чеков, которые не распарсились."),
    ("Ручное подтверждение", "Команда/UI для NeedsReview и правки продуктов пользователем."),
]
for title, body in gray_cards:
    draw_card(third_x, y, third_w, 92, title, body, GRAY)
    y += 92 + 14

# Bottom metrics strip
strip_y = 1190
d.rounded_rectangle([56, strip_y, 1844, strip_y + 130], radius=16, fill="#FFFFFF", outline="#D7E1EC", width=2)
d.text((80, strip_y + 18), "СЕЙЧАС В БД", font=f_h, fill=ACCENT)

metrics = [
    ("199", "Products"),
    ("9", "Filled"),
    ("1", "NeedsReview"),
    ("68", "Pending"),
    ("15", "Ignored"),
    ("112", "позиций без продукта"),
]
mx = 80
for num, label in metrics:
    d.text((mx, strip_y + 55), num, font=f_metric_num, fill=INK)
    d.text((mx, strip_y + 92), label, font=f_metric_label, fill=MUTED)
    mx += 270

d.text((1640, strip_y + 55), "free API", font=f_small, fill=MUTED)
d.text((1640, strip_y + 78), "Tavily 24/1000", font=f_small, fill=MUTED)
d.text((1640, strip_y + 100), "OpenRouter 21/50", font=f_small, fill=MUTED)

img.save(r"docs\calorease-status.png")
print("saved docs/calorease-status.png")
