namespace TipCalculator;

public partial class MainPage : ContentPage
{
    public MainPage()
    { 
        InitializeComponent();
        
        
    }

    private void Tip15_OnClicked(object sender, EventArgs e)
    {
        double dblTip15, dblTotal, dblAmount;
        double.TryParse(txtAmount.Text, out dblAmount);
        dblTip15 = dblAmount * .15;
        dblTotal = dblAmount + dblTip15;
        lblTotal.Text = "15% Tip: " + dblTip15.ToString("C") + "| Total: " + dblTotal.ToString("C");

    }

    private void Tip20_OnClicked(object sender, EventArgs e)
    {
        double dblTip20, dblTotal, dblAmount;
        double.TryParse(txtAmount.Text, out dblAmount);
        dblTip20 = dblAmount * .20;
        dblTotal = dblAmount + dblTip20;
        lblTotal.Text = "15% Tip: " + dblTip20.ToString("C") + "| Total: " + dblTotal.ToString("C");

    }

    private void Tip25_OnClicked(object sender, EventArgs e)
    {
        double dblTip25, dblTotal, dblAmount;
        double.TryParse(txtAmount.Text, out dblAmount);
        dblTip25 = dblAmount * .25;
        dblTotal = dblAmount + dblTip25;
        lblTotal.Text = "15% Tip: " + dblTip25.ToString("C") + "| Total: " + dblTotal.ToString("C");
 
    }
}