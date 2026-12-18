# Zadanie 3.2 — Notatnik Avalonia

Aplikacja desktopowa zapisujująca notatki do jednego pliku `notatki.md` w katalogu uruchomienia.

## Format

Każdy wpis zaczyna się od nagłówka i treści:

```markdown
## 2026-09-08 14:32 — Tytuł
Treść notatki
```

Między wpisami znajduje się pusta linia. Najnowszy wpis jest na górze. Plik zapisuje się w UTF-8 bez BOM, więc polskie znaki pozostają polskimi znakami.

## Uruchomienie

```powershell
cd C:\Users\Oskar\03
dotnet restore
dotnet run
```

## Własną ręką — obsługa błędu zapisu

W `SaveButton_Click` zapis jest objęty blokiem `try/catch`. Gdy zapis się nie powiedzie, aplikacja nie zamknie się bez komunikatu — pod przyciskiem pojawi się zdanie zawierające `ex.Message`. Po naruszeniu uprawnień pliku można sprawdzić zachowanie przez ustawienie `notatki.md` jako tylko do odczytu.

## Rundy i powtórka

Folder `rundy/` zawiera kopie wyników rund 1–5 oraz powtórkę jednej rundy bez zmiany prośby.

Niedeterministyczność modelu: dwa uruchomienia tej samej prośby mogą dać różne odpowiedzi. Stąd część różnic między rundami 1–4 mogła wynikać z niedeterministycznego procesu generowania, a część z dopisanego formatu i przykładów.

## Dodatkowa rada producenta modelu

Dodatkowa rada dla modelu Claude: „Use XML tags to structure prompts” — dobrze rozdziel instrukcję, dane wejściowe i wymagany format, np. osobnymi sekcjami. Zalecenie przez przejrzystą strukturę ogranicza mieszanie roli, danych i przykładu.

Źródło: [Claude prompting best practices](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices), odczytano 19.12.2026.

## Źródła lekcji

- [Few-shot prompting — GPT-3](https://arxiv.org/abs/2005.14165)
- [Chain-of-Thought Prompting](https://arxiv.org/abs/2201.11903)
- [Gemini thinking](https://ai.google.dev/gemini-api/docs/thinking)
- [Avalonia 12 breaking changes](https://v11.docs.avaloniaui.net/docs/avalonia12-breaking-changes/)
- [Avalonia file dialogs](https://docs.avaloniaui.net/docs/services/file-dialogs)
