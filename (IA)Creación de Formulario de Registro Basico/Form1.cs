using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace _IA_Creación_de_Formulario_de_Registro_Basico
{
    public partial class Form1 : Form
    {
        private TextBox txtNombre, txtApellido, txtEmail, txtPassword, txtConfirmarPassword;
        private RadioButton rbMasculino, rbFemenino;
        private DateTimePicker dtpFechaNacimiento;
        private Button btnRegistrar, btnLimpiar;

        public Form1()
        {
            InitializeComponent();
            CrearControles();
        }

        private void CrearControles()
        {
            this.Text = "Formulario de Registro - IA";
            this.Size = new Size(450, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240); // Fondo suave

            Font labelFont = new Font("Arial", 10, FontStyle.Bold);
            Font textboxFont = new Font("Arial", 10);

            // Labels y TextBox
            Label lblTitulo = new Label()
            {
                Text = "Registro de Usuario",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = 400,
                Top = 20,
                Left = 20
            };
            this.Controls.Add(lblTitulo);

            int top = 70; // posición vertical inicial
            int leftLabel = 20;
            int leftTextBox = 150;
            int spacing = 50;

            // Nombre
            Label lblNombre = new Label() { Text = "Nombre:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            txtNombre = new TextBox() { Top = top, Left = leftTextBox, Width = 200, Font = textboxFont };
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);

            // Apellido
            top += spacing;
            Label lblApellido = new Label() { Text = "Apellido:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            txtApellido = new TextBox() { Top = top, Left = leftTextBox, Width = 200, Font = textboxFont };
            this.Controls.Add(lblApellido);
            this.Controls.Add(txtApellido);

            // Email
            top += spacing;
            Label lblEmail = new Label() { Text = "Email:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            txtEmail = new TextBox() { Top = top, Left = leftTextBox, Width = 200, Font = textboxFont };
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);

            // Password
            top += spacing;
            Label lblPassword = new Label() { Text = "Contraseña:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            txtPassword = new TextBox() { Top = top, Left = leftTextBox, Width = 200, Font = textboxFont, PasswordChar = '*' };
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);

            // Confirmar Password
            top += spacing;
            Label lblConfirmar = new Label() { Text = "Confirmar Contraseña:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            txtConfirmarPassword = new TextBox() { Top = top, Left = leftTextBox, Width = 200, Font = textboxFont, PasswordChar = '*' };
            this.Controls.Add(lblConfirmar);
            this.Controls.Add(txtConfirmarPassword);

            // Género
            top += spacing;
            Label lblGenero = new Label() { Text = "Género:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            rbMasculino = new RadioButton() { Text = "Masculino", Top = top, Left = leftTextBox, Font = textboxFont };
            rbFemenino = new RadioButton() { Text = "Femenino", Top = top, Left = leftTextBox + 100, Font = textboxFont };
            this.Controls.Add(lblGenero);
            this.Controls.Add(rbMasculino);
            this.Controls.Add(rbFemenino);

            // Fecha de nacimiento
            top += spacing;
            Label lblFecha = new Label() { Text = "Fecha Nacimiento:", Top = top, Left = leftLabel, Font = labelFont, AutoSize = true };
            dtpFechaNacimiento = new DateTimePicker() { Top = top, Left = leftTextBox, Width = 200 };
            this.Controls.Add(lblFecha);
            this.Controls.Add(dtpFechaNacimiento);

            // Botones
            top += spacing + 20;
            btnRegistrar = new Button()
            {
                Text = "Registrar",
                Top = top,
                Left = 50,
                Width = 120,
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnRegistrar.Click += btnRegistrar_Click;
            this.Controls.Add(btnRegistrar);

            btnLimpiar = new Button()
            {
                Text = "Limpiar",
                Top = top,
                Left = 200,
                Width = 120,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnLimpiar.Click += btnLimpiar_Click;
            this.Controls.Add(btnLimpiar);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmarPassword.Text;
            string genero = rbMasculino.Checked ? "Masculino" : (rbFemenino.Checked ? "Femenino" : "No especificado");
            DateTime fechaNacimiento = dtpFechaNacimiento.Value;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("⚠️ Todos los campos son obligatorios.");
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("El correo electrónico no es válido.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            MessageBox.Show($"✅ Registro exitoso!\n\nNombre: {nombre} {apellido}\nEmail: {email}\nGénero: {genero}\nFecha Nacimiento: {fechaNacimiento.ToShortDateString()}");

            LimpiarFormulario();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmarPassword.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
            dtpFechaNacimiento.Value = DateTime.Today;
        }
    }
}

