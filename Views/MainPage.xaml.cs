using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
	void OnOrdenar(object sender, EventArgs e)
	{
		string tamano = "Mediana";
		int total = 120;

		if(rbdChica.IsChecked)
		{
			tamano = "Chica";
			total = 80;
		}
		else if(rbdMediana.IsChecked)
		{
			tamano = "Mediana";
			total = 120;
		}
		else if(rbdGrande.IsChecked)
		{
			tamano = "Grande";
			total = 150;
		}

		var extras = new List<string>();
		if(chkJamon.IsChecked) extras.Add("Jamón");
		if(chkPepperoni.IsChecked) extras.Add("Pepperoni");
		if(chkChampinones.IsChecked) extras.Add("Champiñones");
		if(chkPina.IsChecked) extras.Add("Piña");
		if(chkQueso.IsChecked) extras.Add("Extra Queso");
		if(chkSalchicha.IsChecked) extras.Add("Salchicha");

		total+= extras.Count * 10;
		if(pckEntrega.SelectedIndex==1) total+=30;
		lblResumen.Text = $"Orden: {tamano} con {string.Join(", ", extras)}. Total: ${total}. Entrega: {pckEntrega.SelectedItem}. Nombre del cliente: {txtNombre.Text}";
	}

}
