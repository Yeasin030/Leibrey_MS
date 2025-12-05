namespace Leibrey_MS;

public partial class bookupdat : ContentPage
{
	public bookupdat()
	{
		InitializeComponent();
	}
    private async void Onback(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Dashbord());
    }
    private async void Ondelet(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new deletbook());
    }
    private async void Onedit(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new editbook());
    }

}