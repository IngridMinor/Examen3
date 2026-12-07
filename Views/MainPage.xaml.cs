using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
	void metodoSaludar(object sender, EventArgs e)
	{
		if(string.IsNullOrWhiteSpace(NameEntry.Text))
		{
			resultado.Text = "Escribe tu nombre";
		
		}else
		{
		resultado.Text = "Hola, " + NameEntry.Text;
		}
	}
}
