using System;
using System.Collections.Generic;

namespace mvcvehicle.Models;

public partial class Car
{
    public int CarId { get; set; }

    public string? CarName { get; set; }

    public string? CarBrand { get; set; }

    public decimal? CarPrice { get; set; }
}
