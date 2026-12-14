# ParcelFlow Native (MAUI + XAML)

Gałąź feature/native-xaml-labs zawiera natywnego klienta .NET MAUI dla aplikacji ParcelFlow. Interfejs React pozostaje na master i nie jest usuwany ani modyfikowany.

## Architektura

- UI: natywne .NET MAUI, XAML, Shell, ContentPage i CollectionView.
- Motyw: ciemny panel operacyjny, wspólne style, karty, badge statusów, ikony systemowe Segoe MDL2 Assets.
- Dane biznesowe: HTTP do ParcelFlow API przez ParcelFlowApiClient.
- Kontrakt API: wersjonowane endpointy /api/v1/...; klient mapuje ścieżki /api/... na /api/v1/... tak samo jak aplikacja React.
- Baza danych, EF Core, migracje i seedery pozostają po stronie API. Projekt MAUI nie otwiera połączenia SQL.
- Persony developerskie są przekazywane w nagłówkach X-ParcelFlow-Demo-Persona oraz X-ParcelFlow-Impersonate. Uprawnienia są egzekwowane po stronie API i wykorzystywane do filtrowania nawigacji oraz akcji.
- Adres API, motyw, gęstość, ustawienia błędów i persona są przechowywane lokalnie przez MAUI Preferences.

## Struktura projektu MAUI

Kod klienta natywnego jest podzielony według odpowiedzialności:

- `Pages/Dashboard`: ekran pulpitu i jego XAML.
- `Pages/Resources`: osobne strony Klienci, Produkty, Zamówienia, Paczki, Wysyłki, Incydenty i Sortownia. Wspólna implementacja rejestru jest rozbita na layout, pobieranie danych, akcje i formularze tworzenia.
- `Pages/Tools`: osobne strony Obszaru pracy, Pakowania, Sortowania, Wysyłek, Nadzoru, Symulatora, Raportów, Systemu i Ustawień. `NativeToolsPage` udostępnia wspólną bazę, obsługę ładowania i komponenty pomocnicze.
- `Components`: współdzielone ikony, nagłówek strony, nagłówki sekcji, karty KPI i badge statusów.
- `Models`: modele sesji, person, wierszy list i obszarów roboczych.
- `Services`: klient HTTP do ParcelFlow API, obsługa sesji, mapowanie JSON i definicje obszarów roboczych.

Nawigacja Shell tworzy konkretne klasy stron. Dzięki temu przepływy stanowisk i narzędzi mają własne pliki, a wspólne elementy wyglądu są utrzymywane w jednym miejscu.

## Widoki

Nawigacja Shell odzwierciedla główne trasy aplikacji React. Każdy ekran ma oddzielną pozycję w menu i ikonę:

- Pulpit: KPI i ostatnie zamówienia/klienci z /api/dashboard/summary.
- Klienci, produkty, zamówienia, paczki, wysyłki, incydenty i sortownia: natywne listy, wyszukiwanie, szczegóły rekordów i dostępne operacje API.
- Pakowanie: kolejka zamówień, pobieranie pozycji zamówienia i utworzenie paczki.
- Stanowisko sortowania: status linii oraz przypisywanie paczek do stref.
- Stanowisko wysyłek: kolejka paczek bez aktywnej wysyłki i utworzenie przesyłki.
- Nadzór: kolejki pakowania, paczki oczekujące na wysyłkę, otwarte incydenty i ostatnie wysyłki.
- Symulator: status, start trybu Live/Historyczny, pauza, wznowienie, pojedynczy krok i zatrzymanie.
- Raporty: realizacja, dzienny wykres przepływu, stanowiska pakowania, sortownia i SLA incydentów, z eksportem CSV realizacji.
- System: health check, sesja, persona i adres API.
- Ustawienia: lokalny adres API, motyw, gęstość list, widoczność kodów błędów oraz przełączanie person demo/impersonacji.

Karty reagują na najechanie kursorem, a akcje i statusy są oznaczone ikonami oraz badge'ami. Ikony pochodzą z systemowej rodziny Segoe MDL2 Assets, dzięki czemu nie wymagają zewnętrznego webview ani dodatkowego pakietu ikon.

## Uruchomienie

1. Uruchom backend ParcelFlow API w środowisku Development, np. przez Aspire AppHost.
2. Sprawdź adres HTTPS API w Aspire. Domyślna konfiguracja klienta to https://localhost:7183.
3. Otwórz src/ParcelFlow.Maui/ParcelFlow.Maui.csproj w Visual Studio/Rider z workloadem .NET MAUI i SDK .NET 11.
4. Uruchom target net11.0-windows10.0.19041.0.
5. W aplikacji otwórz Ustawienia, aby zmienić adres API lub personę demo. Adres jest zapisywany lokalnie i działa bez restartu.

Adres początkowy można też ustawić zmienną środowiskową PARCELFLOW_API_BASE_URL. W systemie Windows lokalny certyfikat developerski HTTPS musi być zaufany.

## Zakres i znane ograniczenia

- To natywny klient API. Nie uruchamia migracji ani seederów i nie wymaga connection stringa SQL na urządzeniu.
- Formularze tworzenia są prostsze niż formularze React. Obecny natywny formularz zamówienia tworzy jedną pozycję, a formularz paczki wybiera jedną pozycję zamówienia na operację.
- Raporty mają natywny wykres przepływu i zestawienia tabelaryczne; wykresy interaktywne i interakcje brush z wersji React nie zostały jeszcze odtworzone.
- Automatyczne odświeżanie w czasie rzeczywistym przez SignalR nie zostało jeszcze przeniesione. Widoki odświeżają się przy wejściu i ręcznie.
- Edycja/usuwanie rekordów nie są dostępne, ponieważ obecny zestaw endpointów API dla tych rejestrów koncentruje się na odczycie, tworzeniu i wybranych komendach operacyjnych.
- Kompilacji Windows MAUI nie da się potwierdzić z poziomu edycji repozytorium. Po pobraniu zmian należy zbudować projekt lokalnie i zgłosić ewentualne błędy kompilatora.
