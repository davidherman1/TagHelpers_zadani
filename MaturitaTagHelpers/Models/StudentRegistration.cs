using System;
using System.ComponentModel.DataAnnotations;

namespace MaturitaTagHelpers.Models
{
    public class StudentRegistration
    {
        // TODO: Doplňte validační atributy pro jméno
        // - Pole je povinné (chybová hláška: "Jméno je povinné")
        // - Délka řetězce 2-50 znaků (chybová hláška: "Jméno musí mít 2-50 znaků")
        // - Display name: "Jméno"
        [Display(Name = "Jméno")]
        public string FirstName { get; set; }

        // TODO: Doplňte validační atributy pro příjmení
        // - Pole je povinné (chybová hláška: "Příjmení je povinné")
        // - Délka řetězce 2-50 znaků (chybová hláška: "Příjmení musí mít 2-50 znaků")
        // - Display name: "Příjmení"
        [Display(Name = "Příjmení")]
        public string LastName { get; set; }

        // TODO: Doplňte validační atributy pro email
        // - Pole je povinné (chybová hláška: "Email je povinný")
        // - Validace emailové adresy (chybová hláška: "Neplatný formát emailu")
        // - Display name: "Email"
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Heslo je povinné")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Heslo musí mít minimálně 6 znaků")]
        [DataType(DataType.Password)]
        [Display(Name = "Heslo")]
        public string Password { get; set; }

        // TODO: Doplňte validační atribut pro porovnání s heslem
        // - Pole je povinné (chybová hláška: "Potvrzení hesla je povinné")
        // - DataType: Password
        // - Porovnání s polem "Password" (chybová hláška: "Hesla se neshodují")
        // - Display name: "Potvrzení hesla"
        [Required(ErrorMessage = "Potvrzení hesla je povinné")]
        [DataType(DataType.Password)]
        [Display(Name = "Potvrzení hesla")]
        public string ConfirmPassword { get; set; }

        // TODO: Doplňte validační atribut pro rozsah hodnot
        // - Pole je povinné (chybová hláška: "Věk je povinný")
        // - Rozsah 15-25 (chybová hláška: "Věk musí být mezi 15 a 25 lety")
        // - Display name: "Věk"
        [Display(Name = "Věk")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Datum narození je povinné")]
        [DataType(DataType.Date)]
        [Display(Name = "Datum narození")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Obor studia je povinný")]
        [Display(Name = "Obor studia")]
        public string StudyField { get; set; }

        // TODO: Doplňte validační atribut pro maximální délku
        // - Maximální délka 500 znaků (chybová hláška: "Poznámka může mít maximálně 500 znaků")
        // - Display name: "Poznámka"
        [Display(Name = "Poznámka")]
        public string? Notes { get; set; }

        // TODO: Doplňte validační atributy pro checkbox
        // - Pole je povinné (chybová hláška: "Musíte souhlasit s podmínkami")
        // - Hodnota musí být true (použijte Range s typeof(bool))
        // - Display name: "Souhlasím s podmínkami"
        [Display(Name = "Souhlasím s podmínkami")]
        public bool AgreeToTerms { get; set; }
    }
}
