# APBD10 - Panel uzytkownika

Prosta aplikacja ASP.NET Core MVC do cwiczenia hashowania hasel, uwierzytelniania i autoryzacji.

## Jak uruchomic

1. Wejdz do katalogu projektu:

```powershell
cd C:\Users\48797\szkolne2\APBD10
```

2. Przywroc pakiety i lokalne narzedzia:

```powershell
dotnet restore
dotnet tool restore
```

3. Uruchom aplikacje:

```powershell
dotnet run
```

Baza SQLite `apbd10.db` zostanie utworzona lokalnie przy starcie aplikacji przez migracje EF Core.

## Uzytkownik testowy

Zwyklego uzytkownika utworzysz na stronie `/Account/Register`.

Lokalny uzytkownik Admin jest seedowany automatycznie:

- email: `admin@example.local`
- haslo testowe: `Admin12345!`

To haslo jest tylko lokalnym przykladem do zadania, nie sekretem produkcyjnym.

## Gdzie jest kod

- Hashowanie hasel: `Controllers/AccountController.cs` oraz `Data/AdminSeeder.cs`.
- Konfiguracja cookie authentication: `Program.cs`.
- Konfiguracja EF Core i relacji: `Data/ApplicationDbContext.cs`.
- Rejestracja, logowanie, wylogowanie: `Controllers/AccountController.cs`.
- Prywatny dashboard i notatki: `Controllers/DashboardController.cs`.
- Panel admina: `Controllers/AdminController.cs`.

## Zabezpieczone akcje

- `DashboardController` ma `[Authorize]`, wiec wymaga zalogowania.
- `DashboardController.AddNote` zapisuje notatke dla uzytkownika z claimu, nie z formularza.
- `AdminController` ma `[Authorize(Roles = UserRoles.Admin)]`, wiec wymaga roli `Admin`.
- `AccountController.Logout` ma `[Authorize]`, wiec wylogowanie wymaga aktywnej sesji.

## Pytania

Dlaczego nie wolno przechowywac hasel w postaci jawnej?
Bo wyciek bazy od razu ujawnia hasla uzytkownikow i moze narazic ich konta takze w innych serwisach.

Dlaczego sam SHA-256 nie jest dobrym wyborem do hasel?
SHA-256 jest szybki, a hasla wymagaja funkcji celowo wolniejszych i odporniejszych na masowe zgadywanie, takich jak mechanizmy Identity albo BCrypt.

Po co uzywa sie soli?
Sol sprawia, ze takie same hasla maja rozne hashe i utrudnia korzystanie z gotowych tablic oraz porownywanie hashy miedzy kontami.

Czym rozni sie sol od pieprzu?
Sol jest unikalna dla hasla i moze byc przechowywana razem z hashem. Pieprz jest wspolnym sekretem aplikacji i powinien byc trzymany poza baza.

Czym rozni sie uwierzytelnienie od autoryzacji?
Uwierzytelnienie potwierdza, kim jest uzytkownik. Autoryzacja decyduje, do czego ten uzytkownik ma dostep.

Dlaczego ukrycie linku w widoku nie wystarcza jako zabezpieczenie?
Bo uzytkownik moze wpisac adres recznie. Zabezpieczenie musi byc po stronie kontrolera albo akcji.

Dlaczego komunikat "nie ma takiego uzytkownika" przy logowaniu moze byc problemem?
Bo pozwala sprawdzac, ktore adresy email maja konta w aplikacji. Bezpieczniejszy jest ogolny komunikat o blednych danych logowania.
