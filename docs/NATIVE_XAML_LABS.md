# Natywny wariant ParcelFlow (MAUI + XAML)

Ta gałąź zawiera eksperymentalną implementację interfejsu natywnego MAUI/XAML dla pierwszych etapów projektu laboratoryjnego. Gałąź `master` z interfejsem React/HybridWebView pozostaje bez zmian.

## Zakres

- Menu aplikacji i nawigacja Shell z podziałem na dane podstawowe, operacje magazynowe oraz system.
- Widoki dla wszystkich 22 encji/tabel zarejestrowanych w `ParcelFlowDbContext`.
- Odczyt danych z EF Core.
- Dla tabel zawierających FK widok pokazuje dodatkowo czytelne wartości nawigacji do powiązanych rekordów (np. nazwę klienta lub produktu).
- Formularz tworzenia dla encji bez FK, generowany z sygnatury statycznej metody `Create` encji.
- Lokalny filtr tekstowy dla bieżącego zestawu rekordów (maksymalnie 200 wierszy w widoku).

## Architektura

- UI: .NET MAUI, XAML, Shell, ContentPage, CollectionView.
- Dane: istniejący `ParcelFlow.Infrastructure.Persistence.ParcelFlowDbContext`.
- ORM: EF Core + SQL Server.
- Ta wersja odczytuje i zapisuje bazę bezpośrednio przez EF Core. Nie korzysta z React ani endpointów HTTP.
- Encje z FK są wyświetlane, ale dodawanie w tym pierwszym etapie jest celowo ograniczone do tabel bez FK.

## Uruchomienie

1. Przełącz repozytorium na `feature/native-xaml-labs`.
2. Otwórz solution w Visual Studio/Rider z zainstalowanym workloadem .NET MAUI i SDK .NET 11.
3. Uruchom projekt `src/ParcelFlow.Maui/ParcelFlow.Maui.csproj` na Windows.
4. Domyślne połączenie to LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;`.
5. Możesz nadpisać połączenie zmienną środowiskową `ConnectionStrings__ParcelFlow` albo przyciskiem „Ustaw connection string” na pulpicie. Zmiana zapisana w Preferences zacznie działać po restarcie aplikacji.

Przy pierwszym uruchomieniu wariant XAML wykonuje migracje EF Core i uruchamia istniejące seedery referencyjne oraz demonstracyjne. Używaj dedykowanej developerskiej bazy ParcelFlow, nie bazy produkcyjnej.

## Uwagi / zakres do dalszej pracy

- Nie uruchomiono tutaj kompilacji Windows MAUI. Wymaga ona lokalnego środowiska Windows z workloadem MAUI.
- Formularze dodawania wykorzystują publiczne metody `Create` w encjach. Encje bez takiej metody nie otrzymują aktywnego przycisku dodawania.
- Sortowanie kolumn, edycja i usuwanie rekordów oraz bardziej zaawansowane formularze relacji nie są częścią tego pierwszego etapu.
- Tabela jest ograniczona do pierwszych 200 rekordów; filtr działa w pamięci na tym zestawie.
