using System.ComponentModel.DataAnnotations;

namespace GiyimSitesi.Models
{
    public class Kullanicilar
    {
        [Key]
        public int KullaniciID { get; set; }
        [Required(ErrorMessage ="Adı Kısmı Boş Bırakılamaz")]
        public string Ad { get; set; } = string.Empty;
        [Required(ErrorMessage = "Soyadı Kısmı Boş Bırakılamaz")]
        public string Soyad { get; set; } = string.Empty ;
        [Required(ErrorMessage = "E-posta Kısmı Boş Bırakılamaz")]
        public string Eposta { get; set; } = string.Empty ;
        [Required(ErrorMessage = "Şifre Kısmı Boş Bırakılamaz")]
        public string SifreHash { get; set; } = string.Empty;
        [Required(ErrorMessage = "Telefon Kısmı Boş Bırakılamaz")]
        public string Telefon { get;  set; } = string.Empty;
        public DateTime? KayıtTarihi { get; set; }
        public string Rol {  get; set; } = string.Empty;
        
    }
}
