using Leibrey_MS.Views;
using System;
using System.ComponentModel;
using System.Text.Json;



namespace Leibrey_MS
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCreatNew(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new Registration());
        }
        private async void Onlogin(object? sender, EventArgs e)
        {
            var myDir = $"D:\\project\\Leibrey MS\\Leibrey MS\\DataBase";
            var filePath = Path.Combine(myDir, "users.json");


            if (string.IsNullOrEmpty(Usernameentry.Text) || string.IsNullOrEmpty(Passwordentry.Text))
            {
                await DisplayAlertAsync("Error", "Please enter both username and password.", "OK");
                return;
            }

            if (!IsValidCredentials(filePath,Usernameentry.Text, Passwordentry.Text))
            {
                await DisplayAlertAsync("Error", "Invalid username or password.", "OK");
                return;
            }

            await Navigation.PushAsync(new Dashbord());
        }
        private async void OnForgat(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new forgatpass());

        }

    
        public static bool IsValidCredentials(string filePath, string username, string password)
        {
            // Simple validation for input parameters
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Error: Username and password cannot be empty.");
                return false;
            }

            try
            {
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

                                // Variables to hold the values from the JSON object
                                string fileUsername = null;
                                string filePassword = null;

                                // 4. Try to get the "UserName" property
                                if (root.TryGetProperty("UserName", out JsonElement userElement) && userElement.ValueKind == JsonValueKind.String)
                                {
                                    fileUsername = userElement.GetString();
                                }

                                // 5. Try to get the "Password" property
                                if (root.TryGetProperty("Password", out JsonElement passElement) && passElement.ValueKind == JsonValueKind.String)
                                {
                                    filePassword = passElement.GetString();
                                }

                                // 6. Check for a match
                                if (fileUsername == username && filePassword == password)
                                {
                                    // Found a match, stop processing and return true immediately
                                    return true;
                                }
                            }
                        }
                        catch (JsonException ex)
                        {
                            // Log issue if a specific line is not valid JSON, but continue trying other lines
                            Console.WriteLine($"Skipping invalid JSON line: {line}. Error: {ex.Message}");
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Error: File not found at {filePath}");
                // Return false if the data source isn't available
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                return false;
            }

            // 7. If the loop finishes without finding a match, return false
            return false;
        }
    }
}
