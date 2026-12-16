namespace CashRegisterGUI
{
    public partial class FrmCashRegister : Form
    {
        public FrmCashRegister()
        {
            InitializeComponent();
            btnExit.Click += BtnExit_Click;
            btnHozzaadas.Click += BtnHozzaadas_Click;
            btnPay.Click += BtnPay_Click;
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lstTetelek.Text))
            {
                MessageBox.Show(
                    caption: "Mit akarsz ki fizetni more?",
                    text: "Vegyél valamit!",
                    buttons: MessageBoxButtons.OK,
                    icon: MessageBoxIcon.Error
                    );
                lstTetelek.Focus();
                return;
            }
            
            ;
        }

        private int osszeg = 0;
        private int vegosszeg = 0;


        private void BtnHozzaadas_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txboxTermek.Text))
            {
                MessageBox.Show(
                caption: "Hiba",
                text: "Add meg a termék nevét",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error
                    );
                txboxTermek.Focus();
                return;
            }

            lstTetelek.Items.Add(txboxTermek.Text + " - " + numupdown.Value + " Ft");

            if (int.TryParse(numupdown.Text, out int tetelar))
            {
                osszeg += tetelar;
                lblVegossz.Text = ($"Összesen: {osszeg} Ft");
                txtboxFizetet.Clear();
                txtboxFizetet.Focus();
            }

            lblVegossz.Text = $"{vegosszeg} Ft";
            if (vegosszeg >= 10000)
            {
                lblVegossz.ForeColor = Color.Green;
            }
            else
            {
  
                lblVegossz.ForeColor = SystemColors.ControlText;
            }

        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
