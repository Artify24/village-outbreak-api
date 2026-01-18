using System;
using System.Collections.Generic;

namespace VillageOutbreakAPI.Models;

public partial class Village
{
    public int VillageId { get; set; }

    public string Name { get; set; } = null!;

    public int Population { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public int? VillageCasesId { get; set; }

    public double? Saturation { get; set; }

    public double? EnvRisk { get; set; }

    public int? Month { get; set; }

    public bool? IsMonsoon { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<DailyReport> DailyReports { get; set; } = new List<DailyReport>();

    public virtual ICollection<OutbreakPrediction> OutbreakPredictions { get; set; } = new List<OutbreakPrediction>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual VillageCase? VillageCases { get; set; }
}
