# ParcelFlow → ChatGPT handoff (UI / RBAC review)

**Cel:** przekazać ChatGPT kontekst, żeby ocenił stan UI/UX + workspace’ów i **napisał nowy prompt poprawek** (np. de-AI polish) do wykonania w Cursorze.

## Co jest w paczce

| Plik | Zawartość |
|------|-----------|
| `01_CURRENT_STATE.md` | Stack, trasy (office + `/work/*`), auth demo, konwencje |
| `02_RECENT_CHANGES.md` | RBAC P0–P5, impersonacja, SignalR fix, workspace picker |
| `03_USER_FEEDBACK_AND_GAPS.md` | Feedback („o boże” na karty, SignalR offline, AI look) + luki |
| `04_KEY_FILES_INDEX.md` | Mapa ważnych plików |
| `05_ASK_CHATGPT.md` | **Instrukcja dla ChatGPT** + format wyjścia |
| `snippets/` | Wybrane pliki źródłowe (nie cały repo) |

## Jak użyć w ChatGPT

1. Wgraj cały ZIP **albo** wklej kolejno `01`→`05`, potem `snippets/` jeśli potrzeba.
2. Zacznij od **`05_ASK_CHATGPT.md`**.
3. Poproś o: ostrą ocenę + **gotowy prompt** pod Cursor Agent (de-AI / ops polish).

## Ograniczenia

- To **nie jest** pełny dump repozytorium.
- Backend opisany skrótowo — fokus: **Web UI + role-based workspaces**.
- Daty: stan na **2026-11-21**.
