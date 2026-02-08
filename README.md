# Maturitní Zadání: ASP.NET Tag Helpers a Validace

Tento projekt slouží jako praktické zadání pro ověření znalostí v oblasti vývoje webových aplikací pomocí frameworku ASP.NET Core. Cílem je dokončit implementaci registračního formuláře studenta.

## 🎯 Cíle zadání

Vaším úkolem je zprovoznit registrační formulář tak, aby splňoval následující požadavky:
1. **Model**: Zabezpečit datovou integritu pomocí validačních atributů.
2. **Controller**: Implementovat logiku pro zpracování formuláře a ošetření stavu validity.
3. **View**: Vytvořit uživatelské rozhraní s využitím moderních Tag Helperů pro ASP.NET Core.

## 📁 Struktura projektu

Projekt je připraven v rozpracovaném stavu:
- `MaturitaTagHelpers/Models/StudentRegistration.cs`: Model s definicí datových polí (obsahuje TODO pro validace).
- `MaturitaTagHelpers/Controllers/RegistrationController.cs`: Controller pro řízení toku registrace (obsahuje TODO pro logiku).
- `MaturitaTagHelpers/Views/Registration/Index.cshtml`: Hlavní pohled s formulářem (obsahuje TODO pro komponenty uživatelského rozhraní).

## 📝 Seznam úkolů

### 1. Validace Modelu (30 bodů)
V souboru `StudentRegistration.cs` doplňte příslušné validační atributy tak, aby:
- Všechna kritická pole byla povinná s odpovídající chybovou hláškou.
- Textová pole měla omezení na délku řetězce.
- Emailová adresa byla ve správném formátu.
- Heslo a jeho potvrzení se shodovaly.
- Věk byl v logickém rozsahu (např. 15–25 let) a checkbox se souhlasem musel být zaškrtnut.

### 2. Logika v Controlleru (15 bodů)
V souboru `RegistrationController.cs` implementujte:
- Přípravu dat pro výběrový seznam (dropdown) v metodě `Index` (GET i POST).
- Kontrolu stavu validity modelu při odeslání formuláře.
- Přesměrování na úspěšnou stránku v případě správného vyplnění.
- Návrat k formuláři se zobrazením chyb v případě neplatných dat.

### 3. Implementace View s Tag Helpery (40 bodů)
V souboru `Index.cshtml` upravte formulář tak, aby:
- Používal standardní ASP.NET Core Tag Helpery pro definici akcí, popisků, vstupních polí a výběrů.
- Zobrazoval souhrn validačních chyb i konkrétní hlášky u jednotlivých polí.
- Všechny vstupy byly správně propojeny s vlastnostmi modelu.

## ✅ Ověření funkčnosti

Správně vypracované řešení by mělo projít následujícími testy:
1. **Validace**: Při pokusu o odeslání prázdného formuláře se zobrazí chyby u všech povinných polí.
2. **Formáty**: Neplatný formát emailu nebo neshoda hesel vyvolá okamžitou chybu.
3. **Úspěch**: Po zadání platných údajů se zobrazí potvrzovací stránka `Success` se shrnutím zadaných dat.
