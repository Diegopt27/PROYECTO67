/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC39
 * Fecha: 02/12/2026
 * Hora: 07:24 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		private Image imagenSeleccionada = null;
		public Form2()
		{
			InitializeComponent();
			ConfigurarTabla();
			ConectarEventos();
		}
		private void ConfigurarTabla()
		{
			dgvProductos.Columns.Add("Codigo", "Código");
			dgvProductos.Columns.Add("Nombre", "Nombre del Producto");
			dgvProductos.Columns.Add("Precio", "Precio");

			DataGridViewImageColumn colImagen = new DataGridViewImageColumn();
			colImagen.Name = "Imagen";
			colImagen.HeaderText = "Foto";
			colImagen.ImageLayout = DataGridViewImageCellLayout.Zoom;
			dgvProductos.Columns.Add(colImagen);

			dgvProductos.RowTemplate.Height = 60;
			dgvProductos.AllowUserToAddRows = false;
			dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		}


		private void ConectarEventos()
		{
			pbCocacola.Click += (s, e) => SeleccionarProducto("101", "Coca-Cola", "20", pbCocacola.Image);
			pbSabritas.Click += (s, e) => SeleccionarProducto("102", "Sabritas", "18", pbSabritas.Image);
			pbAgua.Click += (s, e) => SeleccionarProducto("103", "Agua Natural", "15", pbAgua.Image);
			pbCereal.Click += (s, e) => SeleccionarProducto("104", "Cereal", "55", pbCereal.Image);
			pbTortillas.Click += (s, e) => SeleccionarProducto("105", "Tortillas", "24", pbTortillas.Image);
			pbLeche.Click += (s, e) => SeleccionarProducto("106", "Leche", "28", pbLeche.Image);
			pbGalletas.Click += (s, e) => SeleccionarProducto("107", "Galletas", "19", pbGalletas.Image);
			pbMaruchan.Click += (s, e) => SeleccionarProducto("108", "Maruchan", "17", pbMaruchan.Image);
			pbJugo.Click += (s, e) => SeleccionarProducto("109", "Jugo", "16", pbJugo.Image);
			pbCerveza.Click += (s, e) => SeleccionarProducto("110", "Cerveza", "25", pbCerveza.Image);

			btnAgregar.Click += BtnAgregarClick;
			btnEliminar.Click += BtnEliminarClick;
		}
		private void SeleccionarProducto(string codigo, string nombre, string precio, Image foto)
		{
			txtCodigo.Text = codigo;
			txtNombre.Text = nombre;
			txtPrecio.Text = precio;
			imagenSeleccionada = foto;
		}
		private void BtnAgregarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtCodigo.Text) || 
			    string.IsNullOrWhiteSpace(txtNombre.Text) || 
			    string.IsNullOrWhiteSpace(txtPrecio.Text))
			{
				MessageBox.Show("Selecciona un producto o llena todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (imagenSeleccionada == null)
			{
				MessageBox.Show("Haz clic en una imagen de arriba o usa 'Cargar Imagen'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			decimal precio;
			if (!decimal.TryParse(txtPrecio.Text, out precio))
			{
				MessageBox.Show("Ingresa un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			dgvProductos.Rows.Add(txtCodigo.Text, txtNombre.Text, "$" + precio.ToString("0.00"), imagenSeleccionada);

			txtCodigo.Clear();
			txtNombre.Clear();
			txtPrecio.Clear();
			imagenSeleccionada = null;
		}

		private void BtnEliminarClick(object sender, EventArgs e)
		{
			if (dgvProductos.SelectedRows.Count > 0)
			{
				dgvProductos.Rows.RemoveAt(dgvProductos.SelectedRows[0].Index);
			}
			else
			{
				MessageBox.Show("Selecciona una fila de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}
		
		void TxtPrecioTextChanged(object sender, EventArgs e)
		{
			
		}
	}
}
