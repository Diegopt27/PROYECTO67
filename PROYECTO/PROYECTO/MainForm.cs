/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC40
 * Fecha: 01/12/2026
 * Hora: 07:36 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Label2Click(object sender, EventArgs e)
		{
			
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			string usuarioCorrecto = "admin";
			string contraseñaCorrecta = "1234";

			if (txtUsuario.Text == usuarioCorrecto && txtContraseña.Text == contraseñaCorrecta)
			{
				MessageBox.Show("¡Acceso concedido! Bienvenido.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
		
			}
			else
			{
				MessageBox.Show("Usuario o contraseña incorrectos.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtContraseña.Clear(); 
				txtUsuario.Focus();				
			}
		Form1 programa1 = new Form1();
			this.Hide();
			programa1.ShowDialog();
			this.Show();			
		}
	}
}
