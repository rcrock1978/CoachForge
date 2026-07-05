"""Semantic Kernel kernel builder with OpenTelemetry hooks (T021)."""
from __future__ import annotations

import os
from typing import Any

from semantic_kernel import Kernel
from semantic_kernel.connectors.ai.open_ai import OpenAIChatCompletion
from semantic_kernel.connectors.telemetry import (
    AzureAIAgentsInstrumentor,
    OpenAIPromptExecutionSettings,
)

from .logging import configure_logging

_LOG = configure_logging("sk_kernel")


def build_kernel(service_name: str) -> Kernel:
    """Build a Semantic Kernel wired to Azure OpenAI with OTel hooks.

    Args:
        service_name: Identifies the calling service in telemetry traces.

    Returns:
        A configured ``Kernel`` instance.
    """
    AzureAIAgentsInstrumentor().enable()

    kernel = Kernel()
    kernel.add_service(
        OpenAIChatCompletion(
            service_id="chat",
            deployment_name=os.environ.get("AZURE_OPENAI_DEPLOYMENT", "gpt-4o"),
            endpoint=os.environ.get("AZURE_OPENAI_ENDPOINT", ""),
            api_key=os.environ.get("AZURE_OPENAI_API_KEY", ""),
        )
    )
    _LOG.info("kernel.built", extra={"service": service_name})
    return kernel


__all__ = ["build_kernel", "OpenAIPromptExecutionSettings", "Any"]
