namespace Calculadora;
using System.Data;
public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
	}


void Igual_Clicked(object sender, EventArgs e)
{
    try
    {
        var dt = new DataTable();
        var resultado = dt.Compute(Pantalla.Text, "");
        Pantalla.Text = resultado.ToString();
    }
    catch (Exception ex)
    {
        Pantalla.Text = "Error";
    }
}


	void Limpiar_Clicked(object sender, EventArgs e)
	{
			Pantalla.Text = "0";
	}

	void Division_Clicked(object sender, EventArgs e)
	{
			Pantalla.Text += "/";
	}

	void Multiplicacion_Clicked(object sender, EventArgs e)
	{
		Pantalla.Text += "*";
	}
	void Suma_Clicked(object sender, EventArgs e)
	{
		Pantalla.Text += "+";
	}

	void Resta_Clicked(object sender, EventArgs e)
	{
		Pantalla.Text += "-";
	}
		
		void Numero_Clicked(object sender, EventArgs e)
{
    Button boton = (Button)sender;
    string numero = boton.Text;

    if (Pantalla.Text == "0")
        Pantalla.Text = numero;
    else
        Pantalla.Text += numero;
}

	
}

