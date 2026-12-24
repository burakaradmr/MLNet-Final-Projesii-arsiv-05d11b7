namespace _04_WebArayuzu.Models;

// ============================================================
//  ORTAK TABAN SINIF (hocanın CoreMVC düzenindeki BaseEntity)
//  Her tabloda bulunan alanlar burada bir kez yazılır:
//  Id, aktiflik, oluşturma ve güncelleme zamanı.
// ============================================================

public class BaseEntity
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}
