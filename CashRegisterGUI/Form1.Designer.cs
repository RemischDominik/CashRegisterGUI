namespace CashRegisterGUI
{
    partial class FrmCashRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            numupdown = new NumericUpDown();
            lstTetelek = new ListBox();
            txtboxFizetet = new TextBox();
            lblTetelekSzama = new Label();
            lblFizetet = new Label();
            lblAVisszajaro = new Label();
            lblVissza = new Label();
            btnPay = new Button();
            txboxTermek = new TextBox();
            btnHozzaadas = new Button();
            btnExit = new Button();
            lblVegossz = new Label();
            label7 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)numupdown).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 23);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 0;
            label1.Text = "Termék neve:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 61);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 0;
            label2.Text = "Egységár (Ft)";
            // 
            // numupdown
            // 
            numupdown.Location = new Point(116, 59);
            numupdown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numupdown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numupdown.Name = "numupdown";
            numupdown.Size = new Size(80, 23);
            numupdown.TabIndex = 2;
            numupdown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lstTetelek
            // 
            lstTetelek.FormattingEnabled = true;
            lstTetelek.Location = new Point(26, 95);
            lstTetelek.Name = "lstTetelek";
            lstTetelek.Size = new Size(307, 124);
            lstTetelek.TabIndex = 3;
            // 
            // txtboxFizetet
            // 
            txtboxFizetet.Location = new Point(157, 297);
            txtboxFizetet.Name = "txtboxFizetet";
            txtboxFizetet.Size = new Size(88, 23);
            txtboxFizetet.TabIndex = 4;
            // 
            // lblTetelekSzama
            // 
            lblTetelekSzama.AutoSize = true;
            lblTetelekSzama.Location = new Point(61, 250);
            lblTetelekSzama.Name = "lblTetelekSzama";
            lblTetelekSzama.Size = new Size(92, 15);
            lblTetelekSzama.TabIndex = 5;
            lblTetelekSzama.Text = "Tételek száma: 0";
            // 
            // lblFizetet
            // 
            lblFizetet.AutoSize = true;
            lblFizetet.Location = new Point(61, 305);
            lblFizetet.Name = "lblFizetet";
            lblFizetet.Size = new Size(69, 15);
            lblFizetet.TabIndex = 5;
            lblFizetet.Text = "Fizetett (Ft):";
            // 
            // lblAVisszajaro
            // 
            lblAVisszajaro.AutoSize = true;
            lblAVisszajaro.Location = new Point(65, 373);
            lblAVisszajaro.Name = "lblAVisszajaro";
            lblAVisszajaro.Size = new Size(69, 15);
            lblAVisszajaro.TabIndex = 5;
            lblAVisszajaro.Text = "Visszajáró: -";
            // 
            // lblVissza
            // 
            lblVissza.AutoSize = true;
            lblVissza.Location = new Point(359, 373);
            lblVissza.Name = "lblVissza";
            lblVissza.Size = new Size(57, 15);
            lblVissza.TabIndex = 5;
            lblVissza.Text = "visszajáró";
            // 
            // btnPay
            // 
            btnPay.Location = new Point(265, 292);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(68, 31);
            btnPay.TabIndex = 6;
            btnPay.Text = "Fizetés";
            btnPay.UseVisualStyleBackColor = true;
            // 
            // txboxTermek
            // 
            txboxTermek.Location = new Point(116, 23);
            txboxTermek.Name = "txboxTermek";
            txboxTermek.Size = new Size(217, 23);
            txboxTermek.TabIndex = 7;
            // 
            // btnHozzaadas
            // 
            btnHozzaadas.Location = new Point(246, 61);
            btnHozzaadas.Name = "btnHozzaadas";
            btnHozzaadas.Size = new Size(87, 20);
            btnHozzaadas.TabIndex = 8;
            btnHozzaadas.Text = "Hozzáadás";
            btnHozzaadas.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(246, 400);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(87, 20);
            btnExit.TabIndex = 8;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // lblVegossz
            // 
            lblVegossz.AutoSize = true;
            lblVegossz.Location = new Point(224, 250);
            lblVegossz.Name = "lblVegossz";
            lblVegossz.Size = new Size(80, 15);
            lblVegossz.TabIndex = 9;
            lblVegossz.Text = "Összesen: 0 Ft";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(359, 250);
            label7.Name = "label7";
            label7.Size = new Size(124, 15);
            label7.TabIndex = 10;
            label7.Text = "darabszám, végösszeg";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(378, 113);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 11;
            label3.Text = "tételek listája";
            // 
            // FrmCashRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(490, 432);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(lblVegossz);
            Controls.Add(btnExit);
            Controls.Add(btnHozzaadas);
            Controls.Add(txboxTermek);
            Controls.Add(btnPay);
            Controls.Add(lblVissza);
            Controls.Add(lblAVisszajaro);
            Controls.Add(lblFizetet);
            Controls.Add(lblTetelekSzama);
            Controls.Add(txtboxFizetet);
            Controls.Add(lstTetelek);
            Controls.Add(numupdown);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmCashRegister";
            Text = "Sarokbolt-pénztár";
            ((System.ComponentModel.ISupportInitialize)numupdown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private NumericUpDown numupdown;
        private ListBox lstTetelek;
        private TextBox txtboxFizetet;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblTetelekSzama;
        private Label lblFizetet;
        private Label lblAVisszajaro;
        private Label lblVissza;
        private Button button1;
        private Button btnPay;
        private TextBox txboxTermek;
        private Button btnHozzaadas;
        private Button btnExit;
        private Label lblVegossz;
        private Label label7;
    }
}
