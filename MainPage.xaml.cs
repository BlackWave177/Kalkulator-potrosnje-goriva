
namespace Kalkulator_potrosnje_goriva;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        RezultatLabel.Text = "POTROŠENO GORIVO\nL";
    }

    private void Izracunaj_Clicked(object sender, EventArgs e)
    {
        if (double.TryParse(UdaljenostEntry.Text, out double km) &&
            double.TryParse(PotrosnjaEntry.Text, out double potrosnja))
        {
            double rezultat = km * potrosnja / 100;

            RezultatLabel.Text = "POTROŠENO GORIVO\n" +
                                 rezultat.ToString("0.00") + " L";
        }
        else
        {
            DisplayAlert("Greška", "Unesite ispravne podatke!", "OK");
        }
    }

    private void Obrisi_Clicked(object sender, EventArgs e)
    {
        UdaljenostEntry.Text = "";
        PotrosnjaEntry.Text = "";
        RezultatLabel.Text = "POTROŠENO GORIVO\nL";
    }
}
