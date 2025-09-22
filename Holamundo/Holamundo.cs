using System;
using System.Windows.Forms;

namespace HolaMundo
{
    public partial class FormHolaMundo : Form
    {
        private Label labelHola;
        private Button buttonMostrar;

        public FormHolaMundo()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.labelHola = new Label();
            this.buttonMostrar = new Button();
            this.SuspendLayout();

            // 
            // labelHola
            // 
            this.labelHola.AutoSize = true;
            this.labelHola.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.labelHola.ForeColor = System.Drawing.Color.Blue;
            this.labelHola.Location = new System.Drawing.Point(80, 50);
            this.labelHola.Name = "labelHola";
            this.labelHola.Size = new System.Drawing.Size(0, 26);
            this.labelHola.TabIndex = 0;

            // 
            // buttonMostrar
            // 
            this.buttonMostrar.BackColor = System.Drawing.Color.LightBlue;
            this.buttonMostrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.buttonMostrar.Location = new System.Drawing.Point(100, 120);
            this.buttonMostrar.Name = "buttonMostrar";
            this.buttonMostrar.Size = new System.Drawing.Size(150, 40);
            this.buttonMostrar.TabIndex = 1;
            this.buttonMostrar.Text = "Mostrar Mensaje";
            this.buttonMostrar.UseVisualStyleBackColor = false;
            this.buttonMostrar.Click += new System.EventHandler(this.buttonMostrar_Click);

            // 
            // FormHolaMundo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(350, 200);
            this.Controls.Add(this.buttonMostrar);
            this.Controls.Add(this.labelHola);
            this.Name = "FormHolaMundo";
            this.Text = "Hola Mundo - Windows Forms";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void buttonMostrar_Click(object sender, EventArgs e)
        {
            labelHola.Text = "¡Hola Mundo!";
            MessageBox.Show("¡Bienvenido a Windows Forms con C#!", "Saludo", 
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Application.Run(new FormHolaMundo());
        }
    }
}