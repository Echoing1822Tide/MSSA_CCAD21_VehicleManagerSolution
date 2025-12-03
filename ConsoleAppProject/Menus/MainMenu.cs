using System.Collections;
using ConsoleHelpers;
using VehicleModels;

namespace ConsoleAppProject.Menus;

public class MainMenu
{
    private Autolot ccad21Lot = new Autolot();
    //private variables for various menus
    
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
            case 1:
                VehicleTest();
                break;
            case 2:
                CarAndTruckTesting();
                break;
            case 3:
                ccad21Lot.AddAVehicle();
                break;
            case 4:
                ccad21Lot.ShowVehicles();
                break;
            case 5:
                ccad21Lot.SaveVehiclesToFile();
                break;
            case 6:
                ccad21Lot.LoadVehiclesFromFile();
                break; 
            case 7:
                //this should technically be private
                ccad21Lot.FindVehicle("Please enter the VIN# for the vehicle you would like to find");
                break;
            case 8:
                ccad21Lot.ShowVehicle();
                break;
            case 9:
                ccad21Lot.EditVehicle();
                break;
            case 10:
                ccad21Lot.RemoveVehicle();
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
            "Save Vehicles",
            "Load Vehicles",
            "Find Vehicles",
            "Show Vehicle",
            "Edit Vehicle",
            "Remove Vehicle",
            "Exit"
        };
    }

    private void VehicleTest()
    {
        // Construct a vehicle and display it
        var myVehicle = new Car("123456789",2022, "Ford", "Maverick", 20000, true, false, BodyType.Hatchback);
        var myOtherVehicle = new Car();

        myOtherVehicle.Year = 2018;
        myOtherVehicle.Make = "Chevy";
        myOtherVehicle.Model = "Camaro";
        myOtherVehicle.Mileage = 0.5;
        myOtherVehicle.IsAutomatic = false;
        myOtherVehicle.VIN = "223456789";

        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle",myVehicle.ToString()));
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle",myOtherVehicle.ToString()));
    }

    private void CarAndTruckTesting()
    {
        var car1 = new Car("33456789", 2000, "Honda", "Civic", 1000, true, true, BodyType.Coupe);
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle", car1.ToString()));

        var truck1 = new Truck("987654321", 2025, "Ford", "F150", 10, true, 8, 2000);
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Your Vehicle", truck1.ToString()));
    }
}
