using System.ComponentModel.DataAnnotations;

namespace GiyimSitesi.Models
{
    public class UrunYildiz
    {
        [Key]
        public int UrunYildizId { get; set; }
        public int ? UrunId { get; set; }
        public int ? YildizSayisi { get; set; }
        public DateTime ? CreatedAt { get; set; }
    }
}
