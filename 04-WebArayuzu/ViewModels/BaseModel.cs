using System.ComponentModel.DataAnnotations;

namespace _04_WebArayuzu.ViewModels;

// ============================================================
//  ORTAK VIEWMODEL TABANI (hocanın BaseModel düzeni)
// ============================================================

public class BaseModel
{
    public int Id { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; }

    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}
