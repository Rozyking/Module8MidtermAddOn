using System.Text.Json;
using NLog;
using System.Reflection;
using System.Numerics;

string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();


// deserialize json from file into list
string fileName = "sf2.json";

List<SF2> characters = [];

// check if file exists
if (File.Exists(fileName))
{
    characters = JsonSerializer.Deserialize<List<SF2>>(File.ReadAllText(fileName))!;
}

do
{
    // display choices to user
    Console.WriteLine("1) Display Characters");
    Console.WriteLine("2) Add Character");
    Console.WriteLine("3) Remove Character");
    Console.WriteLine("4) Edit Character");
    Console.WriteLine("Enter to quit");

    // input selection
    string? choice = Console.ReadLine();
    logger.Info("User choice: {Choice}", choice);

    if (choice == "1")
    {
        // Display Characters
        foreach (var c in characters)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "2")
    {
        // Add Character
        // Generate unique Id
        SF2 character = new()
        {
            Id = characters.Count == 0 ? 1 : characters.Max(c => c.Id) + 1
        };

        InputCharacter(character);

        // Add Character
        characters.Add(character);
        File.WriteAllText(fileName, JsonSerializer.Serialize(characters));
        logger.Info($"Character added: {character.Name}");
    }
    else if (choice == "3")
    {
        // Remove Character
        Console.WriteLine("Enter the Id of the character to remove:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            SF2? character = characters.FirstOrDefault(c => c.Id == Id);
            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                characters.Remove(character);
                // serialize list into json file
                File.WriteAllText(fileName, JsonSerializer.Serialize(characters));
                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "4")
    {
        // Search for Character
        Console.WriteLine("Enter the Id of the character to find:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            SF2? character = characters.FirstOrDefault(c => c.Id == Id);
            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                int searchId = characters.FindIndex(x => x.Id == Id);

                Console.WriteLine($"Character with Id {searchId + 1} found!\n");
                Console.WriteLine(character.Display());

                Console.WriteLine("\nEnter new information to edit character");
                InputCharacter(character);

                //Serialize data to file
                File.WriteAllText(fileName, JsonSerializer.Serialize(characters));
                logger.Info($"Character edited: {character.Name}");

            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }
    else
    {
        logger.Info("Invalid choice");
    }
} while (true);





static void InputCharacter(Character character)
{
    Type type = character.GetType();
    PropertyInfo[] properties = type.GetProperties();
    var props = properties.Where(p => p.Name != "Id");
    foreach (PropertyInfo prop in props)
    {
        if (prop.PropertyType == typeof(string))
        {
            Console.WriteLine($"Enter {prop.Name}:");
            prop.SetValue(character, Console.ReadLine());
        }
        else if (prop.PropertyType == typeof(List<string>))
        {
            List<string> list = [];
            do
            {
                Console.WriteLine($"Enter {prop.Name} or (enter) to quit:");
                string response = Console.ReadLine()!;
                if (string.IsNullOrEmpty(response))
                {
                    break;
                }
                list.Add(response);
            } while (true);
            prop.SetValue(character, list);
        }
    }
}