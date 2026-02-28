from PIL import Image, ImageDraw, ImageFont
import os

# Create images directory if not exists
if not os.path.exists('images'):
    os.makedirs('images')

# List of labels
labels = [
    "Agent de Crédit 1",
    "Agent de Crédit 2",
    "Officier de Crédit 1",
    "Officier de Crédit 2",
    "Agent de Crédit 3"
]

# Colors for backgrounds
colors = [(255, 100, 100), (100, 255, 100), (100, 100, 255), (255, 255, 100), (255, 100, 255)]

for i, label in enumerate(labels):
    # Create image
    img = Image.new('RGB', (300, 200), color=colors[i % len(colors)])
    draw = ImageDraw.Draw(img)
    # Try to use a font, if not, default
    try:
        font = ImageFont.truetype("arial.ttf", 20)
    except:
        font = ImageFont.load_default()
    # Get text size
    bbox = draw.textbbox((0, 0), label, font=font)
    text_width = bbox[2] - bbox[0]
    text_height = bbox[3] - bbox[1]
    # Center text
    x = (300 - text_width) / 2
    y = (200 - text_height) / 2
    draw.text((x, y), label, fill="black", font=font)
    # Save
    img.save(f'images/{label.replace(" ", "_").lower()}.png')

print("Images generated successfully.")
