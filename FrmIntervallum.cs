namespace WFA25092201;

public partial class FrmIntervallum : Form
{
    public FrmIntervallum()
    {
        InitializeComponent();
        btnMegallapit.Click += BtnMegallapit_Click;
    }

    private void BtnMegallapit_Click(object? sender, EventArgs e)
    {
        if (!MegfeleloInput(txtAlsoHatar.Text)
            || !MegfeleloInput(txtFelsoHatar.Text)
            || ! MegfeleloInput(txtMegadottSzam.Text))
        {
            MessageBox.Show("hibás input!");
            return;
        }

        if (int.Parse(txtAlsoHatar.Text) 
            <= int.Parse(txtMegadottSzam.Text)
            && int.Parse(txtMegadottSzam.Text)
            <= int.Parse(txtFelsoHatar.Text))
        {
            lblSzoveg.Text = "a megadott szám intervallumon belül van";
        }
        else
        {
            lblSzoveg.Text = "a megadott szám az intervallumon kívül esik";
        }
    }

    private bool MegfeleloInput(string szoveg) 
        => int.TryParse(szoveg, out int _);
}
