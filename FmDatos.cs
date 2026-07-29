using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ListaMascota
{
    public partial class FmDatos : Form
    {
        private List<clsLista> miLista = new List<clsLista>();

        public FmDatos()
        {
            InitializeComponent();
            // Inicializar: consultar y eliminar inactivos
            tsbConsultar.Enabled = false;
            tsbEliminar.Enabled = false;
        }

        // Validaciones
        private bool ValidarNombre()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                rp.SetError(txtNombre, "Debe ingresar un nombre");
                txtNombre.Focus();
                return false;
            }
            rp.SetError(txtNombre, "");
            return true;
        }

        private bool ValidarRaza()
        {
            if (cmbRaza.SelectedIndex <= 0)
            {
                rp.SetError(cmbRaza, "Debe seleccionar una raza");
                cmbRaza.Focus();
                return false;
            }
            rp.SetError(cmbRaza, "");
            return true;
        }

        private bool ValidarEdad()
        {
            if (string.IsNullOrWhiteSpace(txtEdad.Text) || !int.TryParse(txtEdad.Text, out _))
            {
                rp.SetError(txtEdad, "Debe ingresar una edad numérica");
                txtEdad.Focus();
                return false;
            }
            rp.SetError(txtEdad, "");
            return true;
        }

        private void LimpiarControles()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            cmbRaza.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private bool Existe(string nombre)
        {
            return miLista.Any(m => string.Equals(m.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
        }

        private clsLista GetMascota(string nombreBusqueda)
        {
            return miLista.Find(m => m.Nombre.IndexOf(nombreBusqueda ?? "", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        // Eventos del ToolStrip
        private void tsbRegistrar_Click(object sender, EventArgs e)
        {
            // Validar campos
            if (!ValidarNombre() || !ValidarRaza() || !ValidarEdad())
                return;

            // Validar duplicado
            if (Existe(txtNombre.Text.Trim()))
            {
                rp.SetError(txtNombre, "La mascota con ese nombre ya está registrada");
                txtNombre.Focus();
                return;
            }

            // Crear objeto y agregar a la lista
            var mascota = new clsLista
            {
                Nombre = txtNombre.Text.Trim(),
                Raza = cmbRaza.SelectedItem?.ToString(),
                Edad = int.Parse(txtEdad.Text.Trim())
            };
            miLista.Add(mascota);

            // Actualizar DataGridView
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = miLista;

            // Limpiar controles
            LimpiarControles();

            // Activar consultar
            tsbConsultar.Enabled = true;
        }

        private void tsbConsultar_Click(object sender, EventArgs e)
        {
            if (!ValidarNombre())
                return;

            var mascota = GetMascota(txtNombre.Text.Trim());
            if (mascota == null)
            {
                rp.SetError(txtNombre, "La mascota no se encuentra registrada");
                LimpiarControles();
                return;
            }

            rp.SetError(txtNombre, "");
            txtNombre.Text = mascota.Nombre;
            cmbRaza.SelectedItem = mascota.Raza;
            txtEdad.Text = mascota.Edad.ToString();

            // Activar eliminar
            tsbEliminar.Enabled = true;
        }

        private void tsbEliminar_Click(object sender, EventArgs e)
        {
            // Pedir confirmación
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                rp.SetError(txtNombre, "Debe indicar la mascota a eliminar");
                return;
            }

            var dialog = MessageBox.Show("¿Está seguro de eliminar el registro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog != DialogResult.Yes)
                return;

            // Buscar y eliminar coincidencia exacta por nombre
            var item = miLista.FirstOrDefault(m => string.Equals(m.Nombre, txtNombre.Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                miLista.Remove(item);
                // Actualizar DataGridView
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = miLista;
            }

            LimpiarControles();
            tsbEliminar.Enabled = false;
            if (!miLista.Any())
                tsbConsultar.Enabled = false;
        }

        private void tsbSalir_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show("¿Desea salir de la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
                Application.Exit();
        }

        private void tsbAcerca_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Aplicación ListaMascota\nAutor: moisesmarquez-rgb\nVersión: 1.0\nEjercicio de estructura de datos (lista).", "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
