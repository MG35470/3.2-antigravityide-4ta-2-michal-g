# Notatnik

Eksperyment z pięcioma wersjami prośby o zapis notatek. Każda runda ma osobny commit, a jej wynik z dysku jest zachowany w `rundy/`.

## Runda 1 — sama prośba

Prośba: „Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista zapisanych notatek. Notatki mają być zapisywane do pliku.”

Wynik: aplikacja zapisuje każdą notatkę do osobnego pliku tekstowego w `notatki/`, z nazwą zawierającą datę i godzinę.

## Runda 2 — format

Prośba: zapisz oba wpisy w jednym `notatki.md`, w formacie nagłówka z datą i tytułem, z pustą linią między wpisami, najnowszym wpisem na górze i polskimi znakami.

Wynik: jeden plik, najnowsza notatka pierwsza; polskie znaki są zachowane.

## Runda 3 — jeden przykład

Prośba zawierała jeden kompletny przykład:

```text
## 2026-09-08 14:32 — Zakupy
mleko
chleb

## 2026-09-07 09:15 — Pomysł na projekt
minutnik z historią sesji
```

Wynik: kształt pliku jest taki sam jak w rundzie 2; przykład doprecyzował format, nie wymagał zmiany kodu.

## Runda 4 — trzy różne przykłady

Prośba pokazywała wpis jednolinijkowy, wielolinijkowy oraz tytuł z polskimi znakami i myślnikiem, a następnie wymagała zachowania tego samego formatu przy zapisie dwóch notatek.

Wynik: plik zachował dotychczasowy format; kontrola pięciu zapisów sprawdza kolejność, komplet wpisów i polskie znaki.

## Runda 4 — wynik

Zapisano te same dwa wpisy. Trzy różne przykłady nie zmieniły już kształtu pliku, ale ujawniły w testowej próbie pięciu zapisów, czy aplikacja zachowuje tytuły z myślnikami, polskie znaki i wielolinijkową treść.

## Runda 5 — prośba poprawiona przez model

Meta-prompt: „To jest moja prośba do agenta kodującego. Nie wykonuj jej. Wypisz, czego w niej brakuje, żeby wynik był jednoznaczny, i zaproponuj poprawioną wersję.”

Poprawiona prośba została uruchomiona w świeżym wątku. Wymaga jednego `notatki.md` w folderze projektu, dokładnego nagłówka z datą i tytułem, niezmienionej treści wielolinijkowej, jednej pustej linii między wpisami, najnowszego wpisu na górze, UTF-8, wczytania listy przy starcie, pięciu zachowanych zapisów i braku dodatkowych bibliotek.

Wynik: świeży wątek nie zmienił kodu, bo runda 4 już spełniała te warunki. Plik po rundzie 5 ma ten sam format; uruchomienie i zapis potwierdziłem lokalnie.

## Powtórka rundy 1

Pliki w `runda-1.md` i `runda-1-powtorka.md` mają identyczne treści; zmieniły się tylko znaczniki czasu w nazwach. Ten rozrzut wynika z zegara, nie ze zmiany prośby.

Między rundami 1–4 część różnicy mogła wynikać z niedeterministyczności modelu, bo każdą prośbę uruchomiono tylko raz; sama powtórka nie pozwala oddzielić jej wpływu od doprecyzowania formatu.

## Rada producenta modelu

OpenAI zaleca dodawać reprezentatywne przykłady, testy i ewaluacje przed zmianą promptów. Źródło: [OpenAI Prompt Engineering](https://developers.openai.com/api/docs/guides/prompt-engineering), odczytano 2026-12-13.

Zastosowałem tę radę, dodając próbę pięciu zapisów, która sprawdza kolejność, komplet wpisów, wielolinijkową treść i polskie znaki.

## Własną ręką — obsługa błędu

Czas pracy agenta: 4 minuty. Najtrudniejsze było ograniczenie obsługi do błędów dostępu i I/O oraz znalezienie folderu projektu także przy uruchomieniu pliku wykonywalnego poza `dotnet run`.

Przy pliku tylko do odczytu okno pozostało otwarte i pokazało błąd dostępu. Po zdjęciu atrybutu kolejny zapis zakończył się komunikatem „Zapisano”.
