namespace Leibrey_MS;

public partial class Booklist : ContentPage
{
	public Booklist()
	{
		InitializeComponent();
	}
    public async Task<string> ReadDataAsync()
    {
        string filePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "mydata.txt"
        );

        if (File.Exists(filePath))
            return await File.ReadAllTextAsync(filePath);

        return string.Empty;
    }
    private async void Onback(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Dashbord());
    }
    private async void Onbook(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new bookupdat());
    }
    private async void Onbookaddpage(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new addbook());
    }

}