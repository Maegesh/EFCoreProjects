using System;
using System.Collections.Generic;

namespace mvcvehicle.Models;

public partial class Bike
{
    public int BikeId { get; set; }

    public string? BikeName { get; set; }

    public string? BikeBrand { get; set; }

    public decimal? BikePrice { get; set; }
}
