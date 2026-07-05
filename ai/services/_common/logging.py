"""Day-rotated JSON file logger per Constitution Principle V.

Writes structured JSON to ``logs/ai/{yyyy-MM-dd}.json`` as a durable
archive independent of the observability backend.
"""
from __future__ import annotations

import logging
import os
from datetime import date
from pathlib import Path

from pythonjsonlogger import jsonlogger


def configure_logging(service_name: str, level: str = "INFO") -> logging.Logger:
    """Configure a service-specific logger that writes to the daily JSON archive.

    Args:
        service_name: Name of the calling service (e.g. ``program_generation``).
        level: Log level name (default ``INFO``).

    Returns:
        A configured logger.
    """
    log_root = Path(os.environ.get("COACHFORGE_LOG_ROOT", "logs")) / "ai"
    log_root.mkdir(parents=True, exist_ok=True)

    log_file = log_root / f"{date.today().isoformat()}.json"

    handler = logging.FileHandler(log_file, encoding="utf-8")
    formatter = jsonlogger.JsonFormatter(
        "%(asctime)s %(name)s %(levelname)s %(message)s",
        rename_fields={"asctime": "timestamp", "levelname": "level"},
    )
    handler.setFormatter(formatter)

    logger = logging.getLogger(service_name)
    logger.setLevel(level)
    logger.addHandler(handler)

    if not logger.handlers or not any(
        isinstance(h, logging.StreamHandler) for h in logger.handlers
    ):
        stream = logging.StreamHandler()
        stream.setFormatter(formatter)
        logger.addHandler(stream)

    return logger
