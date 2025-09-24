import os
import time
import json
import hashlib
import bcrypt
import spacy
from typing import Callable, Any
from concurrent.futures import ThreadPoolExecutor
from sqlalchemy.orm import Session
from database import Message
from utils.cache import progress_cache, progress_lock

cpu_count = os.cpu_count()
max_threads = max(1, int(cpu_count * 0.70))  # Гарантуємо хоча б 1 потік

executor = ThreadPoolExecutor(max_workers=max_threads)

# Імпорт моделей spaCy
nlp_en = spacy.load("en_core_web_sm")
nlp_ru = spacy.load("ru_core_news_sm")
nlp_uk = spacy.load("uk_core_news_sm")


def extract_text(raw_text):
    if isinstance(raw_text, str):
        return raw_text
    elif isinstance(raw_text, list):
        return ''.join([part if isinstance(part, str) else part.get('text', '') for part in raw_text])
    return ''

def normalize_messages(messages_raw):
    normalized = []
    for m in messages_raw:
        if m.get("type") != "message":
            continue
        from_name = m.get("from")
        text = extract_text(m.get("text"))
        date = m.get("date")
        normalized.append({
            "from": from_name,
            "text": text,
            "date": date
        })
    normalized.sort(key=lambda x: x["date"])
    return normalized

def normalize_messages_from_db(db_messages):
    normalized = []
    for msg in db_messages:
        normalized.append({
            "from": msg.user.name if msg.user else "",
            "text": msg.text,
            "date": msg.timestamp.isoformat()
        })
    normalized.sort(key=lambda x: x["date"])
    return normalized

def hash_normalized(messages):
    as_str = json.dumps(messages, ensure_ascii=False, sort_keys=True)
    return hashlib.sha256(as_str.encode('utf-8')).hexdigest()


def hash_password(password: str) -> str:
    return bcrypt.hashpw(password.encode('utf-8'), bcrypt.gensalt()).decode('utf-8')

def verify_password(password: str, hashed: str) -> bool:
    return bcrypt.checkpw(password.encode('utf-8'), hashed.encode('utf-8'))


def run_analysis_component(
    db: Session,
    session_id: int,
    label: str,
    field_name: str,
    analyzer: Callable[[str], Any],
    cache: dict[str, Any]
) -> tuple[list[Message], float]:
    """Універсальна функція аналізу повідомлень (NLP, LLaMA тощо)"""
    messages = db.query(Message).filter(
        Message.session_id == session_id,
        Message.text != None,
        Message.text != "",
        getattr(Message, field_name) == None
    ).all()

    print(f"🚀 Запуск {label} аналізу... ({len(messages)} повідомлень)")
    start = time.time()
    updated_messages = []

    def process(m: Message):
        if m.text in cache:
            setattr(m, field_name, cache[m.text])
        else:
            setattr(m, field_name, analyzer(m.text))
        return m

    with ThreadPoolExecutor() as executor:
        for i, m in enumerate(executor.map(process, messages), start=1):
            updated_messages.append(m)

            with progress_lock:
                progress_cache[(session_id, label)] = i

            if i % 10 == 0 or i == len(messages):
                print(f"📦 {label} оброблено: {i} / {len(messages)}")

    db.bulk_save_objects(updated_messages)
    db.commit()

    duration = round(time.time() - start, 2)
    return updated_messages, duration


def get_spacy_model(lang: str):
    if lang == "uk" and nlp_uk:
        return nlp_uk
    elif lang == "ru":
        return nlp_ru
    elif lang == "en":
        return nlp_en
    else:
        return None  # або дефолт