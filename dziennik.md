# Dziennik weryfikacji

## 2026-12-13 — budowa 2 notatnika

- Sprawdzone: status repozytorium i lista zmian po poprzednich rundach.
- Wynik: budowa 2 zawierała działający notatnik z `notatki.md`, ale część obietnic README i stanu interfejsu została przyjęta bez wykonania ponownej kontroli po każdej zmianie.
- Nie wiadomo: ile zapisów w realnym oknie UI zachowało dane przed wstecznym dodaniem dzisiejszych testów.

## 2026-12-13 — trzy sprawdzenia notatnika

- Sprawdzone: `dotnet build notatnik.csproj`.
- Wynik: 0 błędów, 0 ostrzeżeń.
- Sprawdzone: uruchomienie aplikacji `dotnet run --project notatnik.csproj`.
- Wynik: proces `notatnik.exe` uruchomił się i pozostał aktywny; okno zostało zamknięte po potwierdzeniu aktywnego procesu.
- Sprawdzone: `dotnet run --project tests/SaveProbe/SaveProbe.csproj -- --five`.
- Wynik: zapisano pięć wpisów do jednego `notatki.md`; najnowszy wpis jest pierwszy, zachowano wielolinijkową treść i polskie znaki. Plik tymczasowy znalazł się poza repozytorium i nie został dodany do projektu.
- Nie wiadomo: zachowanie aplikacji przy jednoczesnym otwarciu `notatki.md` przez inną aplikację i przy pełnym dysku.

## 2026-12-13 — nazwa z notatnika sprawdzona w dokumentacji

- Nazwa: `TextWrapping` w elemencie `TextBlock` w [MainWindow.axaml](MainWindow.axaml).
- Link: https://api-docs.avaloniaui.net/docs/P_Avalonia_Controls_TextBlock_TextWrapping
- Wynik odczytu 2026-12-13: dokumentacja definiuje `TextWrapping` jako właściwość ustawiającą tryb zawijania tekstu kontrolki. W notatniku `TextWrapping="Wrap"` pozwala treści pola i komunikatu zajmować wiele linii zamiast pozostawać jedną linią.
