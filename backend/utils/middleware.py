from fastapi.middleware.cors import CORSMiddleware

def setup_cors(app):
    app.add_middleware(
        CORSMiddleware,
        allow_origins=[
            "https://localhost:7229",
            "http://localhost:5064",
        ],
        allow_credentials=True,
        allow_methods=["*"],
        allow_headers=["*"],
    )
