from sqlalchemy import create_engine, Column, Integer, String, Text, DateTime, Float, ForeignKey, Boolean
from sqlalchemy.orm import declarative_base, sessionmaker, relationship
from datetime import datetime

DATABASE_URL = "sqlite:///./chat.db"

engine = create_engine(DATABASE_URL, connect_args={"check_same_thread": False})
SessionLocal = sessionmaker(autocommit=False, autoflush=False, bind=engine)
Base = declarative_base()

# ----------- Моделі ----------- #
class User(Base):
    __tablename__ = "users"

    id = Column(Integer, primary_key=True, index=True)
    name = Column(String, nullable=False)

    messages = relationship("Message", back_populates="user", cascade="all, delete")


class SessionModel(Base):
    __tablename__ = "sessions"

    id = Column(Integer, primary_key=True, index=True)
    upload_time = Column(DateTime, default=datetime.utcnow)
    file_name = Column(String, nullable=False)
    is_processed = Column(Boolean, default=False)
    llama_duration = Column(Float, nullable=True)
    nlp_duration = Column(Float, nullable=True)
    total_duration = Column(Float, nullable=True)
    empty_messages = Column(Integer, default=0)
    password = Column(String, nullable=True)

    messages = relationship("Message", back_populates="session", cascade="all, delete")


class Message(Base):
    __tablename__ = "messages"

    id = Column(Integer, primary_key=True, index=True)
    user_id = Column(Integer, ForeignKey("users.id"))
    text = Column(Text)
    timestamp = Column(DateTime, nullable=False)
    nlp_sentiment = Column(Float)
    llama_sentiment = Column(Float, nullable=True)
    session_id = Column(Integer, ForeignKey("sessions.id"))
    user = relationship("User", back_populates="messages")
    session = relationship("SessionModel", back_populates="messages")

# ----------- Ініціалізація ----------- #
Base.metadata.create_all(bind=engine)

# ----------- Залежність ----------- #
def get_db():
    db = SessionLocal()
    try:
        yield db
    finally:
        db.close()