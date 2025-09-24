from transformers import AutoTokenizer, AutoModelForSequenceClassification
import torch
import torch.nn.functional as F
from typing import Optional

tokenizer = AutoTokenizer.from_pretrained("cardiffnlp/twitter-xlm-roberta-base-sentiment")
model = AutoModelForSequenceClassification.from_pretrained("cardiffnlp/twitter-xlm-roberta-base-sentiment")

def analyze_sentiment_nlp(text: str) -> Optional[float]:
    try:
        inputs = tokenizer(text, return_tensors="pt", truncation=True)
        with torch.no_grad():
            logits = model(**inputs).logits
            probabilities = F.softmax(logits, dim=1).squeeze()
        score = (
            -1 * probabilities[0].item() +
             0 * probabilities[1].item() +
             1 * probabilities[2].item()
        )
        return round(score, 2)
    except Exception:
        return None