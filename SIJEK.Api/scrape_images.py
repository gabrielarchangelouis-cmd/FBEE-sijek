import requests
from bs4 import BeautifulSoup
import json

base_url = 'https://mos-obl.org'
articles = []

# Get all pages
for page in range(1, 6):
    url = f'{base_url}/articles/page/{page}/'
    response = requests.get(url)
    soup = BeautifulSoup(response.content, 'html.parser')
    # Find all article links
    for a in soup.find_all('a', href=True):
        if '/articles/' in a['href'] and a['href'].count('/') == 3:  # like /articles/123/
            articles.append(base_url + a['href'])

# Remove duplicates
articles = list(set(articles))

images = []

for article_url in articles:
    try:
        response = requests.get(article_url)
        soup = BeautifulSoup(response.content, 'html.parser')
        # Find featured image
        img = soup.find('img', class_='featured_image_question')
        if img and 'src' in img.attrs:
            src = img['src']
            if not src.startswith('http'):
                src = base_url + src
            alt = img.get('alt', '')
            images.append({'src': src, 'alt': alt, 'url': article_url})
    except:
        pass

# Save to JSON
with open('images.json', 'w') as f:
    json.dump(images, f, indent=4)

print(f"Found {len(images)} images")
