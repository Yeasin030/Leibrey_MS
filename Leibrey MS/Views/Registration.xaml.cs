
using Leibrey_MS.model;
using System.Text.Json;

namespace Leibrey_MS.Views;

public partial class Registration : ContentPage
{
	public Registration()
	{
		InitializeComponent();
	}
    private async void OnRegBtnClike(object? sender, EventArgs e)

    {
        if (string.IsNullOrWhiteSpace(Usernameentry.Text) ||
            string.IsNullOrWhiteSpace(Passwordentry.Text) ||
            string.IsNullOrWhiteSpace(Fullnameentry.Text) ||
            string.IsNullOrWhiteSpace(Emailenrty.Text))
        {
            await DisplayAlertAsync("Error", "Please enter all required fields.", "OK");
            return;
        }

        // creat a new account object
        var newUser = new ApplicationUser  
        {
            UserName = Usernameentry.Text,
            Password = Passwordentry.Text,
            Email = Emailenrty.Text,
            Name = Fullnameentry.Text,
            Id = FindLastIdInJsonLinesFile($"D:\\project\\Leibrey MS\\Leibrey MS\\DataBase"),
            CreatedAt = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt"),
            CreatedBy = 1,

        };
        // jeson convertion
        var jsonUser = System.Text.Json.JsonSerializer.Serialize(newUser);

        // make directory 
        var myDir = $"D:\\project\\Leibrey MS\\Leibrey MS\\DataBase";
        var filePath = Path.Combine(myDir, "users.json");

        // save file
        if (!Directory.Exists(myDir))
        {

            Directory.CreateDirectory(myDir);
            await File.WriteAllTextAsync(filePath, jsonUser + Environment.NewLine);
            

        }
        else {
             File.AppendAllText(filePath, jsonUser + Environment.NewLine);
        }
        
        




        await Navigation.PushAsync(new MainPage());
    }
    public static int FindLastIdInJsonLinesFile(string folderPath)
    {
        int maxId = 0;
        var filePath = Path.Combine(folderPath, "users.json");

        try
        {

            if (!Directory.Exists(folderPath))
            {
                maxId = 1;
                return maxId;

            }
            // 1. Use StreamReader to read the file line by line efficiently
            using (var reader = new StreamReader(filePath))
            {
                string line;
                // 2. Loop through every line until the end of the file
                while ((line = reader.ReadLine()) != null)
                {
                    // Skip empty or white-space lines
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    try
                    {
                        // 3. Parse the line as a single JSON object
                        using (JsonDocument document = JsonDocument.Parse(line))
                        {
                            JsonElement root = document.RootElement;

                            // 4. Try to get the "Id" property
                            if (root.TryGetProperty("Id", out JsonElement idElement))
                            {
                                // 5. Ensure it's a number and get its integer value
                                if (idElement.ValueKind == JsonValueKind.Number)
                                {
                                    int currentId = idElement.GetInt32();

                                    // 6. Update maxId if the current ID is larger
                                    maxId = currentId + 1;
                                }
                            }
                        }
                    }
                    catch (JsonException ex)
                    {
                        // Handle case where a specific line is not valid JSON
                        Console.WriteLine($"Skipping invalid JSON line: {line}. Error: {ex.Message}");
                    }
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Error: File not found at {filePath}");
            return -1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            return -1;
        }

        // 7. Return the highest ID found
        return maxId;
    }



}