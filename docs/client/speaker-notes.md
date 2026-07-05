# CoachForge — Speaker Notes

**Use this alongside the slides (`presentation.md`).**
Each slide has a time budget and a one-sentence framing.

## Logistics

- **Format**: 16:9, dark theme
- **Total runtime**: 20 minutes (15 min slides + 5 min Q&A)
- **Audience**: 5–15 client stakeholders; assume mixed technical depth
- **Pre-flight**: open the architecture diagram; have the live demo URL ready in a tab

## The 20-slide flow

| # | Slide | Time | Cue |
|---|---|---|---|
| 1 | Cover | 0:30 | "Thanks for being here. I'm going to walk you through CoachForge in 15 minutes, then I'd love your questions." |
| 2 | The problem | 1:00 | Tell the spreadsheet-and-chat story. Pause on the three bullets. |
| 3 | Before / after | 1:00 | "This is the only slide where I use a table. Everything else is a story." |
| 4 | Who it's for | 1:00 | Name the persona — "if you coach online, this is for you." |
| 5 | The athlete has memory | 1:30 | The thesis slide. Slow down here. |
| 6 | Six features | 1:00 | Walk left to right, top to bottom. Don't read the slide. |
| 7 | Program lifecycle | 1:00 | Draw the diagram on a whiteboard if you have one. |
| 8 | Adjustment triggers | 1:00 | Emphasize "the system suggests, the coach decides" — the AI never acts unilaterally. |
| 9 | Degradation | 1:30 | This is the slide that wins technical buyers. Draw the second arrow on a whiteboard. |
| 10 | Coach's day | 1:30 | Tell the story, don't read the slide. |
| 11 | Architecture | 1:30 | "This is the only architecture slide. Three layers, one database, one message bus." |
| 12 | Tenant isolation | 1:00 | Emphasize "at the database, not just the application." |
| 13 | Audit + outbox | 1:00 | "Every state change leaves a paper trail. The database prevents that trail from being edited." |
| 14 | Tech stack | 1:00 | Skip if audience is non-technical. |
| 15 | Performance & scale | 0:45 | "50,000 athletes on a single primary. We can grow to a million without replatforming." |
| 16 | Security & privacy | 1:00 | Skip if audience is non-technical; otherwise read top-to-bottom. |
| 17 | Why different | 1:00 | "Three structural differences. Let me say them again." |
| 18 | Roadmap | 0:45 | Read what's in MVP first, then the post-MVP list. |
| 19 | Pricing | 1:00 | Acknowledge it's beta pricing. Be open to negotiation. |
| 20 | Next steps | 0:30 | Open the floor. |

## Objection handling

| Objection | Response |
|---|---|
| "We already use TrainerRoad / TrueCoach / etc." | "Those are great for workout delivery. CoachForge is for the parts of coaching that aren't workout delivery — the contextual decisions, the check-in summarization, the cross-cycle memory. They solve different problems." |
| "AI-generated programs are generic." | "The output isn't generic because the input isn't generic. The athlete's goals, equipment, injury history, and prior program performance all feed the prompt. The AI returns a 12-week plan that respects all of those constraints." |
| "What if the AI is wrong?" | "The coach approves. Always. The system never modifies an athlete's program without explicit coach action. Every suggestion is logged. The coach is the gatekeeper." |
| "What about data privacy?" | "Tenant isolation at the database level, not just the application. PII columns encrypted with a key that lives in Azure Key Vault. Audit log is append-only — physically cannot be edited. GDPR/CCPA export and deletion built in." |
| "What if the wearable provider is down?" | "We show a staleness indicator and keep working on last-known data. When the provider recovers, we replay queued syncs in the background. The coach doesn't have to do anything." |
| "How much does it cost?" | "Beta pricing is $39/month for solo coaches, $89 for practices up to 200 athletes, $249 for studios. We expect those to shift slightly at GA." |
| "What about [feature X]?" | "It's either in MVP (show the feature list) or on the post-MVP roadmap (show slide 18). If neither, ask me to add it to the backlog — we review weekly." |
| "Can I see it?" | "Yes — the pilot cohort opens Q4 2026. I can add you to the list today." |

## Demo (if time permits)

If the audience wants a demo, follow this script (5 min):

1. Open the coach dashboard. Show 4 athletes with check-in summaries ready.
2. Open one check-in summary. Highlight the trend ("3 weeks of declining energy, soreness up 2 points, adherence 60% — system recommends extending the current phase").
3. Open the program review page. Show a 12-week plan in InReview state.
4. Click "Approve". Show the state transition to Approved.
5. Click "Activate" (after fast-forwarding the first session). Show Active state.
6. Open the wearable metrics view. Show the staleness indicator (simulate by toggling the env var).

## Closing

- "The single most important thing I want you to take away is: **the athlete has memory**. That's the difference between a coach who scales and a coach who burns out."
- "We'd love 30 days with 10 pilot coaches. The application is on the screen."
- "What questions do you have?"

---

## Conversion paths

After the talk:

- **Email follow-up** within 24 hours: thank-you note, link to recording, link to the pilot application
- **Office hours invitation**: every Friday 12:00 PT, calendar link in the email
- **Pilot application**: open the form, follow up by phone within 48 hours
- **Pricing conversation**: book a 30-min follow-up with the sales lead

## Materials to bring

- Laptop with the slide deck loaded (offline copy in case wifi is bad)
- Printed one-pager summary for the back of the room
- Demo URL on a sticky note on the laptop
- Business cards
- Pilot application QR code on the closing slide
