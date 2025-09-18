# PokemonApp

## Opis projektu
PokemonApp to prosty projekt w Windows Forms, który umożliwia przeglądanie informacji o Pokémonach, ich typach, zdolnościach oraz symulowanie pojedynków między wybranymi Pokémonami. Aplikacja korzysta z publicznego API [PokeAPI](https://pokeapi.co/) do pobierania danych.

---

## Co zrobiono
- Pobieranie i wyświetlanie pierwszych 20 Pokémonów (nazwa, ID).  
- Wyświetlanie szczegółów wybranego Pokémona w osobnym oknie:  
  - Sprite (obrazek)  
  - Typy i zdolności  
  - Ścieżka ewolucji  
- Pobieranie szczegółów typu Pokémonów i wyświetlanie relacji obrażeń (damage relations).  
- Prosta symulacja walki dwóch wybranych Pokémonów z uwzględnieniem:  
  - Statystyk ataku i obrony  
  - Typów i modyfikatorów obrażeń  
  - Losowego współczynnika obrażeń  
  - Kolejności ataku według szybkości (Speed)  
- Wyświetlanie logu walki i aktualnych HP w czasie rzeczywistym.  

---

## Jak zrobiono
- **Windows Forms** – interfejs graficzny tworzony w Designerze, przyciski i listboxy obsługują zdarzenia kliknięć/double-clicków.  
- **HttpClient + GetFromJsonAsync** – pobieranie danych JSON z PokeAPI i deserializacja do klas C#.  
- **Asynchroniczność (`async/await`)** – pobieranie danych i symulacja walki nie blokują UI.  
- **Klasy modelowe** – reprezentacja Pokémonów, typów, statystyk, ewolucji i damage relations.  
- **Logika walki** – funkcja `SimulateBattleAsync` i `DoAttack` symulują tury walki z losowym współczynnikiem i uwzględnieniem typów.  
- **Obsługa wyjątków** – połączenia z API są zabezpieczone blokami try/catch z komunikatami dla użytkownika.  

---

## Możliwe poprawki i rozszerzenia
- Dodanie dokumentacji w kodzie (komentarze, podsumowania metod).  
- Optymalizacja klas (np. uproszczenie Pokemon/Type, lepsze użycie właściwości, unikanie powtarzania kodu).  
- Zmiana `ShowDialog()` na `Show()` w oknach szczegółów.  
- Możliwość pobierania większej liczby Pokémonów.  
- Użycie **słownika (`Dictionary`)** do przechowywania Pokémonów według nazwy lub ID – przyspieszenie wyszukiwania w symulacji walki.  
- Poprawa UI – np. progres bary, kolorowanie typów.
