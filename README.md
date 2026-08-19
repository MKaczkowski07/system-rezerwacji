# System Rezerwacji "Brzeg Spokoju"

Prosta, elegancka i w pełni funkcjonalna aplikacja webowa do zarządzania wynajmem domków wypoczynkowych i pokoi. Projekt został zbudowany w architekturze **MVC (Model-View-Controller)** przy użyciu **ASP.NET Core** oraz **Entity Framework Core**.

Stworzona z myślą o zapewnieniu płynnego doświadczenia zarówno dla gości rezerwujących pobyt, jak i dla administratora zarządzającego obiektem.

## Główne funkcjonalności

### Panel Klienta (Front-end)
* **Katalog obiektów:** Dynamiczne generowanie kafelków z ofertą na stronie głównej (tylko obiekty oznaczone jako "Aktywne").
* **Podstrona szczegółów:** Każdy domek posiada dedykowaną stronę z długim opisem, ceną, zdjęciem zewnętrznym oraz galerią zdjęć wnętrza.
* **Inteligentny system rezerwacji:** 
  * Wbudowana logika zapobiegająca "overbookingowi" (blokada rezerwacji, jeśli wybrane daty nakładają się na już istniejącą rezerwację).
  * Automatyczne przeliczanie całkowitego kosztu pobytu.
  * Komunikaty o sukcesie operacji.
* **Responsywny design:** Nowoczesny interfejs oparty na frameworku **Bootstrap 5**, dostosowany do urządzeń mobilnych.

### Panel Administratora (Back-office)
* **Autoryzacja:** Cały panel zabezpieczony "murem autoryzacji" dzięki **ASP.NET Core Identity**.
* **Zarządzanie obiektami (CRUD):** Dodawanie, edycja i ukrywanie domków. Pełna kontrola nad opisami i ścieżkami do zdjęć.
* **Zabezpieczenie bazy danych:** Wbudowany mechanizm ochronny blokujący możliwość usunięcia obiektu, który posiada historię rezerwacji (ochrona integralności danych finansowych).
* **Zarządzanie rezerwacjami:** Przegląd napływających rezerwacji i możliwość zmiany ich statusu (Oczekująca / Zatwierdzona / Odrzucona).

## Wykorzystane Technologie

* **Język:** C# 
* **Framework:** .NET / ASP.NET Core MVC
* **Baza danych:** SQL Server / LocalDB
* **ORM:** Entity Framework Core (Code-First approach)
* **Front-end:** HTML5, CSS3, Bootstrap 5, Razor Views
