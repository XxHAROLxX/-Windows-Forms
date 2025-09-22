using System;
using System.Windows.Forms;

namespace MostrarNombre
{
    public partial class FormMostrarNombre : Form
    {
        private Label labelInstruccion;
        private TextBox textBoxNombre;
        private Button buttonMostrar;
        private Label labelSaludo;
        private Button buttonLimpiar;

        public FormMostrarNombre()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.labelInstruccion = new Label();
            this.textBoxNombre = new TextBox();
            this.buttonMostrar = new Button();
            this.labelSaludo = new Label();
            this.buttonLimpiar = new Button();
            this.SuspendLayout();

            // 
            // labelInstruccion
            // 
            this.labelInstruccion.AutoSize = true;
            this.labelInstruccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelInstruccion.Location = new System.Drawing.Point(50, 30);
            this.labelInstruccion.Name = "labelInstruccion";
            this.labelInstruccion.Size = new System.Drawing.Size(200, 20);
            this.labelInstruccion.TabIndex = 0;
            this.labelInstruccion.Text = "Ingresa tu nombre:";

            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBoxNombre.Location = new System.Drawing.Point(50, 60);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(250, 26);
            this.textBoxNombre.TabIndex = 1;
            this.textBoxNombre.KeyPress += new KeyPressEventHandler(this.textBoxNombre_KeyPress);

            // 
            // buttonMostrar
            // 
            this.buttonMostrar.BackColor = System.Drawing.Color.LightGreen;
            this.buttonMostrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonMostrar.Location = new System.Drawing.Point(50, 100);
            this.buttonMostrar.Name = "buttonMostrar";
            this.buttonMostrar.Size = new System.Drawing.Size(100, 35);
            this.buttonMostrar.TabIndex = 2;
            this.buttonMostrar.Text = "Mostrar";
            this.buttonMostrar.UseVisualStyleBackColor = false;
            this.buttonMostrar.Click += new System.EventHandler(this.buttonMostrar_Click);

            // 
            // buttonLimpiar
            // 
            this.buttonLimpiar.BackColor = System.Drawing.Color.LightCoral;
            this.buttonLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonLimpiar.Location = new System.Drawing.Point(200, 100);
            this.buttonLimpiar.Name = "buttonLimpiar";
            this.buttonLimpiar.Size = new System.Drawing.Size(100, 35);
            this.buttonLimpiar.TabIndex = 3;
            this.buttonLimpiar.Text = "Limpiar";
            this.buttonLimpiar.UseVisualStyleBackColor = false;
            this.buttonLimpiar.Click += new System.EventHandler(this.buttonLimpiar_Click);

            // 
            // labelSaludo
            // 
            this.labelSaludo.AutoSize = true;
            this.labelSaludo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.labelSaludo.ForeColor = System.Drawing.Color.DarkBlue;
            this.labelSaludo.Location = new System.Drawing.Point(50, 160);
            this.labelSaludo.Name = "labelSaludo";
            this.labelSaludo.Size = new System.Drawing.Size(0, 24);
            this.labelSaludo.TabIndex = 4;

            // 
            // FormMostrarNombre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(400, 220);
            this.Controls.Add(this.labelSaludo);
            this.Controls.Add(this.buttonLimpiar);
            this.Controls.Add(this.buttonMostrar);
            this.Controls.Add(this.textBoxNombre);
            this.Controls.Add(this.labelInstruccion);
            this.Name = "FormMostrarNombre";
            this.Text = "Mostrar Nombre - Aplicación";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void buttonMostrar_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text.Trim();
            
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Por favor, ingresa tu nombre.", "Campo vacío", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNombre.Focus();
            }
            else
            {
                labelSaludo.Text = $"¡Hola {nombre}! Bienvenido/a.";
                MessageBox.Show($"¡Hola {nombre}!\n¡Es un gusto conocerte!", "Saludo personalizado", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonLimpiar_Click(object sender, EventArgs e)
        {
            textBoxNombre.Clear();
            labelSaludo.Text = "";
            textBoxNombre.Focus();
        }

        private void textBoxNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir Enter para ejecutar el botón Mostrar
            if (e.KeyChar == (char)Keys.Enter)
            {
                buttonMostrar_Click(sender, e);
                e.Handled = true;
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
            Application.Run(new FormMostrarNombre());
        }
    }
}