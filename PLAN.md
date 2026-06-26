# APBD10 - plan realizacji zadania

## Cel

Zbudować prostą aplikację ASP.NET Core MVC z rejestracją, logowaniem, wylogowaniem, prywatnym panelem użytkownika, prywatnymi notatkami oraz stroną administracyjną dostępną wyłącznie dla roli `Admin`.

Projekt będzie trzymany w katalogu `C:\Users\48797\szkolne2\APBD10`, a docelowo w osobnym repozytorium GitHub `APBD10`. Commity i pushe robimy małymi partiami, ale tylko po świadomej decyzji/komendzie, nie automatycznie.

## Założenia techniczne

- ASP.NET Core MVC.
- Cookie authentication zamiast pełnego ASP.NET Core Identity.
- EF Core jako warstwa dostępu do danych.
- `PasswordHasher<AppUser>` z `Microsoft.AspNetCore.Identity` do hashowania haseł.
- Model użytkownika przechowywany w tabeli `AppUsers`, bez jawnego hasła.
- Role jako silnie nazwane wartości w kodzie, co najmniej `User` i `Admin`.
- Prywatne akcje zabezpieczone przez `[Authorize]`.
- Panel admina zabezpieczony przez `[Authorize(Roles = "Admin")]`.
- Pliki utrzymywane poniżej 250 LOC.
- Brak sekretów produkcyjnych w repozytorium.

## Etap 1 - inicjalizacja projektu

1. Utworzyć projekt MVC w katalogu `APBD10`.
2. Zainicjować lokalne repozytorium Git.
3. Dodać sensowny `.gitignore` dla .NET, żeby nie commitować `bin`, `obj`, lokalnej bazy i plików IDE.
4. Sprawdzić, czy projekt uruchamia się lokalnie.
5. Przygotować repozytorium GitHub `APBD10` i podpiąć remote.

Proponowany commit po akceptacji: `chore: init mvc project`

## Etap 2 - model danych i baza

1. Dodać encje:
   - `AppUser`: `Id`, `Email`, `PasswordHash`, `Role`, `CreatedAt`.
   - `UserNote`: `Id`, `AppUserId`, `Title`, `Content`, `CreatedAt`.
2. Dodać `ApplicationDbContext`.
3. Skonfigurować relację `AppUser` -> `UserNote`.
4. Dodać unikalność adresu email.
5. Utworzyć migrację i bazę lokalną.

Proponowany commit po akceptacji: `feat: add user data model`

## Etap 3 - uwierzytelnianie cookies

1. Skonfigurować cookie authentication w `Program.cs`.
2. Ustawić ścieżki logowania i odmowy dostępu:
   - `/Account/Login`
   - `/Account/AccessDenied`
3. Dodać ClaimsPrincipal po poprawnym logowaniu:
   - `NameIdentifier`
   - `Email`
   - `Role`
4. Dodać wylogowanie przez `HttpContext.SignOutAsync`.

Proponowany commit po akceptacji: `feat: add cookie auth`

## Etap 4 - rejestracja

1. Dodać `AccountController`.
2. Dodać widok `/Account/Register`.
3. Dodać osobny view model rejestracji:
   - `Email` wymagany i walidowany jako email.
   - `Password` wymagany, minimum 8 znaków.
4. Przy rejestracji:
   - sprawdzić, czy email nie istnieje,
   - zahashować hasło przez `PasswordHasher<AppUser>`,
   - zapisać użytkownika z rolą `User`,
   - nie logować ani nie wyświetlać hasła.

Proponowany commit po akceptacji: `feat: add user registration`

## Etap 5 - logowanie i wylogowanie

1. Dodać widok `/Account/Login`.
2. Dodać view model logowania:
   - `Email` wymagany,
   - `Password` wymagany.
3. Przy błędnym logowaniu pokazywać tylko ogólny komunikat.
4. Nie zdradzać, czy nie istnieje email, czy hasło jest błędne.
5. Dodać akcję `/Account/Logout`.
6. Dodać widok `/Account/AccessDenied`.

Proponowany commit po akceptacji: `feat: add login flow`

## Etap 6 - prywatny panel i notatki

1. Dodać `DashboardController` zabezpieczony przez `[Authorize]`.
2. Dodać stronę `/Dashboard`.
3. Wyświetlać tylko notatki aktualnie zalogowanego użytkownika.
4. Dodać formularz tworzenia notatki.
5. Dodać view model notatki:
   - `Title` wymagany,
   - `Content` wymagany.
6. Przy zapisie notatki brać `AppUserId` z claimów, nie z formularza.

Proponowany commit po akceptacji: `feat: add user dashboard`

## Etap 7 - panel admina

1. Dodać `AdminController`.
2. Zabezpieczyć kontroler lub akcję przez `[Authorize(Roles = "Admin")]`.
3. Dodać prosty widok `/Admin`.
4. Zwykły użytkownik ma dostać odmowę dostępu.
5. Niezalogowany użytkownik ma zostać przekierowany do logowania.

Proponowany commit po akceptacji: `feat: add admin page`

## Etap 8 - użytkownik testowy Admin

1. Dodać bezpieczny mechanizm seedowania lokalnego admina.
2. Hasło admina traktować jako lokalne/testowe, nie produkcyjne.
3. Nie wpisywać sekretów produkcyjnych do repozytorium.
4. W README opisać, jak utworzyć użytkownika testowego i jak zalogować się jako Admin.

Proponowany commit po akceptacji: `feat: seed test admin`

## Etap 9 - nawigacja i UX

1. Dodać linki do rejestracji, logowania i wylogowania.
2. Pokazywać link do dashboardu tylko po zalogowaniu.
3. Można ukryć link do admina dla zwykłego użytkownika, ale zabezpieczenie musi pozostać na kontrolerze.
4. Dodać krótkie komunikaty walidacyjne.

Proponowany commit po akceptacji: `feat: polish navigation`

## Etap 10 - README

README ma zawierać:

1. Jak uruchomić aplikację.
2. Jak przygotować lokalną bazę.
3. Jak utworzyć użytkownika testowego.
4. Jak zalogować się jako Admin.
5. Gdzie jest kod hashowania hasła.
6. Gdzie jest konfiguracja uwierzytelniania.
7. Które akcje są zabezpieczone przez `[Authorize]`.
8. Krótkie odpowiedzi na pytania:
   - dlaczego nie wolno przechowywać haseł jawnie,
   - dlaczego sam SHA-256 nie jest dobrym wyborem,
   - po co używa się soli,
   - czym różni się sól od pieprzu,
   - czym różni się uwierzytelnienie od autoryzacji,
   - dlaczego ukrycie linku w widoku nie wystarcza,
   - dlaczego komunikat "nie ma takiego użytkownika" jest problemem.

Proponowany commit po akceptacji: `docs: add project readme`

## Etap 11 - test ręczny przed oddaniem

Sprawdzić checklistę:

1. Aplikacja uruchamia się lokalnie.
2. Rejestracja działa.
3. W bazie nie ma hasła jawnego.
4. Logowanie działa dla poprawnych danych.
5. Logowanie nie działa dla błędnych danych.
6. Niezalogowany użytkownik nie widzi `/Dashboard`.
7. Zwykły użytkownik nie może wejść na `/Admin`.
8. Admin może wejść na `/Admin`.
9. Wylogowanie działa.
10. Notatki jednego użytkownika nie są widoczne dla innego użytkownika.

Proponowany commit po akceptacji: `chore: verify final solution`

## Kolejność pracy

Najbezpieczniejsza kolejność:

1. Projekt i repo.
2. Model danych.
3. Cookie authentication.
4. Rejestracja.
5. Logowanie i wylogowanie.
6. Dashboard.
7. Notatki.
8. Admin.
9. Seed lokalnego admina.
10. README.
11. Finalna weryfikacja.

## Ryzyka do pilnowania

- Nie zapisać hasła jawnie w bazie, logach, widokach ani README.
- Nie użyć SHA-256 ani MD5 do haseł.
- Nie polegać na ukrywaniu linków jako zabezpieczeniu.
- Nie mieszać danych notatek między użytkownikami.
- Nie commitować `bin`, `obj`, lokalnych baz ani sekretów.
- Nie robić commitów ani pushy bez osobnej zgody.
