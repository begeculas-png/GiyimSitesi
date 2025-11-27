using System.ComponentModel.DataAnnotations;

namespace GiyimSitesi.Models
{
    public class Kategoriler
    {
        [Key]
        public int KategoriId { get; set; }
        [Required(ErrorMessage ="Kategori Adı Boş Bırakılamaz")]
        [Display(Name ="Kategori Adı")]
        public string KategoriAd { get; set; }
        [Required(ErrorMessage ="Açıklama Boş Bırakılamaz")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }
        public ICollection<Urunler>? Urunlers { get; set; }
    }
}
