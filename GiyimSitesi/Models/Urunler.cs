using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace GiyimSitesi.Models
{
    public class Urunler
    {
        [Key]
        public int UrunId { get; set; }
        public string UrunAd { get; set; } = string.Empty;  
        public string Aciklama { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,4)")]
        public decimal ? Fiyat { get; set; }
        public int ? StokAdet { get; set; }
        [ForeignKey("Kategorilers")]
        public int ? KategoriId { get; set; }
        public Kategoriler ? Kategoriler { get; set; }
        public string ? Renk {  get; set; }
        public string ? Beden { get; set; }
        public string ? GorselUrl { get; set; }
        public bool  Aktif {  get; set; }
        
        [NotMapped]
        public IFormFile? Picture { get; set; }
        public ICollection<Comments>? Comments { get; set; }

    }
}
