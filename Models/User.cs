using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BT.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        [Display(Name = "Kullanıcı Adı")]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }

        [Required]
        [Display(Name = "Rol")]
        public string Rol { get; set; }
    }
}


