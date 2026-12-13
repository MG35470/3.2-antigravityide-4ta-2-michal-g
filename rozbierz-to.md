# Rozbierz to

Poniżej rozbieram trzy błędy pozostawione w fragmentach `NotesWindow.axaml.cs`, oprócz braku klasy `SaveFileDialog`.

## 1. Zegar wpisuje do UI z wątku czasu

- **Na czym polega:** `System.Timers.Timer.Elapsed` wykonuje zdarzenie na wątku z puli wątków. Fragment przypisuje `"Zapisano"` bezpośrednio do `StatusText.Text`, więc aktualizacja kontrolki niekoniecznie następuje w wątku interfejsu.
- **Kształt halucynacji:** coś, co istnieje, ale zostało użyte źle.
- **Kiedy ujawni się:** zwykle dopiero po uruchomieniu aplikacji i przejściu czasu pierwszego wywołania timera; okres jedno- lub dwuminutowy nie wywołuje błędu podczas budowania.
- **Czym sprawdziłbym:** uruchomiłbym aplikację i poczekał na zdarzenie, obserwując status i zapis w logu błędów. Z perspektywy Avaloni można też sprawdzić, czy kod przełącza aktualizację do wątku UI przez mechanizm interfejsu.
- **Moje sprawdzenie:** mój notatnik nie ma `System.Timers.Timer`, puli wątków ani aktualizacji statusu z timera. W [MainWindow.axaml.cs](MainWindow.axaml.cs) metoda `SaveNote_Click` aktualizuje `StatusText.Text` bezpośrednio w zdarzeniu przycisku, więc nie ma tego samego błędu.

## 2. Zapis może skasować dotychczasową treść pliku

- **Na czym polega:** `File.WriteAllText(path, NoteBox.Text)` nie dodaje treści do istniejącego pliku. Jeśli użytkownik wybierze nazwę pliku, który już zawiera notatki, poprzednia zawartość zostanie zastąpiona nowym tekstem.
- **Kształt halucynacji:** odpowiedź działa zgodnie z kodem, ale nie spełnia obietnicy zachowania danych notatnika. Odpowiada temu „zdanie o kodzie, które nie jest prawdą” albo można widzieć to jako przypadek prawdziwego, ale niewłaściwie użytego API; najważniejszy jest faktyczny skutek utraty danych.
- **Kiedy ujawni się:** dopiero po kilku zapisach albo ponownym otwarciu istniejącego pliku i zapisaniu nowej treści pod jego nazwą.
- **Czym sprawdziłbym:** przygotowałbym plik z już istniejącą treścią, zapisałbym w niego nową notatkę i odczytałbym wynik. Przypadek „Save” powinien zachować poprzedni wpis albo model powinien mieć jawny format łączenia treści.
- **Moje sprawdzenie:** mój notatnik nie kasuje wcześniejszych wpisów. `NoteStore.Save` czyta obecny `notatki.md`, buduje nową treść z nowym wpisem na początku i dopiero zapisuje całość. Probe `dotnet run --project tests/SaveProbe/SaveProbe.csproj -- --five` potwierdził pięć zachowanych wpisów, najnowszy pierwszy, polskie znaki i treść wielolinijkową.

## 3. Komentarz obiecuje obsługę błędów, której nie ma

- **Na czym polega:** zdanie „Obsługa błędów zapisu jest w środku” nie jest prawdziwe. Fragment nie ma `try/catch`, nie sprawdza `path` ani nie reaguje na odmowę wyboru pliku lub brak uprawnień. Sama nazwa metody nie zmienia tego faktu.
- **Kształt halucynacji:** zdanie o kodzie, które nie jest prawdą.
- **Kiedy ujawni się:** dopiero przy odczytaniu kodu albo przy błędzie działania — np. anulowaniu dialogu, pustej ścieżce, braku miejsca lub dostępie bez uprawnień.
- **Czym sprawdziłbym:** odczytałbym kod wokół `WriteAllText`, a potem próbowałbym zapisu w katalogu tylko do odczytu, odwołania dialogu i brakującej ścieżki.
- **Moje sprawdzenie:** mój notatnik nie ma tego niezgodnego komentarza. W `SaveNote_Click` istnieje jawny `try/catch` dla `IOException` i `UnauthorizedAccessException`, który pokazuje „Nie udało się zapisać” zamiast pozorować poprawny zapis. Zgodnie z wcześniejszą weryfikacją repozytorium zapis w katalogu tylko do odczytu również pozostawił okno otwarte i pokazał ten komunikat.
