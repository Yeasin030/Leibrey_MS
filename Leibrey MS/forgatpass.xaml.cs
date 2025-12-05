namespace Leibrey_MS;

public partial class forgatpass : ContentPage
{
	public forgatpass()
	{
		InitializeComponent();
	}
    private async void OnForgatpass(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }

}