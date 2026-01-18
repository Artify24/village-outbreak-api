using System;
using System.Collections.Generic;

namespace VillageOutbreakAPI.Models;

public partial class DailyReport
{
    public int ReportId { get; set; }

    public int VillageId { get; set; }

    public double? WaterPh { get; set; }

    public double? Temp { get; set; }

    public double? Humidity { get; set; }

    public int? DiarrheaCases { get; set; }

    public int? TyphoidCases { get; set; }

    public int? CholeraCases { get; set; }

    public double? Saturation { get; set; }

    public DateOnly? RecordedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Village Village { get; set; } = null!;
}
