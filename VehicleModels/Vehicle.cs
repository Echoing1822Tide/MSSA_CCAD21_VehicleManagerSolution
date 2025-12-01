using System.Text.Json.Serialization;

namespace VehicleModels;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]  //might not need this line
[JsonDerivedType(typeof(Car),"car")]
[JsonDerivedType(typeof(Truck),"truck")]
public abstract class Vehicle
{
    // Properties
    public string VIN { get; set;} = string.Empty;
    public int Year { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    //    public string Color { get; set; } = string.Empty;
    public double Mileage { get; set; }
    public bool IsAutomatic { get; set; }

    // Constructors
    public Vehicle()
    {

    }

    public Vehicle(string vin, int year, string make, string model, double mileage, bool isAnAutomatic)
    {
        Year = year;
        Make = make;
        Model = model;
        Mileage = mileage;
        IsAutomatic = isAnAutomatic;
        VIN = vin;
    }

    // Methods

    public override string ToString()
    {
        return $"VIN:{VIN}\tYear: {Year}\tMake: {Make}\t" +
                                    $"Model: {Model}\tMileage: {Mileage}\t" +
                                    $"Is automatic: {(IsAutomatic ? "Yes" : "No")}"; ;
    }

    // more methods
    // needs access myVehicle

    // Method to determine next oil change
}
