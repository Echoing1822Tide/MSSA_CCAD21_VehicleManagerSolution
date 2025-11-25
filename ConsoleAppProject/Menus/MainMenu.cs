using System.Collections;
using ConsoleHelpers;
using VehicleModels;

namespace ConsoleAppProject.Menus;

public class MainMenu
{
    //private variables for various menus
    Vehicle[] allVehicles = new Vehicle[10];   //off by one ==> 0, nothing else
    int vehCount = 0;
    //TODO: Inject Menu Dependencies
    public MainMenu()
    {
    }

    public async Task ShowAsync()
    {
        bool shouldContinue = true;
        while (shouldContinue)
        {
            //Console.Clear();

            string[] menuOptions = GetMenuOptions();

            var menuText = MenuGenerator.GenerateMenu("Main Menu", "Please select an operation", menuOptions, 40);

            // Show menu and get user choice
            int choice = InputHelpers.GetInputAsInt(menuText, confirm: true, min: 1, max: menuOptions.Length);

            try
            {
                shouldContinue = await HandleMenuChoiceAsync(choice);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    //handle user choice
    private async Task<bool> HandleMenuChoiceAsync(int choice)
    {
        switch (choice)
        {
            //TODO: Switch this to use Vehicle methods
            //      - Add a Vehicle
            //      - List Vehicles
            //      - Get a single vehicle details
            //      - Update a vehicle
            //      - Remove a vehicle
            //      - Save Vehicles to file
            //      - Load Vehicles from file
            case 1:
                VehicleTest();
                break;
            case 2:
                CarAndTruckTesting();
                break;
            case 3:
                AddAVehicle();
                break;
            case 4:
                ShowVehicles();
                break;
            default:
                return false;
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        return true;
    }



    //get menu options
    private string[] GetMenuOptions()
    {
        return new string[] {
            "Vehicle Test",
            "Car and Truck Testing",
            "Add a vehicle",
            "Show Vehicles",
            "Exit"
        };
    }

    private void VehicleTest()
    {
        // Construct a vehicle and display it
        var myVehicle = new Vehicle(2022, "Ford", "Maverick", 20000, true);
        var myOtherVehicle = new Vehicle();

        myOtherVehicle.Year = 2018;
        myOtherVehicle.Make = "Chevy";
        myOtherVehicle.Model = "Camaro";
        myOtherVehicle.Mileage = 0.5;
        myOtherVehicle.IsAutomatic = false;




        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle",myVehicle.ToString()));
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle",myOtherVehicle.ToString()));
    }

    private void CarAndTruckTesting()
    {
        var car1 = new Car(2000, "Honda", "Civic", 1000, true, true, BodyType.Coupe);
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle", car1.ToString()));

        var truck1 = new Truck(2025, "Ford", "F150", 10, true, 8, 2000);
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle", truck1.ToString()));
    }

    private string[] GetCarOptions()   
    {
        return new string[] {
            "Car",
            "Truck"
        };
    }
    

    private void AddAVehicle()
    {
        bool confirmation = true;
        string[] menuOptions = GetCarOptions();
        Vehicle newVehicle = new Vehicle();
        var menuText = MenuGenerator.GenerateMenu("Car Selection Menu", "Please select a vehicle type", menuOptions, 40);
        do{
            // Show menu and get user choice
            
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

                    //TODO: make logic a new method for getting body type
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

                    Car car2 = new Car(year, make, model, mileage, isAutomatic, isConvertible, bt);
                    newVehicle = car2;
                    break;
                case 2:
                    //Compose a new truck
                    double bedLength = InputHelpers.GetInputAsDouble("Input the bed length of the truck");
                    double payloadCapacity = InputHelpers.GetInputAsDouble("What is the payload capacity?");
                    Truck newTruck = new Truck(year, make, model, mileage, isAutomatic, bedLength,payloadCapacity);
                    newVehicle = newTruck;
                    break;
                default:
                    throw new InvalidOperationException("No such vehicle type or bad input");
            }

            confirmation = InputHelpers.GetInputAsBool($"You are about to add the following vehicle:" + 
                                                $"\n {newVehicle}");

        } while(!confirmation);
        EnsureCapacity();
        allVehicles[vehCount++] = newVehicle;
        confirmation = InputHelpers.GetInputAsBool("Would you like to display all vehicles?");
        if (confirmation)
        {
           ShowVehicles(); 
        }
        //add the vehicle (car or truck or whatever) to the backing array
        //we need to be able to work with the vehicle here, regardless of type...
    }

    private void EnsureCapacity()
    {
        if(vehCount >= allVehicles.Length)
        {
            Vehicle[] tempArray = new Vehicle[2 * allVehicles.Length];
            for(int i = 0; i < allVehicles.Length; i++)
            {
                tempArray[i] = allVehicles[i];
            }
            allVehicles = tempArray;
        }
    }
    private void ShowVehicles()
    {
        //TODO: List all the vehicles
        Console.WriteLine(OutputHelpers.BoxedArrayWithTitle("All Vehicles", allVehicles));
    }





}
