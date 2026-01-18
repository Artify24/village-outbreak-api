using System;
using System.Collections.Generic;

namespace VillageOutbreakAPI.Models;

public partial class VillageCase
{
    public int VillageCasesId { get; set; }

    public int? DiarrheaCases { get; set; }

    public int? TyphoidCases { get; set; }

    public int? CholeraCases { get; set; }

    public int? Lag7dDiarrhea { get; set; }

    public int? Lag14dDiarrhea { get; set; }

    public int? Lag30dDiarrhea { get; set; }

    public int? Lag7dTyphoid { get; set; }

    public int? Lag14dTyphoid { get; set; }

    public int? Lag30dTyphoid { get; set; }

    public int? Lag7dCholera { get; set; }

    public int? Lag14dCholera { get; set; }

    public int? Lag30dCholera { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Village> Villages { get; set; } = new List<Village>();
}
