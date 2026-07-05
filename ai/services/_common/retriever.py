"""LlamaIndex + pgvector retriever with tenant-scoped SQL filter pre-ANN (T022)."""
from __future__ import annotations

from typing import Any

from llama_index.core import VectorStoreIndex
from llama_index.vector_stores.postgres import PGVectorStore

from .logging import configure_logging

_LOG = configure_logging("retriever")


def build_retriever(
    *,
    tenant_id: str,
    embedding_dim: int = 1536,
    table_name: str = "athlete_memory_embeddings",
) -> Any:
    """Build a tenant-scoped LlamaIndex retriever.

    The SQL filter ``WHERE tenant_id = :tenant_id`` is applied **before**
    the ANN search so the index never sees cross-tenant data
    (research R-4, Principle IV).

    Args:
        tenant_id: The CoachAccount UUID; pinned into the filter.
        embedding_dim: Vector dimensionality (default 1536 for
            ``text-embedding-3-small``).
        table_name: pgvector table name.

    Returns:
        A LlamaIndex retriever bound to the tenant.
    """
    import os

    vector_store = PGVectorStore.from_params(
        host=os.environ.get("PG_HOST", "localhost"),
        port=int(os.environ.get("PG_PORT", "5432")),
        database=os.environ.get("PG_DB", "coachforge"),
        user=os.environ.get("PG_USER", "coachforge"),
        password=os.environ.get("PG_PASSWORD", ""),
        table_name=table_name,
        embed_dim=embedding_dim,
    )
    index = VectorStoreIndex.from_vector_store(vector_store=vector_store)
    _LOG.info(
        "retriever.built",
        extra={"tenant_id": tenant_id, "table": table_name},
    )
    return index.as_retriever(
        filters={"tenant_id": tenant_id},
    )


__all__ = ["build_retriever"]
