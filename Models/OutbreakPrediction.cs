using System;
using System.Collections.Generic;

namespace VillageOutbreakAPI.Models;

public partial class OutbreakPrediction
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public DateOnly? PredictionDate { get; set; }

    public string? RiskLevel { get; set; }

    public double? Probability { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Village Village { get; set; } = null!;
}
