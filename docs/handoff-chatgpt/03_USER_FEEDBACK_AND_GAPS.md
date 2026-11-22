# Feedback użytkownika + znane luki

## Cytaty / intencje (skrót chronologiczny)

1. UI „jak z AI” → polish WMS / shadcn.
2. ID-ki AI-owe → numeracja serwerowa.
3. Settings puste, lab footer, złe tłumaczenia, brak linków, „za blocky / za mało shadcn”.
4. Role-based workspaces (tablet packing first) → zrobione P0–P5.
5. Impersonacja dla admina → zrobione.
6. **„o boże”** przy screenie `/work` — stos kart Workspace (Biuro/Pakowanie/…). Częściowo złagodzone listą; nadal kandydat do de-AI.
7. **„czm signalr offline”** → zdiagnozowane i naprawione (restart API wymagany).
8. Prosba o plan de-AI → plan gotowy → **anulowane**; zamiast tego handoff do zewnętrznego review.

## Co jest OK (nie cofać bez powodu)

- Numery dokumentów serwerowe
- Naming Incydenty / Sortownia
- EntityLink + hash focus
- API-enforced permissions (nie tylko ukrywanie linków)
- Workstation flows oparte o istniejące endpointy (bez udawanych PLC/carrierów)
- Impersonacja tylko Users.Manage

## Luki / „AI smell” do oceny reviewera

### UI (P0 kandydaci)

- [ ] Dashboard: `StatisticsCard` + `pf-enter` + hero „Dziś na hali”
- [ ] `/work` nadal „product chooser” (ikony sky/amber, headline)
- [ ] Supervisor: wiele Card paneli mimo copy „bez KPI”
- [ ] Conveyors: 3 mini KPI Card
- [ ] PageHeader descriptions często marketingowe (em-dash listy)
- [ ] Settings: długie eseje o demo auth w CardDescription
- [ ] AppShell: tagline „Magazyn · sort · wysyłka”, glass header

### Code smells

- [ ] Orphan `features/realtime/useOperationsHub.ts`
- [ ] Deprecated stub w `operations-hub.tsx`
- [ ] `DemoEmpty` re-export shim
- [ ] Powtórzone „wykłady” o WebSocket/demo auth w komentarzach
- [ ] shadcn-studio registry + `statistics-card-01.tsx`

### Product (poza de-AI)

- [ ] Brak prawdziwego Identity (świadomie — lab demo)
- [ ] Reports: część EN
- [ ] Density prefs nie wszędzie egzekwowane
- [ ] Related documents nie zawsze z API — złożone z list/lookups

## Plan de-AI (niezaimplementowany) — skrót

1. Dashboard bez StatisticsCard  
2. Work picker / conveyors / supervisor chrome  
3. PageHeader + AppShell + usuń pf-enter  
4. Dead code + trim komentarzy  
5. Gates + wpis BUILD_STATUS  

Reviewer może ten plan zatwierdzić, zawęzić lub napisać lepszy prompt.
