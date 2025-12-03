using System.Diagnostics;
using System.Text.Json;
using ConsoleAppProject.Menus;
using ConsoleHelpers;
using VehicleModels;

namespace ConsoleAppProject;

public class Autolot
{
    public int VehicleCount{ get; set; }
    private string Path{ get; set;} = "Vehicles.json";
    private Vehicle[] allVehicles;
    
    //      - Add a Vehicle (done)
    //      - List Vehicles (done)
    //      - Get a single vehicle details
    //      - Update a vehicle
    //      - Remove a vehicle
    //      - Save Vehicles to file (if there are none, let's put 5 sample vehicles in the file)
    //      - Load Vehicles from file (just load from the file we saved to, if there are none in the file, load the 5 sample vehicles)
    //      - Search Vehicles by make/model/year/milage range

    private List<Vehicle> DefaultVehicles => new List<Vehicle> {

        new Car("1GCEC14Z32Z307625", 2000, "Ford", "Taurus", 40000, true, false, BodyType.Sedan),
        new Truck("2GCEC14Z32Z307625", 2010, "Ford", "F150", 25000, true, 8.5, 1500),
        new Car("3GCEC14Z32Z307625",2016, "Honda", "Civic", 120, true, false, BodyType.Hatchback),
        new Truck("4GCEC14Z32Z307625", 2015, "Chevrolet", "Silverado", 60000, false, 7, 2000),
        new Car("5GCEC14Z32Z307625", 1997, "Toyota", "Camry", 1000000, false, true, BodyType.Wagon)
    };
    
    public Autolot(int capacity = 10)
    {
        VehicleCount = 0;
        allVehicles = new Vehicle[capacity];
    }

    //TODO: Add a vehicle should delegate the composition of a vehicle elsewhere
    //      it's only job is to get a vehicle and put it in the right place in the array
    public void AddAVehicle()
    {
        var newVehicle = CreateVehicle();
        EnsureCapacity();
        
        allVehicles[VehicleCount++] = newVehicle;
        
        bool confirmation = InputHelpers.GetInputAsBool("Would you like to display all vehicles?");
        if (confirmation)
        {
           ShowVehicles(); 
        }
    }

    public void ShowVehicles()
    {
        Console.WriteLine(OutputHelpers.BoxedArrayWithTitle("All Vehicles",allVehicles, VehicleCount, 80));
    }

    private string[] GetCarOptions()   
    {
        return new string[] {
            "Car",
            "Truck"
        };
    }

    private void EnsureCapacity()
    {
        if(VehicleCount >= allVehicles.Length)
        {
            Vehicle[] tempArray = new Vehicle[2 * allVehicles.Length];
            for(int i = 0; i < allVehicles.Length; i++)
            {
                tempArray[i] = allVehicles[i];
            }
            allVehicles = tempArray;
        }
    }
    private BodyType GetBodyType()
    {
        string[] names = Enum.GetNames(typeof(BodyType));
        var menuTextBodyType = MenuGenerator.GenerateMenu("Body Type Selection", "Please select a body type", names, 40);
        int choiceBodyType = InputHelpers.GetInputAsInt(menuTextBodyType, confirm: true, min: 1, max: names.Length);
        BodyType bt ;
        switch (choiceBodyType)
        {
            case 1:
                bt = BodyType.Sedan;
                break;
            case 2:
                bt = BodyType.Coupe;
                break;
            case 3:
                bt = BodyType.Sports;
                break;
            case 4:
                bt = BodyType.SUV;
                break;
            case 5:
                bt = BodyType.CrossOver;
                break;
            case 6:
                bt = BodyType.Minivan;
                break;
            case 7:
                bt = BodyType.Wagon;
                break;
            case 8:
                bt = BodyType.Hatchback;
                break;
            default:
                throw new InvalidOperationException("Invalid option");
        }
        return bt;
    }
    
    private Vehicle CreateVehicle()
    {
        bool confirmation = true;
        string[] menuOptions = GetCarOptions();
        Vehicle newVehicle = new Car();
        
        var menuText = MenuGenerator.GenerateMenu("Car Selection Menu", "Please select a vehicle type", menuOptions, 40);
        do{
            // Show menu and get user choice
            string vin = InputHelpers.GetInputAsString("What is the vin?", false);
            int year = InputHelpers.GetInputAsInt("What year is your car?", 1900, System.DateTime.Now.Year +1, false);
            string make = InputHelpers.GetInputAsString("What is the make?", false);
            string model = InputHelpers.GetInputAsString("What is the model?", false);
            double mileage = InputHelpers.GetInputAsDouble("What is the mileage?", 0, 1000000, false);
            bool isAutomatic = InputHelpers.GetInputAsBool("Is this automatic car?", false);

            int choice = InputHelpers.GetInputAsInt(menuText, confirm: true, min: 1, max: menuOptions.Length);
            switch (choice)
            {
                case 1:
                    //compose a new car:
                    bool isConvertible = InputHelpers.GetInputAsBool("Is this convertible?", false);
                    // BodyType bodyType
                    var bt = GetBodyType();

                    Car car2 = new Car(vin, year, make, model, mileage, isAutomatic, isConvertible, bt);
                    newVehicle = car2;
                    break;
                case 2:
                    //Compose a new truck
                    double bedLength = InputHelpers.GetInputAsDouble("Input the bed length of the truck");
                    double payloadCapacity = InputHelpers.GetInputAsDouble("What is the payload capacity?");
                    Truck newTruck = new Truck(vin, year, make, model, mileage, isAutomatic, bedLength,payloadCapacity);
                    newVehicle = newTruck;
                    break;
                default:
                    throw new InvalidOperationException("No such vehicle type or bad input");
            }

            confirmation = InputHelpers.GetInputAsBool($"You are about to add the following vehicle:" + 
                                                $"\n {newVehicle}");

        } while(!confirmation);
        return newVehicle;
    }
    public void SaveVehiclesToFile()
    {
        if (allVehicles == null || allVehicles.Length == 0 || VehicleCount == 0)
        {
            allVehicles = DefaultVehicles.ToArray();  //allVehicles => Vehicle[] => Default Vehicles (count)
            VehicleCount = allVehicles.Length; //DefaultVehicles.Count();
        }
        string json = JsonSerializer.Serialize(allVehicles, new JsonSerializerOptions 
                                                    {WriteIndented = true});
        File.WriteAllText(Path, json);
    }

    public void LoadVehiclesFromFile()
    {
        string vehicleJson = File.ReadAllText(Path);
        /*
        [
            {
                Year: 2000,
                Make: "Ford"
            },
            {
                Year: 2000,
                Make: "Ford"
            },
            {
                Year: 2000,
                Make: "Ford"
            },
        ]
        */

        var tempVehicles = JsonSerializer.Deserialize<Vehicle[]>(vehicleJson);
        if (tempVehicles == null || tempVehicles.Length == 0)
        {
            tempVehicles = DefaultVehicles.ToArray();
        }
        allVehicles = tempVehicles;
        VehicleCount = tempVehicles.Length;
    }

    public int FindVehicle(string prompt)
    {
        if (VehicleCount <= 0)
        {
            Console.WriteLine("No vehicles in the lot");
            return -1;
        }

        string input= InputHelpers.GetInputAsString(prompt,true);
        Debug.WriteLine($"Looking for vehicle with VIN: {input}");
        //input = "235235322"
        //input = "1GC2342356"
    
        for(int i = 0; i < VehicleCount; i++)
        {
            //how do I: Find the vehicle in allVehicles[] that has the matching VIN?
            //or find out we don't have that car on the lot?
            var nextCar = allVehicles[i];

            //how do I compare the next car to see if the VIN for the next car matches the vin we are looking for:
            //input == the vin they are looking for
            //nextCar => has a property called VIN
            //how do I know if they are the same?
            var currentCarVIN = nextCar.VIN;

            Debug.WriteLine($"{currentCarVIN} == {input} | {currentCarVIN == input}");
            //compare the two strings to see if they are equal:
            if(currentCarVIN.Equals(input, StringComparison.OrdinalIgnoreCase))
            {
                // Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Vehicle Details", nextCar.ToString()));
                return i;
            }

            Debug.WriteLine($"Next Car: {nextCar}");
        }
        
        Console.WriteLine ($"Vehicle Not found with vin {input}");    
        return -1;
    }
    public void ShowVehicle()
    {
        //get information: VIN Number
        //reusing the search logic
        int index = FindVehicle("Please enter the VIN# for the vehicle you would like to see");  //-1 || >=0

        if (index <= -1 || index >= allVehicles.Length)
        {
            return;  //gest out of the method early
        }
        // else
        // {
            //if index is > allVehicles.length then we have a problem
            //returns the integer index of the matching vehicle in the allVehicles array
        Vehicle found = allVehicles[index];
        Console.WriteLine("We found the vehicle you were searching for."); 
        Console.WriteLine(
        OutputHelpers.BoxedMessageWithTitle("Vehicle Details", found.ToString()));
        //}

        // if (index >= 0 && index < allVehicles.Length)
        // {
        //     Vehicle found = allVehicles[index];
        //     Console.WriteLine("We found the vehicle you were searching for."); 
        //     //display the vehicle to the user
        // }
        // else
        // {
        //     //nothing to do, no match that's valid
        //     return;
        // }
        
    }
    public void RemoveVehicle()
    {
        var index = FindVehicle("Please enter the VIN# for the vehicle you would like to remove");

        Vehicle toRemove = allVehicles[index];


        //shift all cars to the left 
        for(int i = index; i<VehicleCount-1; i++)
        {
            //Set value of current index to the value of next index
            //temp save then overwrite
            
            allVehicles[i] = allVehicles[i+1];
        }
        VehicleCount--;
        Console.WriteLine($"Hoozah! Your vehicle VIN: {toRemove.VIN} has been removed... -__- Or Has It...");
    }

    public void EditVehicle()
    {
        int index = FindVehicle("Please enter the VIN# for the vehicle you would like to edit");  //-1 || >=0

        if (index <= -1 || index >= allVehicles.Length)
        {
            return;  //gest out of the method early
        }

        Vehicle toEdit = allVehicles[index];

        toEdit.VIN = GetEditValue("VIN", toEdit.VIN);

        string newYearString = GetEditValue("Year", toEdit.Year.ToString());
        int newYear;
        bool success = int.TryParse(newYearString, out newYear);
        if (success)
        {
            if (newYear >= 1900 && newYear <= DateTime.Now.Year + 1)
            {
                toEdit.Year = newYear;
            }
        }


        toEdit.Make = GetEditValue("Make", toEdit.Make);
        toEdit.Model = GetEditValue("Model", toEdit.Model);

        string newMileageString = GetEditValue("Mileage", toEdit.Mileage.ToString());
        double newMileage;
        success = double.TryParse(newMileageString, out newMileage);
        if (success)
        {
            if (newMileage >= 0 && newMileage <= 99999999.0)
            {
                toEdit.Mileage = newMileage;
            }
        }
    
        toEdit.IsAutomatic = InputHelpers.GetInputAsBool("Is the car automatic?");
    }

    private string GetEditValue(string fieldName, string currentValue)
    {
        string newValue = InputHelpers.GetInputAsString($"Enter New {fieldName} or press Enter to keep {currentValue}");
        if (!string.IsNullOrWhiteSpace(newValue))
        {
            return newValue;
        }
        return currentValue;
    }
}
