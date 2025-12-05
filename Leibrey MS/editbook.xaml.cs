namespace Leibrey_MS;

public partial class editbook : ContentPage
{
	public editbook()
	{
		InitializeComponent();
	}
    private async void Oneditpage(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new bookupdat());
    }
}