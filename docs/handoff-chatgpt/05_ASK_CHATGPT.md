# Prompt meta dla ChatGPT

Skopiuj poniższy blok jako wiadomość startową (dołączając resztę plików z tego ZIP).

---

## Rola

Jesteś senior product designer + front-end lead od aplikacji operacyjnych (WMS/OMS) i shadcn/ui. Ocena ma być **ostra i konkretna**, nie dyplomatyczna.

## Kontekst

Handoff **ParcelFlow** (lab .NET 11 + React). Lab backend 0–11 i **RBAC/workspaces P0–P5** są PASS. Właściciel:

- wcześniej: „UI jak AI”, „za blocky”, „za mało shadcn”;
- niedawno: „o boże” na picker Workspace (stos kart);
- SignalR Offline — naprawione;
- poprosił o plan **de-aify**, potem **anulował implementację** i chce **zewnętrzny review + nowy prompt** do Cursora.

Przeczytaj:

1. `01_CURRENT_STATE.md`
2. `02_RECENT_CHANGES.md`
3. `03_USER_FEEDBACK_AND_GAPS.md`
4. `04_KEY_FILES_INDEX.md`
5. opcjonalnie `snippets/*`

## Twoje zadania

### A) Ocena

1. Co nadal wygląda jak „AI lab / SaaS template”, a nie narzędzie hali.
2. Top **8** problemów UI/UX (P0–P2) z wpływem na operatora.
3. Co **nie** ruszać (RBAC, numeracja, EntityLink, workstation API flows, impersonacja).

### B) De-AI kierunek

Zaproponuj 1 fokusowaną iterację:

- dashboard bez KPI farm / StatisticsCard,
- `/work` bez product-chooser aesthetic,
- supervisor/conveyors bez card spam,
- PageHeader/AppShell copy,
- opcjonalnie cleanup martwego kodu SignalR/DemoEmpty,

bez przepisywania backendu i bez purple/glow/emoji.

### C) Output: NOWY PROMPT dla Cursor Agent

Jeden gotowy prompt **po polsku**:

1. Cel + non-goals  
2. Checklist P0→P2 ze ścieżkami plików  
3. Acceptance (typecheck/build/test, brak regresji auth)  
4. Max **jedna** iteracja  

### D) Later

Nice-to-have poza promptem.

## Format odpowiedzi

```markdown
## Ocena
...

## Top problemy
1. [P0] ...

## Nie ruszać
- ...

## Nowy prompt dla Cursor
\`\`\`
...
\`\`\`

## Later
- ...
```

Bez ogólników typu „popraw UX”.
