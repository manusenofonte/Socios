using System;
using System.Collections.Generic;

namespace SociosDev.API.Models;

public partial class FrequentlyQuestion
{
    public int Id { get; set; }

    public string? Question { get; set; }

    public string? Answer { get; set; }

    public string? Category { get; set; }

    public string? Keywords { get; set; }

    public string? UsersRole { get; set; }

    public int? Frequently { get; set; }

    public DateOnly? UpdateDate { get; set; }
}
