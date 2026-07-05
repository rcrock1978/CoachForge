# CoachForge AI Services

Python services for AI-powered features:

- `program_generation` — LLM orchestration for periodized program design
- `checkin_summarization` — Grounded check-in summarization
- `wearable_ingestion` — Wearable provider data processing
- `exercises` — Exercise substitution retrieval
- `eval` — AI evaluation harness (gates merges per Constitution V)
- `_common` — Shared utilities (logging, telemetry, retriever, kernel)

Tests live in `tests/unit` and `tests/evals`. The evals suite is
mandatory in CI per Constitution Principle V.

## Local development

```bash
python -m venv .venv && source .venv/bin/activate
pip install -e ".[dev]"
pytest tests/unit
pytest tests/evals
```
