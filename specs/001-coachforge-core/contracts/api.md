# API Contracts: CoachForge Core Platform

> Phase 1 output. REST API surface for the CoachForge backend. All endpoints
> are versioned under `/api/v1/`. JSON request/response bodies. Auth via
> OIDC/OAuth2 bearer token.

## Common

### Headers

| Header | Required | Description |
|--------|----------|-------------|
| Authorization | Yes | Bearer {token}. The `CoachAccount` (tenant) is derived from token claims by middleware; clients MUST NOT send a tenant header. |
| X-Idempotency-Key | For commands | Prevents duplicate processing. The key is scoped to the tenant. |
| Accept-Language | No | Drives localized messages; defaults to `en-US`. |

### Tenant scoping

The ASP.NET Core middleware reads the validated token, sets
`HttpContext.Items["TenantId"]` to the coach's `CoachAccount.Id`, and
opens a database connection with the `app.tenant_id` session variable
set. PostgreSQL RLS policies then enforce isolation at the storage
layer (see `data-model.md` and `research.md` R-1). Every endpoint
inherits this scoping implicitly.

### Responses

| Status | Description |
|--------|-------------|
| 200 | Success (query) |
| 201 | Created (command) |
| 202 | Accepted (async work in flight; the response carries a polling handle) |
| 400 | Validation error |
| 401 | Unauthenticated |
| 403 | Forbidden (wrong tenant, or athlete trying to reach another athlete's resource) |
| 404 | Not found |
| 409 | Conflict (idempotency key reuse with different payload, or state transition not allowed) |
| 422 | Unprocessable (semantic violation, e.g. illegal Program state transition) |
| 429 | Rate limited |
| 502 / 503 | Upstream provider (wearable, AI) unhealthy — see "Degraded responses" below |
| 504 | Upstream provider timeout |

Error bodies follow RFC 7807 Problem Details.

### Degraded responses (FR-015)

When a wearable provider or AI service is behind an open circuit
breaker, affected endpoints return:

- `200` (or `201`) with a `degradation` block in the body, **or**
- `503` with a `Retry-After` header if the data cannot be served at all.

```json
{
  "degradation": {
    "source": "wearable.apple_health",
    "circuitState": "open",
    "lastSuccessAt": "2026-07-02T10:14:00Z",
    "stalenessSeconds": 1830,
    "message": "Using last-known data; provider is being retried in the background."
  }
}
```

### Idempotency

POST / PUT endpoints that mutate state accept `X-Idempotency-Key`. A
replay of the same key within 24 hours returns the original response.
A reuse with a different payload returns `409 Conflict`.

### Versioning

The `/api/v1/` prefix is required. Breaking changes ship under
`/api/v2/` and run in parallel for at least one minor release.

---

## Athlete Profile Context

### POST /api/v1/athletes

Create a new athlete profile. The server assigns a UUIDv7 `id`
(unique within the tenant per FR-013). The `email` field, if
provided, MUST be unique within the coach's CoachAccount;
duplicates return `409`.

**Request**:
```json
{
  "firstName": "string",
  "lastName": "string",
  "email": "string?",
  "dateOfBirth": "date?",
  "goals": [
    {
      "type": "string",
      "target": "string",
      "priority": "low|medium|high"
    }
  ],
  "healthContext": {
    "injuries": ["string"]?,
    "conditions": ["string"]?,
    "notes": "string?"
  }?,
  "experienceLevel": "beginner|intermediate|advanced",
  "availableEquipment": ["string"]?,
  "timezone": "string (IANA)"
}
```

**Response** 201:
```json
{
  "id": "uuid",
  "firstName": "string",
  "lastName": "string",
  "email": "string?",
  "goals": [...],
  "experienceLevel": "string",
  "createdAt": "datetime"
}
```

### GET /api/v1/athletes/{id}

Get athlete profile and summary.

**Response** 200:
```json
{
  "id": "uuid",
  "firstName": "string",
  "lastName": "string",
  "email": "string?",
  "goals": [...],
  "healthContext": {...}?,
  "experienceLevel": "string",
  "availableEquipment": ["string"],
  "activeProgram": { "id": "uuid", "name": "string", "state": "Draft|InReview|Approved|Active|Completed|Archived" }?,
  "adherence": { "last30Days": 0.85, "trend": "improving|stable|declining" },
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### PUT /api/v1/athletes/{id}

Update athlete profile.

**Request**: Same shape as POST.

**Response** 200: Updated athlete object.

### GET /api/v1/coaches/{coachId}/athletes

List athletes for the calling coach with pagination and filtering.
`coachId` MUST equal the calling coach's id; mismatch returns `403`.

**Query params**: `?page=1&pageSize=20&status=active&search=name`

**Response** 200:
```json
{
  "items": [{ "id": "uuid", "firstName": "string", "lastName": "string",
              "adherence": 0.85, "lastCheckIn": "date?" }],
  "totalCount": 42,
  "page": 1,
  "pageSize": 20
}
```

---

## Program Design Context

### POST /api/v1/athletes/{athleteId}/programs/generate

Request AI-powered program generation. The endpoint is synchronous
up to the 30-second budget in SC-002; if generation exceeds the
budget it falls back to a `202 Accepted` shape with a polling
handle.

**Request**:
```json
{
  "goalType": "hypertrophy|strength|endurance|general",
  "durationWeeks": 12,
  "preferences": {
    "daysPerWeek": 4,
    "sessionDurationMin": 45,
    "focusAreas": ["string"]?
  }
}
```

**Response** 201 (synchronous, ≤ 30s):
```json
{
  "programId": "uuid",
  "state": "InReview",
  "phases": [...]
}
```

**Response** 202 (async, generation exceeds 30s):
```json
{
  "programId": "uuid",
  "state": "Draft",
  "statusUrl": "/api/v1/programs/{id}"
}
```

### GET /api/v1/programs/{id}

Get program details with phases and workouts.

**Response** 200:
```json
{
  "id": "uuid",
  "athleteId": "uuid",
  "name": "string",
  "goalType": "string",
  "durationWeeks": 12,
  "state": "Draft|InReview|Approved|Active|Completed|Archived",
  "phases": [{
    "id": "uuid",
    "name": "string",
    "weekStart": 1,
    "weekEnd": 4,
    "focus": "string",
    "deload": false,
    "workouts": [{
      "id": "uuid",
      "scheduledDate": "date",
      "status": "scheduled|completed|partial|missed",
      "exercises": [{
        "exerciseId": "uuid",
        "name": "string",
        "sets": 3,
        "reps": [10],
        "weight": [50.0]?
      }]
    }]
  }],
  "lifecycle": {
    "createdAt": "datetime",
    "approvedAt": "datetime?",
    "completedAt": "datetime?",
    "archivedAt": "datetime?"
  }
}
```

### POST /api/v1/programs/{id}/transitions

Apply a Program state transition per FR-014. The `targetState` and
optional `reason` are the only inputs; the server validates the
transition against the current state.

Allowed transitions (the server rejects anything else with `422`):

| From | To | Triggered by |
|---|---|---|
| Draft | InReview | system, on first presentation to coach |
| InReview | Approved | coach |
| InReview | Draft | coach (rejection with revisions) |
| Approved | Active | system, on first scheduled session |
| Active | Completed | system or coach |
| Completed | Archived | coach, or system after 90d inactivity |

**Request**:
```json
{
  "targetState": "Approved|Archived|...",
  "reason": "string?"
}
```

**Response** 200: Updated program object with new `state` and
updated `lifecycle` timestamps.
**Response** 422: Illegal transition (current state does not permit
`targetState`).

### PUT /api/v1/programs/{id}/adjust

Coach or system requests program adjustment. The system MAY auto-
approve the adjustment if the change is below a configured
threshold; otherwise the adjusted program moves to `InReview`.

**Request**:
```json
{
  "reason": "performance|injury|schedule|coach_request",
  "adjustments": { "phaseId": "uuid", "changes": "string" }?
}
```

**Response** 202: Adjustment queued; client polls `GET /api/v1/programs/{id}`.

---

## Progress Tracking Context

### POST /api/v1/workouts

Log a completed workout.

**Request**:
```json
{
  "athleteId": "guid",
  "programId": "guid",
  "phaseId": "guid?",
  "scheduledDate": "date",
  "completedDate": "date?",
  "status": "completed|missed|modified",
  "exercises": [{
    "exerciseId": "guid",
    "sets": 3,
    "reps": [10, 10, 8],
    "weight": [50.0, 50.0, 55.0]?,
    "rpe": [7.5, 8.0, 9.0]?
  }],
  "notes": "string?"
}
```

**Response** 201:
```json
{
  "id": "guid",
  "status": "string",
  "adherenceImpact": "positive|neutral|negative"
}
```

### GET /api/v1/athletes/{athleteId}/progress

Get progress trends and adherence metrics.

**Query params**: `?period=30d|90d|all`

**Response** 200:
```json
{
  "athleteId": "guid",
  "period": "30d",
  "adherenceRate": 0.85,
  "trend": "improving|stable|declining",
  "volumeTrend": { "direction": "up", "percentChange": 12.5 },
  "suggestedAdjustments": ["string"]?
}
```

---

## Check-In Context

### POST /api/v1/athletes/{athleteId}/checkins

Submit a check-in. The (athlete, period_start) pair is unique; a
re-submission for the same period replaces the prior check-in
per the spec's edge-case rule.

**Request**:
```json
{
  "periodStart": "date",
  "periodEnd": "date",
  "moodScore": 4,
  "sorenessScore": 3,
  "energyScore": 4,
  "selfReportedAdherence": 0.85,
  "freeText": "string?"
}
```

**Response** 201:
```json
{
  "id": "uuid",
  "summary": "string?",
  "summaryStatus": "pending|ready|failed",
  "submittedAt": "datetime"
}
```

`summary` and `summaryStatus` are populated asynchronously by the AI
service and become available within the SC-003 budget (30s). Use
`GET /api/v1/athletes/{athleteId}/checkins/{id}` to poll.

### GET /api/v1/athletes/{athleteId}/checkins

Get check-in history.

**Query params**: `?period=90d&page=1&pageSize=10`

**Response** 200: Paginated list of check-in summaries.

---

## Exercise Library Context

### GET /api/v1/exercises

List exercises with filtering.

**Query params**: `?category=strength&equipment=dumbbell&difficulty=beginner`

**Response** 200:
```json
{
  "items": [{
    "id": "guid",
    "name": "string",
    "category": "string",
    "equipment": ["string"],
    "difficulty": "string"
  }],
  "totalCount": 150
}
```

### POST /api/v1/exercises

Add exercise to library.

**Request**:
```json
{
  "name": "string",
  "category": "strength|cardio|mobility|sport",
  "equipment": ["string"],
  "difficulty": "beginner|intermediate|advanced",
  "description": "string",
  "videoUrl": "string?"
}
```

**Response** 201: Created exercise object.

### POST /api/v1/athletes/{athleteId}/substitutions

Suggest exercise substitutions for an athlete.

**Request**:
```json
{
  "exerciseId": "guid",
  "reason": "injury|equipment|preference",
  "context": "string?"
}
```

**Response** 200:
```json
{
  "substitutions": [{
    "exerciseId": "guid",
    "name": "string",
    "relevanceScore": 0.92,
    "reason": "string"
  }]
}
```

---

## Wearable Data Context

### POST /api/v1/athletes/{athleteId}/wearable/connect

Initiate wearable device connection.

**Request**:
```json
{
  "provider": "apple_health|garmin|fitbit"
}
```

**Response** 200:
```json
{
  "authUrl": "string",
  "status": "pending"
}
```

### GET /api/v1/athletes/{athleteId}/wearable/metrics

Get latest wearable metrics. When a provider circuit breaker is
open, the response includes the `degradation` block (see Common
section) and the `metrics` reflect the last-known-good data.

**Response** 200:
```json
{
  "connected": true,
  "lastSync": "datetime",
  "metrics": {
    "avgHeartRate": 72,
    "sleepHours": 7.5,
    "dailyActivityCalories": 450,
    "readinessScore": 82
  },
  "degradation": {
    "source": "wearable.apple_health",
    "circuitState": "closed",
    "lastSuccessAt": "datetime",
    "stalenessSeconds": 12
  }?
}
```
