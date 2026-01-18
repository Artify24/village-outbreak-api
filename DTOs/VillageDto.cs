using VillageOutbreakAPI.Models;

public class VillageDto
{
     public int VillageId { get; set; }
     public string Name { get; set; } = null!;

    public int Population { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public double? Saturation { get; set; }

    public double? EnvRisk { get; set; }

    public int? Month { get; set; }

    public bool? IsMonsoon { get; set; }

     public virtual VillageCase? VillageCases { get; set; }
}