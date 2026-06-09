using System;
using System.Collections.Generic;

namespace EntityFrameworkCore.Data.ScaffoldModels;

public partial class Player
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public decimal? Salary { get; set; }
}
