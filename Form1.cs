using AplicacionesEscritorioCRUD.Clases;
using AplicacionesEscritorioCRUD.Clases;
using AplicacionesEscritorioCRUD.Contexto;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;

namespace AplicacionesEscritorioCRUD
{
    public partial class frmEstudiante : Form
    {
        private string Modo = "N";

        public frmEstudiante()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiar();
            this.Modo = "N";
        }

        private void limpiar()
        {
            this.txtCedula.Text = "";
            this.txtNombres.Text = "";
            this.txtApellidos.Text = "";
            this.dtpFechaNacimiento.Value = DateTime.Now;
            this.rbMasculino.Checked = false;
            this.rbFemenino.Checked = false;
            this.cmbEstadoCivil.SelectedIndex = -1;
            this.chkBecado.Checked = false;
            this.txtDireccion.Text = "";
            this.cmbCarrera.SelectedIndex = -1;
            this.txtPension.Text = "";
            this.cmbSemestre.SelectedIndex = -1;
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                if (Modo == "N")
                {
                    Estudiante objEstudiante = new Estudiante(
                     this.txtCedula.Text,
                     this.txtNombres.Text,
                     this.txtApellidos.Text,
                     this.dtpFechaNacimiento.Value,
                     this.rbMasculino.Checked ? "Masculino" : "Femenino",
                     this.cmbEstadoCivil.SelectedItem.ToString(),
                     this.chkBecado.Checked,
                     this.txtDireccion.Text,
                     this.cmbCarrera.SelectedItem.ToString(),
                     decimal.Parse(this.txtPension.Text),
                     int.Parse(this.cmbSemestre.SelectedItem.ToString())
                    );
                    //Database.estudiantes.Add(objEstudiante);
                    var contexto = new Context();
                    contexto.Estudiantes.Add(objEstudiante);
                    contexto.SaveChanges();


                    MessageBox.Show($"Estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text} registrado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();

                }

                else if (Modo == "A")
                {
                    var contexto = new Context();

                    Estudiante estudiante_encontrado = contexto.Estudiantes.Find(this.txtCedula.Text);
                    estudiante_encontrado.actualizar(
                     this.txtNombres.Text,
                     this.txtApellidos.Text,
                     this.dtpFechaNacimiento.Value,
                     this.rbMasculino.Checked ? "Masculino" : "Femenino",
                     this.cmbEstadoCivil.SelectedItem.ToString(),
                     this.chkBecado.Checked,
                     this.txtDireccion.Text,
                     this.cmbCarrera.SelectedItem.ToString(),
                     decimal.Parse(this.txtPension.Text),
                     int.Parse(this.cmbSemestre.SelectedItem.ToString())
                    );
                    contexto.SaveChanges();
                    MessageBox.Show($"Estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text} actualizado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }
        

        private bool validar()
        {
            if (txtCedula.Text == "")
            {
                MessageBox.Show("Debe ingresar la cédula del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCedula.Focus();
                return false;
            }
            if (txtNombres.Text == "")
            {
                MessageBox.Show("Debe ingresar los nombres del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtNombres.Focus();
                return false;
            }
            if (txtApellidos.Text == "")
            {
                MessageBox.Show("Debe ingresar los apellidos del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtApellidos.Focus();
                return false;
            }

            if (dtpFechaNacimiento.Value == DateTime.Now)
            {
                MessageBox.Show("Debe ingresar la fecha de nacimiento del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.dtpFechaNacimiento.Focus();
                return false;
            }
            if (!rbMasculino.Checked == !rbFemenino.Checked)
            {
                MessageBox.Show("Debe ingresar el sexo del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.rbMasculino.Focus();
                return false;
            }

            if (cmbEstadoCivil.SelectedIndex == -1)
            {
                MessageBox.Show("Debe ingresar el estado civil del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cmbEstadoCivil.Focus();
                return false;
            }

            if (txtDireccion.Text == "")
            {
                MessageBox.Show("Debe ingresar la dirección del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtDireccion.Focus();
                return false;
            }

            if (cmbCarrera.SelectedIndex == -1)
            {
                MessageBox.Show("Debe ingresar la carrera del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cmbCarrera.Focus();
                return false;
            }

            if (txtPension.Text == "")
            {
                MessageBox.Show("Debe ingresar el costo de la pensión del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtPension.Focus();
                return false;
            }
            if (cmbSemestre.SelectedIndex == -1)
            {
                MessageBox.Show("Debe ingresar el semestre del estudiante", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cmbSemestre.Focus();
                return false;
            }
            return true;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            var contexto = new Context();
            String cedula_ingresada = this.txtCedula.Text;
            Estudiante estudiante_encontrado = contexto.Estudiantes.Find(cedula_ingresada);
            if (estudiante_encontrado == null)
            {
                MessageBox.Show($"Estudiante con cédula {cedula_ingresada} no encontrado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            llenarPantalla(estudiante_encontrado);
            this.Modo = "A";
            this.txtCedula.Enabled = false;
        }

        private void llenarPantalla(Estudiante? estudiante_encontrado)
        {
            this.txtCedula.Text = estudiante_encontrado.Cedula;
            this.txtNombres.Text = estudiante_encontrado.Nombres;
            this.txtApellidos.Text = estudiante_encontrado.Apellidos;
            this.dtpFechaNacimiento.Value = estudiante_encontrado.FechaNacimiento;
            if (estudiante_encontrado.Sexo == "Masculino")
            {
                this.rbMasculino.Checked = true;
            }
            else
            {
                this.rbFemenino.Checked = true;
            }
            this.cmbEstadoCivil.SelectedItem = estudiante_encontrado.Estado_civil;
            this.chkBecado.Checked = estudiante_encontrado.Es_becado;
            this.txtDireccion.Text = estudiante_encontrado.Direccion;
            this.cmbCarrera.SelectedItem = estudiante_encontrado.Carrera;
            this.txtPension.Text = estudiante_encontrado.Costo_pension.ToString();
            this.cmbSemestre.SelectedItem = estudiante_encontrado.Semestre.ToString();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Modo != "A")
            {
                MessageBox.Show("Debe consultar un estudiante para poder eliminarlo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (MessageBox.Show($"¿Está seguro que desea eliminar al estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Context contexto = new Context();
                    Estudiante estudiante_encontrado = contexto.Estudiantes.Find(this.txtCedula.Text);
                    contexto.Estudiantes.Remove(estudiante_encontrado);
                    contexto.SaveChanges();
                    MessageBox.Show($"Estudiante {this.txtNombres.Text + " " + this.txtApellidos.Text} eliminado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                }

            }
        }
    }
}