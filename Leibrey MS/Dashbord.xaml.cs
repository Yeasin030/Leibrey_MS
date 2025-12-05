using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Leibrey_MS;

public partial class Dashbord : ContentPage
{
	public Dashbord()
	{
		InitializeComponent();
	}
    private async void Onmorebook(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Booklist());
    }
    private async void Onmoremembers(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new member());
    }
    private async void Onmorenewspaper(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new nots());
    }
    private async void Onmoremagazin(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new magazin());
    }
    private async void Onaccount(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new profile());
    }
    private async void Onabout(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new about());
    }

}