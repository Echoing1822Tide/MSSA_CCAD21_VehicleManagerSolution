using System.ComponentModel.DataAnnotations;

namespace VehicleModels;

public enum BodyType
{
    Sedan,
    Coupe,
    Sports,
    [Display(Name = "Sports Utility Vehicle")]
    SUV,
    CrossOver,
    Minivan,
    Wagon,
    Hatchback,

}