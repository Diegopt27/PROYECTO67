/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC39
 * Fecha: 02/12/2026
 * Hora: 07:24 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace PROYECTO
{
	partial class Form2
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
			this.lblCodigo = new System.Windows.Forms.Label();
			this.txtCodigo = new System.Windows.Forms.TextBox();
			this.lblNombre = new System.Windows.Forms.Label();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.lblPrecio = new System.Windows.Forms.Label();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.pbCocacola = new System.Windows.Forms.PictureBox();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.dgvProductos = new System.Windows.Forms.DataGridView();
			this.pbLeche = new System.Windows.Forms.PictureBox();
			this.pbSabritas = new System.Windows.Forms.PictureBox();
			this.pbMaruchan = new System.Windows.Forms.PictureBox();
			this.pbAgua = new System.Windows.Forms.PictureBox();
			this.pbGalletas = new System.Windows.Forms.PictureBox();
			this.pbJugo = new System.Windows.Forms.PictureBox();
			this.pbCereal = new System.Windows.Forms.PictureBox();
			this.pbTortillas = new System.Windows.Forms.PictureBox();
			this.pbCerveza = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pbCocacola)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbLeche)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbSabritas)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbMaruchan)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbAgua)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbGalletas)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbJugo)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbCereal)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbTortillas)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pbCerveza)).BeginInit();
			this.SuspendLayout();
			// 
			// lblCodigo
			// 
			this.lblCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCodigo.Location = new System.Drawing.Point(266, 666);
			this.lblCodigo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblCodigo.Name = "lblCodigo";
			this.lblCodigo.Size = new System.Drawing.Size(133, 28);
			this.lblCodigo.TabIndex = 0;
			this.lblCodigo.Text = "Código:";
			// 
			// txtCodigo
			// 
			this.txtCodigo.Location = new System.Drawing.Point(355, 670);
			this.txtCodigo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtCodigo.Name = "txtCodigo";
			this.txtCodigo.Size = new System.Drawing.Size(201, 22);
			this.txtCodigo.TabIndex = 1;
			// 
			// lblNombre
			// 
			this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(266, 728);
			this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(133, 28);
			this.lblNombre.TabIndex = 2;
			this.lblNombre.Text = "Nombre:";
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(361, 732);
			this.txtNombre.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(201, 22);
			this.txtNombre.TabIndex = 3;
			// 
			// lblPrecio
			// 
			this.lblPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPrecio.Location = new System.Drawing.Point(266, 782);
			this.lblPrecio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblPrecio.Name = "lblPrecio";
			this.lblPrecio.Size = new System.Drawing.Size(133, 28);
			this.lblPrecio.TabIndex = 4;
			this.lblPrecio.Text = "Precio:";
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(361, 785);
			this.txtPrecio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(201, 22);
			this.txtPrecio.TabIndex = 5;
			this.txtPrecio.TextChanged += new System.EventHandler(this.TxtPrecioTextChanged);
			// 
			// pbCocacola
			// 
			this.pbCocacola.Image = ((System.Drawing.Image)(resources.GetObject("pbCocacola.Image")));
			this.pbCocacola.Location = new System.Drawing.Point(17, 11);
			this.pbCocacola.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbCocacola.Name = "pbCocacola";
			this.pbCocacola.Size = new System.Drawing.Size(180, 180);
			this.pbCocacola.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbCocacola.TabIndex = 6;
			this.pbCocacola.TabStop = false;
			// 
			// btnAgregar
			// 
			this.btnAgregar.Location = new System.Drawing.Point(2, 666);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(256, 168);
			this.btnAgregar.TabIndex = 8;
			this.btnAgregar.Text = "Agregar";
			this.btnAgregar.UseVisualStyleBackColor = true;
			// 
			// btnEliminar
			// 
			this.btnEliminar.Location = new System.Drawing.Point(583, 666);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(277, 168);
			this.btnEliminar.TabIndex = 9;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = true;
			// 
			// dgvProductos
			// 
			this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProductos.Location = new System.Drawing.Point(868, 11);
			this.dgvProductos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.dgvProductos.Name = "dgvProductos";
			this.dgvProductos.Size = new System.Drawing.Size(832, 830);
			this.dgvProductos.TabIndex = 10;
			// 
			// pbLeche
			// 
			this.pbLeche.Image = ((System.Drawing.Image)(resources.GetObject("pbLeche.Image")));
			this.pbLeche.Location = new System.Drawing.Point(134, 230);
			this.pbLeche.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbLeche.Name = "pbLeche";
			this.pbLeche.Size = new System.Drawing.Size(180, 180);
			this.pbLeche.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbLeche.TabIndex = 11;
			this.pbLeche.TabStop = false;
			// 
			// pbSabritas
			// 
			this.pbSabritas.Image = ((System.Drawing.Image)(resources.GetObject("pbSabritas.Image")));
			this.pbSabritas.Location = new System.Drawing.Point(445, 11);
			this.pbSabritas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbSabritas.Name = "pbSabritas";
			this.pbSabritas.Size = new System.Drawing.Size(180, 180);
			this.pbSabritas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbSabritas.TabIndex = 12;
			this.pbSabritas.TabStop = false;
			// 
			// pbMaruchan
			// 
			this.pbMaruchan.Image = ((System.Drawing.Image)(resources.GetObject("pbMaruchan.Image")));
			this.pbMaruchan.Location = new System.Drawing.Point(234, 11);
			this.pbMaruchan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbMaruchan.Name = "pbMaruchan";
			this.pbMaruchan.Size = new System.Drawing.Size(180, 180);
			this.pbMaruchan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbMaruchan.TabIndex = 13;
			this.pbMaruchan.TabStop = false;
			// 
			// pbAgua
			// 
			this.pbAgua.Image = ((System.Drawing.Image)(resources.GetObject("pbAgua.Image")));
			this.pbAgua.Location = new System.Drawing.Point(657, 11);
			this.pbAgua.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbAgua.Name = "pbAgua";
			this.pbAgua.Size = new System.Drawing.Size(180, 180);
			this.pbAgua.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbAgua.TabIndex = 14;
			this.pbAgua.TabStop = false;
			// 
			// pbGalletas
			// 
			this.pbGalletas.Image = ((System.Drawing.Image)(resources.GetObject("pbGalletas.Image")));
			this.pbGalletas.Location = new System.Drawing.Point(17, 453);
			this.pbGalletas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbGalletas.Name = "pbGalletas";
			this.pbGalletas.Size = new System.Drawing.Size(180, 180);
			this.pbGalletas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbGalletas.TabIndex = 15;
			this.pbGalletas.TabStop = false;
			// 
			// pbJugo
			// 
			this.pbJugo.Image = ((System.Drawing.Image)(resources.GetObject("pbJugo.Image")));
			this.pbJugo.Location = new System.Drawing.Point(657, 453);
			this.pbJugo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbJugo.Name = "pbJugo";
			this.pbJugo.Size = new System.Drawing.Size(180, 180);
			this.pbJugo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbJugo.TabIndex = 16;
			this.pbJugo.TabStop = false;
			// 
			// pbCereal
			// 
			this.pbCereal.Image = ((System.Drawing.Image)(resources.GetObject("pbCereal.Image")));
			this.pbCereal.Location = new System.Drawing.Point(234, 453);
			this.pbCereal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbCereal.Name = "pbCereal";
			this.pbCereal.Size = new System.Drawing.Size(180, 180);
			this.pbCereal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbCereal.TabIndex = 17;
			this.pbCereal.TabStop = false;
			// 
			// pbTortillas
			// 
			this.pbTortillas.Image = ((System.Drawing.Image)(resources.GetObject("pbTortillas.Image")));
			this.pbTortillas.Location = new System.Drawing.Point(445, 453);
			this.pbTortillas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbTortillas.Name = "pbTortillas";
			this.pbTortillas.Size = new System.Drawing.Size(180, 180);
			this.pbTortillas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbTortillas.TabIndex = 19;
			this.pbTortillas.TabStop = false;
			// 
			// pbCerveza
			// 
			this.pbCerveza.Image = ((System.Drawing.Image)(resources.GetObject("pbCerveza.Image")));
			this.pbCerveza.Location = new System.Drawing.Point(554, 230);
			this.pbCerveza.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.pbCerveza.Name = "pbCerveza";
			this.pbCerveza.Size = new System.Drawing.Size(180, 180);
			this.pbCerveza.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbCerveza.TabIndex = 20;
			this.pbCerveza.TabStop = false;
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1859, 865);
			this.Controls.Add(this.pbCerveza);
			this.Controls.Add(this.pbTortillas);
			this.Controls.Add(this.pbCereal);
			this.Controls.Add(this.pbJugo);
			this.Controls.Add(this.pbGalletas);
			this.Controls.Add(this.pbAgua);
			this.Controls.Add(this.pbMaruchan);
			this.Controls.Add(this.pbSabritas);
			this.Controls.Add(this.pbLeche);
			this.Controls.Add(this.dgvProductos);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnAgregar);
			this.Controls.Add(this.pbCocacola);
			this.Controls.Add(this.txtPrecio);
			this.Controls.Add(this.lblPrecio);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.lblNombre);
			this.Controls.Add(this.txtCodigo);
			this.Controls.Add(this.lblCodigo);
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.Name = "Form2";
			this.Text = "Form2";
			((System.ComponentModel.ISupportInitialize)(this.pbCocacola)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbLeche)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbSabritas)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbMaruchan)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbAgua)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbGalletas)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbJugo)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbCereal)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbTortillas)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pbCerveza)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		private System.Windows.Forms.PictureBox pbCerveza;
		private System.Windows.Forms.PictureBox pbTortillas;
		private System.Windows.Forms.PictureBox pbCereal;
		private System.Windows.Forms.PictureBox pbJugo;
		private System.Windows.Forms.PictureBox pbGalletas;
		private System.Windows.Forms.PictureBox pbAgua;
		private System.Windows.Forms.PictureBox pbMaruchan;
		private System.Windows.Forms.PictureBox pbSabritas;
		private System.Windows.Forms.PictureBox pbLeche;
		private System.Windows.Forms.DataGridView dgvProductos;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.PictureBox pbCocacola;
		private System.Windows.Forms.TextBox txtPrecio;
		private System.Windows.Forms.Label lblPrecio;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.TextBox txtCodigo;
		private System.Windows.Forms.Label lblCodigo;
	}
}
