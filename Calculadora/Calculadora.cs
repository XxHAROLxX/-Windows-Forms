using System;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class FormCalculadora : Form
    {
        private TextBox textBoxDisplay;
        private Button[] numberButtons = new Button[10];
        private Button[] operatorButtons = new Button[5];
        private Button buttonEquals, buttonClear, buttonDelete;
        
        private double resultado = 0;
        private string operacion = "";
        private bool operacionRealizada = false;

        public FormCalculadora()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Display
            textBoxDisplay = new TextBox();
            textBoxDisplay.Location = new System.Drawing.Point(20, 20);
            textBoxDisplay.Size = new System.Drawing.Size(250, 30);
            textBoxDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            textBoxDisplay.TextAlign = HorizontalAlignment.Right;
            textBoxDisplay.ReadOnly = true;
            textBoxDisplay.Text = "0";
            this.Controls.Add(textBoxDisplay);

            // Botones de números
            for (int i = 0; i < 10; i++)
            {
                numberButtons[i] = new Button();
                numberButtons[i].Size = new System.Drawing.Size(50, 50);
                numberButtons[i].Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
                numberButtons[i].Text = i.ToString();
                numberButtons[i].BackColor = System.Drawing.Color.LightBlue;
                numberButtons[i].Click += NumberButton_Click;
            }

            // Posicionar números
            numberButtons[7].Location = new System.Drawing.Point(20, 70);
            numberButtons[8].Location = new System.Drawing.Point(80, 70);
            numberButtons[9].Location = new System.Drawing.Point(140, 70);

            numberButtons[4].Location = new System.Drawing.Point(20, 130);
            numberButtons[5].Location = new System.Drawing.Point(80, 130);
            numberButtons[6].Location = new System.Drawing.Point(140, 130);

            numberButtons[1].Location = new System.Drawing.Point(20, 190);
            numberButtons[2].Location = new System.Drawing.Point(80, 190);
            numberButtons[3].Location = new System.Drawing.Point(140, 190);

            numberButtons[0].Location = new System.Drawing.Point(20, 250);
            numberButtons[0].Size = new System.Drawing.Size(110, 50); // Hacer el 0 más ancho

            // Botones de operadores
            string[] ops = { "+", "-", "*", "/", "." };
            for (int i = 0; i < 5; i++)
            {
                operatorButtons[i] = new Button();
                operatorButtons[i].Size = new System.Drawing.Size(50, 50);
                operatorButtons[i].Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
                operatorButtons[i].Text = ops[i];
                operatorButtons[i].BackColor = System.Drawing.Color.Orange;
                operatorButtons[i].Click += OperatorButton_Click;
            }

            // Posicionar operadores
            operatorButtons[0].Location = new System.Drawing.Point(200, 70);  // +
            operatorButtons[1].Location = new System.Drawing.Point(200, 130); // -
            operatorButtons[2].Location = new System.Drawing.Point(200, 190); // *
            operatorButtons[3].Location = new System.Drawing.Point(200, 250); // /
            operatorButtons[4].Location = new System.Drawing.Point(140, 250); // .

            // Botón igual
            buttonEquals = new Button();
            buttonEquals.Location = new System.Drawing.Point(260, 190);
            buttonEquals.Size = new System.Drawing.Size(50, 110);
            buttonEquals.Text = "=";
            buttonEquals.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            buttonEquals.BackColor = System.Drawing.Color.LightGreen;
            buttonEquals.Click += ButtonEquals_Click;

            // Botón limpiar
            buttonClear = new Button();
            buttonClear.Location = new System.Drawing.Point(260, 70);
            buttonClear.Size = new System.Drawing.Size(50, 50);
            buttonClear.Text = "C";
            buttonClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            buttonClear.BackColor = System.Drawing.Color.Red;
            buttonClear.ForeColor = System.Drawing.Color.White;
            buttonClear.Click += ButtonClear_Click;

            // Botón borrar
            buttonDelete = new Button();
            buttonDelete.Location = new System.Drawing.Point(260, 130);
            buttonDelete.Size = new System.Drawing.Size(50, 50);
            buttonDelete.Text = "⌫";
            buttonDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            buttonDelete.BackColor = System.Drawing.Color.Yellow;
            buttonDelete.Click += ButtonDelete_Click;

            // Agregar todos los controles
            foreach (Button btn in numberButtons)
            {
                this.Controls.Add(btn);
            }
            
            foreach (Button btn in operatorButtons)
            {
                this.Controls.Add(btn);
            }

            this.Controls.Add(buttonEquals);
            this.Controls.Add(buttonClear);
            this.Controls.Add(buttonDelete);

            // Configuración del formulario
            this.Size = new System.Drawing.Size(360, 360);
            this.Text = "Calculadora";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.LightGray;

            this.ResumeLayout();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            
            if (textBoxDisplay.Text == "0" || operacionRealizada)
            {
                textBoxDisplay.Text = "";
                operacionRealizada = false;
            }

            textBoxDisplay.Text += btn.Text;
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Text == ".")
            {
                if (!textBoxDisplay.Text.Contains("."))
                {
                    textBoxDisplay.Text += ".";
                }
                return;
            }

            if (resultado != 0 && !operacionRealizada)
            {
                buttonEquals.PerformClick();
            }
            else
            {
                resultado = double.Parse(textBoxDisplay.Text);
            }

            operacion = btn.Text;
            operacionRealizada = true;
        }

        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            double segundoNumero = double.Parse(textBoxDisplay.Text);
            
            try
            {
                switch (operacion)
                {
                    case "+":
                        textBoxDisplay.Text = (resultado + segundoNumero).ToString();
                        break;
                    case "-":
                        textBoxDisplay.Text = (resultado - segundoNumero).ToString();
                        break;
                    case "*":
                        textBoxDisplay.Text = (resultado * segundoNumero).ToString();
                        break;
                    case "/":
                        if (segundoNumero != 0)
                            textBoxDisplay.Text = (resultado / segundoNumero).ToString();
                        else
                            MessageBox.Show("No se puede dividir por cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }

                resultado = double.Parse(textBoxDisplay.Text);
                operacionRealizada = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el cálculo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ButtonClear_Click(sender, e);
            }
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = "0";
            resultado = 0;
            operacion = "";
            operacionRealizada = false;
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (textBoxDisplay.Text.Length > 1)
            {
                textBoxDisplay.Text = textBoxDisplay.Text.Substring(0, textBoxDisplay.Text.Length - 1);
            }
            else
            {
                textBoxDisplay.Text = "0";
            }
        }
    }

    // Program.cs
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormCalculadora());
        }
    }
}