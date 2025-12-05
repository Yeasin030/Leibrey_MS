namespace Leibrey_MS;

public partial class profile : ContentPage
{
	public profile()
	{
		InitializeComponent();
	}
    private async void Onback(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Dashbord());
    }
    private async void Onlogeout(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }
}