using System;
using System.Collections.Generic;

namespace VillageOutbreakAPI.Models;

public partial class User
{
    public int UserId { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string? Name { get; set; }

    public int? VillageId { get; set; }

    public string? Role { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Village? Village { get; set; }
}
