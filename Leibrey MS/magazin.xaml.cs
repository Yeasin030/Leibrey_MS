namespace Leibrey_MS;

public partial class magazin : ContentPage
{
	public magazin()
	{
		InitializeComponent();
	}
    private async void Onback(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Dashbord());
    }
    private async void Onmagazin(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new bookupdat());
    }
}