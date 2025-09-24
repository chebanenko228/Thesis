import requests
from typing import Optional, Dict, List


def analyze_sentiment_llama(text: str) -> Optional[float]:
    try:
        response = requests.post(
            "http://localhost:11434/api/generate",
            json={
                "model": "llama3",
                "prompt": f"Evaluate the sentiment of the message. Your answer should be just a number from -1 to 1, no text. Message \"{text}\"",
                "stream": False
            }
        )
        result = response.json()
        answer = result.get("response", "").strip()
        score = float(answer.replace(",", ".").split()[0])
        return max(min(score, 1.0), -1.0)
    except:
        return None


def classify_word_llama(word: str) -> Optional[str]:
    try:
        response = requests.post(
            "http://localhost:11434/api/generate",
            json={
                "model": "llama3",
                "prompt": (
                    f"Яке коротке значення або контекст цього слова у повідомлені: \"{word}\"?\n"
                    "Відповідай одним або максимум трьома словами українською. Без жодних пояснень, без розгорнутої відповіді.\n"
                    "Наприклад: 'привіт' → Привітання; 'кохання' → Почуття; 'робота' → Працевлаштування;'ок' → Згода;'смотри' → Концентрация уваги.\n"
                ),
                "stream": False
            }
        )
        result = response.json()
        answer = result.get("response", "").strip().split("\n")[0]
        return answer
    except Exception:
        return None


def generate_user_summary_llama(
    name: str,
    most_used_words: List[str],
    role: Optional[str],  # "найактивніший", "найпозитивніший", "найнегативніший" або None
    sentiment_distribution: Dict[str, int]
) -> Optional[str]:
    try:
        words_str = ", ".join(most_used_words[:5])
        role_str = f"Це {role} учасник чату." if role else ""
        sentiments_str = (
            f"У цього користувача {sentiment_distribution.get('positive', 0)} позитивних, "
            f"{sentiment_distribution.get('neutral', 0)} нейтральних і "
            f"{sentiment_distribution.get('negative', 0)} негативних повідомлень."
        )

        prompt = (
            f"Ім'я користувача: {name}.\n"
            f"{role_str} Найвживаніші слова: {words_str}.\n"
            f"{sentiments_str}\n"
            "На основі цієї інформації, коротко охарактеризуй користувача або дай йому дружню пораду. "
            "Не більше 5 речень, українською мовою."
        )

        response = requests.post(
            "http://localhost:11434/api/generate",
            json={
                "model": "llama3",
                "prompt": prompt,
                "stream": False
            }
        )
        result = response.json()
        return result.get("response", "").strip()
    except Exception:
        return None
