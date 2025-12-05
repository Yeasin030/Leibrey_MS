namespace Leibrey_MS;

public partial class deletbook : ContentPage
{
	public deletbook()
	{
		InitializeComponent();
	}
    private async void Ondeletepage(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Booklist());
    }
}