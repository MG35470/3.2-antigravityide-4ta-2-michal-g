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
