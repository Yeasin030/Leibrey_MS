
using Leibrey_MS.model;
using System.Text.Json;
namespace Leibrey_MS;


public partial class addbook : ContentPage
{
    public addbook()
    {
        InitializeComponent();
    }
    private async void Onbookpage(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BookName.Text) ||
            string.IsNullOrWhiteSpace(WriterName.Text) ||
            string.IsNullOrWhiteSpace(Cetagury.Text) ||
            string.IsNullOrWhiteSpace(Tags.Text) || string.IsNullOrWhiteSpace(AuthorName.Text) ||
            string.IsNullOrWhiteSpace(BookPages.Text)) 
        {
            await DisplayAlertAsync("Error", "Please enter all required fields.", "OK");
            return;
        }
        await Navigation.PushAsync(new Booklist());
        // creat a new object of book class
       var newBook = new BookAdd
        {
           BookName = BookName.Text,
              WriteName = WriterName.Text,
                Cetagury = Cetagury.Text,
                Tags = Tags.Text,
                 BookPages = BookPages.Text,
                  Id = FindLastIdInJsonLinesFile($"D:\\project\\Leibrey MS\\Leibrey MS\\DataBase"),
                  CreatedAt = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt"),
                    CreatedBy = 1,


       };
        // jeson convertion
        var jsonBook = System.Text.Json.JsonSerializer.Serialize(newBook);
        // make directory 
        var myDir = $"D:\\project\\Leibrey MS\\Leibrey MS\\DataBase";
        var filePath = Path.Combine(myDir, "book.json");

        // save file
        if (!Directory.Exists(myDir))
        {

            Directory.CreateDirectory(myDir);
            await File.WriteAllTextAsync(filePath, jsonBook + Environment.NewLine);


        }
        else
        {
            File.AppendAllText(filePath, jsonBook + Environment.NewLine);
        }

        await Navigation.PushAsync(new Booklist());

    }
    public static int FindLastIdInJsonLinesFile(string folderPath)
    {
        int maxId = 0;
        var filePath = Path.Combine(folderPath, "book.json");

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
 /**   private async void OnPickImageClicked(object sender, EventArgs e)
    {
        var result = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "Pick an image",
            FileTypes = FilePickerFileType.Images
        });

        if (result != null)
        {
            using var stream = await result.OpenReadAsync();
            SelectedImage.Source = ImageSource.FromStream(() => stream);
        }
    }**/

}