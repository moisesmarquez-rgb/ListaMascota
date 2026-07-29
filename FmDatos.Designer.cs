using System.Windows.Forms;

namespace ListaMascota
{
    partial class FmDatos
    {
        private System.ComponentModel.IContainer components = null;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbRegistrar;
        private ToolStripButton tsbConsultar;
        private ToolStripButton tsbEliminar;
        private ToolStripButton tsbSalir;
        private ToolStripButton tsbAcerca;
        private DataGridView dgvDatos;
        private Label lblNombre;
        private Label lblRaza;
        private Label lblEdad;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private ComboBox cmbRaza;
        private ErrorProvider rp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolStrip1 = new ToolStrip();
            this.tsbRegistrar = new ToolStripButton();
            this.tsbConsultar = new ToolStripButton();
            this.tsbEliminar = new ToolStripButton();
            this.tsbAcerca = new ToolStripButton();
            this.tsbSalir = new ToolStripButton();
            this.dgvDatos = new DataGridView();
            this.lblNombre = new Label();
            this.lblRaza = new Label();
            this.lblEdad = new Label();
            this.txtNombre = new TextBox();
            this.txtEdad = new TextBox();
            this.cmbRaza = new ComboBox();
            this.rp = new ErrorProvider(this.components);

            // Form
            this.Text = "Lista de mascotas";
            this.ClientSize = new System.Drawing.Size(640, 360);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ToolStrip
            this.toolStrip1.Items.AddRange(new ToolStripItem[] {
                this.tsbRegistrar,
                this.tsbConsultar,
                this.tsbEliminar,
                this.tsbAcerca,
                this.tsbSalir
            });
            this.toolStrip1.Dock = DockStyle.Top;
            this.Controls.Add(this.toolStrip1);

            // ToolStripButtons
            this.tsbRegistrar.Text = "Registrar";
            this.tsbRegistrar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbRegistrar.Click += new System.EventHandler(this.tsbRegistrar_Click);

            this.tsbConsultar.Text = "Consultar";
            this.tsbConsultar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbConsultar.Click += new System.EventHandler(this.tsbConsultar_Click);

            this.tsbEliminar.Text = "Eliminar";
            this.tsbEliminar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbEliminar.Click += new System.EventHandler(this.tsbEliminar_Click);

            this.tsbAcerca.Text = "Acerca";
            this.tsbAcerca.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbAcerca.Click += new System.EventHandler(this.tsbAcerca_Click);

            this.tsbSalir.Text = "Salir";
            this.tsbSalir.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbSalir.Click += new System.EventHandler(this.tsbSalir_Click);

            // Labels and inputs
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Location = new System.Drawing.Point(12, 50);
            this.Controls.Add(this.lblNombre);

            this.txtNombre.Location = new System.Drawing.Point(80, 48);
            this.txtNombre.Width = 200;
            this.Controls.Add(this.txtNombre);

            this.lblRaza.Text = "Raza:";
            this.lblRaza.Location = new System.Drawing.Point(12, 86);
            this.Controls.Add(this.lblRaza);

            this.cmbRaza.Location = new System.Drawing.Point(80, 84);
            this.cmbRaza.Width = 200;
            this.cmbRaza.DropDownStyle = ComboBoxStyle.DropDownList;
            // items: primera vacía, luego razas ejemplo
            this.cmbRaza.Items.AddRange(new object[] { "", "Pastor Alemán", "Doberman", "Labrador", "Bulldog", "Beagle" });
            this.cmbRaza.SelectedIndex = 0;
            this.Controls.Add(this.cmbRaza);

            this.lblEdad.Text = "Edad:";
            this.lblEdad.Location = new System.Drawing.Point(12, 122);
            this.Controls.Add(this.lblEdad);

            this.txtEdad.Location = new System.Drawing.Point(80, 120);
            this.txtEdad.Width = 80;
            this.Controls.Add(this.txtEdad);

            // DataGridView
            this.dgvDatos.Location = new System.Drawing.Point(12, 160);
            this.dgvDatos.Size = new System.Drawing.Size(616, 188);
            this.dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(this.dgvDatos);

            // ErrorProvider
            this.rp.ContainerControl = this;
        }
    }
}
