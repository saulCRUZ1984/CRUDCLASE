using DeberCRUD.Clases;

namespace DeberCRUD
{
    // ============================================================
    //  FrmEmpleado.cs — Formulario principal CRUD de Empleados
    //  Operaciones: NUEVO, GRABAR, CONSULTAR, ELIMINAR, SALIR
    //  Modo "N" = Nuevo  |  Modo "A" = Actualizar (edición)
    // ============================================================
    public partial class FrmEmpleado : Form
    {
        // Variable de modo: "N" = nuevo, "A" = actualizar
        private string Modo = "N";

        public FrmEmpleado()
        {
            InitializeComponent();
        }

        // ── NUEVO: limpiar pantalla y habilitar cédula ────────
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiar();
            this.Modo = "N";
            this.txtCedula.Enabled = true;
            this.txtCedula.Focus();
        }

        // ── Limpia todos los controles del formulario ─────────
        private void limpiar()
        {
            this.txtCedula.Text       = "";
            this.txtNombres.Text      = "";
            this.txtApellidos.Text    = "";
            this.dtpFechaNacimiento.Value = DateTime.Now;
            this.rdbMasculino.Checked = false;
            this.rdbFemenino.Checked  = false;
            this.cbxEstadoCivil.SelectedIndex  = -1;
            this.txtDireccion.Text    = "";
            this.txtTelefono.Text     = "";
            this.txtCorreo.Text       = "";
            this.cbxDepartamento.SelectedIndex = -1;
            this.txtCargo.Text        = "";
            this.txtSueldo.Text       = "";
            this.cbxTipoContrato.SelectedIndex = -1;
            this.dtpFechaIngreso.Value = DateTime.Now;
            this.chkTieneHijos.Checked = false;
            this.nudNumeroHijos.Value  = 0;
            this.nudNumeroHijos.Enabled = false;
        }

        // ── GRABAR: crear o actualizar un empleado ─────────────
        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                if (Modo == "N")
                {
                    // Verificar que la cédula no exista ya
                    Empleado? existente = Database.empleados.Find(x => x.Cedula == this.txtCedula.Text.Trim());
                    if (existente != null)
                    {
                        MessageBox.Show($"Ya existe un empleado con la cédula {this.txtCedula.Text}.",
                            "Cédula duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.txtCedula.Focus();
                        return;
                    }

                    // Crear nuevo objeto Empleado
                    Empleado objEmpleado = new Empleado(
                        this.txtCedula.Text.Trim(),
                        this.txtNombres.Text.Trim(),
                        this.txtApellidos.Text.Trim(),
                        this.dtpFechaNacimiento.Value,
                        this.rdbMasculino.Checked ? "Masculino" : "Femenino",
                        this.cbxEstadoCivil.SelectedItem!.ToString()!,
                        this.txtDireccion.Text.Trim(),
                        this.txtTelefono.Text.Trim(),
                        this.txtCorreo.Text.Trim(),
                        this.cbxDepartamento.SelectedItem!.ToString()!,
                        this.txtCargo.Text.Trim(),
                        decimal.Parse(this.txtSueldo.Text),
                        this.cbxTipoContrato.SelectedItem!.ToString()!,
                        this.dtpFechaIngreso.Value,
                        this.chkTieneHijos.Checked,
                        (int)this.nudNumeroHijos.Value
                    );

                    Database.empleados.Add(objEmpleado);
                    MessageBox.Show(
                        $"Empleado {this.txtNombres.Text} {this.txtApellidos.Text} registrado correctamente.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiar();
                }
                else if (Modo == "A")
                {
                    // Buscar el empleado existente y actualizarlo
                    Empleado empleadoEncontrado = Database.empleados.Find(x => x.Cedula == this.txtCedula.Text)!;
                    empleadoEncontrado.actualizar(
                        this.txtNombres.Text.Trim(),
                        this.txtApellidos.Text.Trim(),
                        this.dtpFechaNacimiento.Value,
                        this.rdbMasculino.Checked ? "Masculino" : "Femenino",
                        this.cbxEstadoCivil.SelectedItem!.ToString()!,
                        this.txtDireccion.Text.Trim(),
                        this.txtTelefono.Text.Trim(),
                        this.txtCorreo.Text.Trim(),
                        this.cbxDepartamento.SelectedItem!.ToString()!,
                        this.txtCargo.Text.Trim(),
                        decimal.Parse(this.txtSueldo.Text),
                        this.cbxTipoContrato.SelectedItem!.ToString()!,
                        this.dtpFechaIngreso.Value,
                        this.chkTieneHijos.Checked,
                        (int)this.nudNumeroHijos.Value
                    );

                    MessageBox.Show(
                        $"Empleado {this.txtNombres.Text} {this.txtApellidos.Text} actualizado correctamente.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ── Validaciones de campos obligatorios ───────────────
        private bool validar()
        {
            if (txtCedula.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar la cédula del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCedula.Focus();
                return false;
            }

            if (txtNombres.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el nombre del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtNombres.Focus();
                return false;
            }

            if (txtApellidos.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el apellido del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtApellidos.Focus();
                return false;
            }

            if (!rdbMasculino.Checked && !rdbFemenino.Checked)
            {
                MessageBox.Show("Debe seleccionar el sexo del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cbxEstadoCivil.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el estado civil del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxEstadoCivil.Focus();
                return false;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el teléfono del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtTelefono.Focus();
                return false;
            }

            if (cbxDepartamento.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el departamento del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxDepartamento.Focus();
                return false;
            }

            if (txtCargo.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el cargo del empleado.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCargo.Focus();
                return false;
            }

            if (txtSueldo.Text.Trim() == "" || !decimal.TryParse(txtSueldo.Text, out decimal s) || s <= 0)
            {
                MessageBox.Show("Debe ingresar un sueldo válido (mayor a 0).", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtSueldo.Focus();
                return false;
            }

            if (cbxTipoContrato.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el tipo de contrato.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.cbxTipoContrato.Focus();
                return false;
            }

            return true;
        }

        // ── CONSULTAR: buscar por cédula ──────────────────────
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string cedulaIngresada = this.txtCedula.Text.Trim();

            if (cedulaIngresada == "")
            {
                MessageBox.Show("Ingrese una cédula para consultar.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtCedula.Focus();
                return;
            }

            Empleado? empleadoEncontrado = Database.empleados.Find(x => x.Cedula == cedulaIngresada);

            if (empleadoEncontrado == null)
            {
                MessageBox.Show($"No se encontró ningún empleado con la cédula {cedulaIngresada}.",
                    "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            llenarPantalla(empleadoEncontrado);
            this.Modo = "A";
            this.txtCedula.Enabled = false;   // La cédula no se puede cambiar al editar
        }

        // ── Rellena el formulario con los datos de un empleado ─
        private void llenarPantalla(Empleado emp)
        {
            this.txtCedula.Text    = emp.Cedula;
            this.txtNombres.Text   = emp.Nombres;
            this.txtApellidos.Text = emp.Apellidos;
            this.dtpFechaNacimiento.Value = emp.FechaNacimiento;

            if (emp.Sexo == "Masculino")
                this.rdbMasculino.Checked = true;
            else
                this.rdbFemenino.Checked = true;

            this.cbxEstadoCivil.SelectedItem  = emp.EstadoCivil;
            this.txtDireccion.Text   = emp.Direccion;
            this.txtTelefono.Text    = emp.Telefono;
            this.txtCorreo.Text      = emp.Correo;
            this.cbxDepartamento.SelectedItem = emp.Departamento;
            this.txtCargo.Text       = emp.Cargo;
            this.txtSueldo.Text      = emp.Sueldo.ToString();
            this.cbxTipoContrato.SelectedItem = emp.TipoContrato;
            this.dtpFechaIngreso.Value = emp.FechaIngreso;
            this.chkTieneHijos.Checked = emp.TieneHijos;
            this.nudNumeroHijos.Value  = emp.NumeroHijos;
            this.nudNumeroHijos.Enabled = emp.TieneHijos;
        }

        // ── ELIMINAR: eliminar empleado consultado ─────────────
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Modo != "A")
            {
                MessageBox.Show("Debe consultar un empleado antes de eliminar.",
                    "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                $"¿Está seguro que desea eliminar al empleado {this.txtNombres.Text} {this.txtApellidos.Text}?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Empleado empleadoEncontrado = Database.empleados.Find(x => x.Cedula == this.txtCedula.Text)!;
                Database.empleados.Remove(empleadoEncontrado);

                MessageBox.Show(
                    $"Empleado {this.txtNombres.Text} {this.txtApellidos.Text} eliminado correctamente.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiar();
                this.Modo = "N";
                this.txtCedula.Enabled = true;
            }
        }

        // ── CheckBox Tiene Hijos: habilita/deshabilita NumericUpDown
        private void chkTieneHijos_CheckedChanged(object sender, EventArgs e)
        {
            this.nudNumeroHijos.Enabled = this.chkTieneHijos.Checked;
            if (!this.chkTieneHijos.Checked)
                this.nudNumeroHijos.Value = 0;
        }

        // ── SALIR ────────────────────────────────────────────
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
