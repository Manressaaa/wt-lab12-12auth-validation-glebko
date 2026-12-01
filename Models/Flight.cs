using System.ComponentModel.DataAnnotations;

namespace wt_lab12_12auth_validation_glebko.Models; 

public class Flight
{
    public int nomer_reisa { get; set; }

    [Required(ErrorMessage = "РЈРєР°Р¶РёС‚Рµ РіРѕСЂРѕРґ РІС‹Р»РµС‚Р°")]
    [StringLength(50, ErrorMessage = "РќРµ Р±РѕР»РµРµ 50 СЃРёРјРІРѕР»РѕРІ")]
    public string gorod_vilet { get; set; } = "";

    [Required(ErrorMessage = "РЈРєР°Р¶РёС‚Рµ РіРѕСЂРѕРґ РїСЂРёР»С‘С‚Р°")]
    [StringLength(50, ErrorMessage = "РќРµ Р±РѕР»РµРµ 50 СЃРёРјРІРѕР»РѕРІ")]
    public string gorod_prilet { get; set; } = "";

    [Required(ErrorMessage = "РЈРєР°Р¶РёС‚Рµ РґР°С‚Сѓ Рё РІСЂРµРјСЏ РІС‹Р»РµС‚Р°")]
    public DateTime vremya_vileta { get; set; } = DateTime.UtcNow; 

    [Required(ErrorMessage = "РЈРєР°Р¶РёС‚Рµ С†РµРЅСѓ")]
    [Range(0, 1000000, ErrorMessage = "Р¦РµРЅР° РґРѕР»Р¶РЅР° Р±С‹С‚СЊ РѕС‚ 0 РґРѕ 1 000 000")]
    public decimal cena { get; set; }

    [Required(ErrorMessage = "РЈРєР°Р¶РёС‚Рµ РєРѕР»РёС‡РµСЃС‚РІРѕ РјРµСЃС‚")]
    [Range(0, 1000, ErrorMessage = "РњРµСЃС‚ РґРѕР»Р¶РЅРѕ Р±С‹С‚СЊ РѕС‚ 0 РґРѕ 1000")]
    public int mesta { get; set; }

    public bool dostupno { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string Description { get; set; } = "";
    public int BaggageWeight { get; set; }
}
