namespace Leibrey_MS;

public partial class nots : ContentPage
{
	public nots()
	{
		InitializeComponent();
	}
    private async void Onback(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Dashbord());
    }
    private async void Onnots(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new bookupdat());
    }
}