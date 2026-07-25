namespace DeberCRUD
{
    partial class FrmEmpleado
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ── Declarar controles ────────────────────────────
            lblCedula         = new Label();
            txtCedula         = new TextBox();
            lblNombres        = new Label();
            txtNombres        = new TextBox();
            lblApellidos      = new Label();
            txtApellidos      = new TextBox();
            lblFechaNacimiento= new Label();
            dtpFechaNacimiento= new DateTimePicker();
            lblSexo           = new Label();
            rdbMasculino      = new RadioButton();
            rdbFemenino       = new RadioButton();
            lblEstadoCivil    = new Label();
            cbxEstadoCivil    = new ComboBox();
            lblDireccion      = new Label();
            txtDireccion      = new TextBox();
            lblTelefono       = new Label();
            txtTelefono       = new TextBox();
            lblCorreo         = new Label();
            txtCorreo         = new TextBox();
            lblDepartamento   = new Label();
            cbxDepartamento   = new ComboBox();
            lblCargo          = new Label();
            txtCargo          = new TextBox();
            lblSueldo         = new Label();
            txtSueldo         = new TextBox();
            lblTipoContrato   = new Label();
            cbxTipoContrato   = new ComboBox();
            lblFechaIngreso   = new Label();
            dtpFechaIngreso   = new DateTimePicker();
            chkTieneHijos     = new CheckBox();
            lblNumeroHijos    = new Label();
            nudNumeroHijos    = new NumericUpDown();
            btnNuevo          = new Button();
            btnGrabar         = new Button();
            btnConsultar      = new Button();
            btnEliminar       = new Button();
            btnSalir          = new Button();

            ((System.ComponentModel.ISupportInitialize)nudNumeroHijos).BeginInit();
            SuspendLayout();

            // ── CÉDULA ───────────────────────────────────────
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(30, 20);
            lblCedula.Text = "Cédula *";

            txtCedula.Location = new Point(160, 17);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(130, 23);
            txtCedula.MaxLength = 10;

            btnConsultar.Location = new Point(300, 17);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(100, 23);
            btnConsultar.Text = "CONSULTAR";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;

            // ── NOMBRES ──────────────────────────────────────
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(30, 55);
            lblNombres.Text = "Nombres *";

            txtNombres.Location = new Point(160, 52);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(200, 23);

            // ── APELLIDOS ────────────────────────────────────
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(30, 90);
            lblApellidos.Text = "Apellidos *";

            txtApellidos.Location = new Point(160, 87);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(200, 23);

            // ── FECHA NACIMIENTO ──────────────────────────────
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(30, 125);
            lblFechaNacimiento.Text = "Fecha Nacimiento";

            dtpFechaNacimiento.Location = new Point(160, 122);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;

            // ── SEXO ─────────────────────────────────────────
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(30, 160);
            lblSexo.Text = "Sexo *";

            rdbMasculino.AutoSize = true;
            rdbMasculino.Location = new Point(160, 158);
            rdbMasculino.Name = "rdbMasculino";
            rdbMasculino.Text = "Masculino";

            rdbFemenino.AutoSize = true;
            rdbFemenino.Location = new Point(250, 158);
            rdbFemenino.Name = "rdbFemenino";
            rdbFemenino.Text = "Femenino";

            // ── ESTADO CIVIL ──────────────────────────────────
            lblEstadoCivil.AutoSize = true;
            lblEstadoCivil.Location = new Point(30, 195);
            lblEstadoCivil.Text = "Estado Civil *";

            cbxEstadoCivil.FormattingEnabled = true;
            cbxEstadoCivil.Items.AddRange(new object[] { "Soltero/a", "Casado/a", "Divorciado/a", "Viudo/a", "Unión libre" });
            cbxEstadoCivil.Location = new Point(160, 192);
            cbxEstadoCivil.Name = "cbxEstadoCivil";
            cbxEstadoCivil.Size = new Size(150, 23);
            cbxEstadoCivil.DropDownStyle = ComboBoxStyle.DropDownList;

            // ── DIRECCIÓN ────────────────────────────────────
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(30, 230);
            lblDireccion.Text = "Dirección";

            txtDireccion.Location = new Point(160, 227);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(250, 23);

            // ── TELÉFONO ─────────────────────────────────────
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(30, 265);
            lblTelefono.Text = "Teléfono *";

            txtTelefono.Location = new Point(160, 262);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(150, 23);
            txtTelefono.MaxLength = 15;

            // ── CORREO ───────────────────────────────────────
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(30, 300);
            lblCorreo.Text = "Correo electrónico";

            txtCorreo.Location = new Point(160, 297);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(220, 23);

            // ── DEPARTAMENTO ─────────────────────────────────
            lblDepartamento.AutoSize = true;
            lblDepartamento.Location = new Point(30, 335);
            lblDepartamento.Text = "Departamento *";

            cbxDepartamento.FormattingEnabled = true;
            cbxDepartamento.Items.AddRange(new object[] {
                "Recursos Humanos", "Tecnología", "Contabilidad",
                "Ventas", "Marketing", "Operaciones", "Legal", "Gerencia" });
            cbxDepartamento.Location = new Point(160, 332);
            cbxDepartamento.Name = "cbxDepartamento";
            cbxDepartamento.Size = new Size(180, 23);
            cbxDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;

            // ── CARGO ────────────────────────────────────────
            lblCargo.AutoSize = true;
            lblCargo.Location = new Point(30, 370);
            lblCargo.Text = "Cargo *";

            txtCargo.Location = new Point(160, 367);
            txtCargo.Name = "txtCargo";
            txtCargo.Size = new Size(200, 23);

            // ── SUELDO ───────────────────────────────────────
            lblSueldo.AutoSize = true;
            lblSueldo.Location = new Point(30, 405);
            lblSueldo.Text = "Sueldo ($) *";

            txtSueldo.Location = new Point(160, 402);
            txtSueldo.Name = "txtSueldo";
            txtSueldo.Size = new Size(120, 23);

            // ── TIPO CONTRATO ─────────────────────────────────
            lblTipoContrato.AutoSize = true;
            lblTipoContrato.Location = new Point(30, 440);
            lblTipoContrato.Text = "Tipo Contrato *";

            cbxTipoContrato.FormattingEnabled = true;
            cbxTipoContrato.Items.AddRange(new object[] {
                "Indefinido", "Plazo fijo", "Por obra", "Pasantía", "Temporal" });
            cbxTipoContrato.Location = new Point(160, 437);
            cbxTipoContrato.Name = "cbxTipoContrato";
            cbxTipoContrato.Size = new Size(150, 23);
            cbxTipoContrato.DropDownStyle = ComboBoxStyle.DropDownList;

            // ── FECHA INGRESO ─────────────────────────────────
            lblFechaIngreso.AutoSize = true;
            lblFechaIngreso.Location = new Point(30, 475);
            lblFechaIngreso.Text = "Fecha de Ingreso";

            dtpFechaIngreso.Location = new Point(160, 472);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(200, 23);
            dtpFechaIngreso.Format = DateTimePickerFormat.Short;

            // ── TIENE HIJOS ───────────────────────────────────
            chkTieneHijos.AutoSize = true;
            chkTieneHijos.Location = new Point(160, 510);
            chkTieneHijos.Name = "chkTieneHijos";
            chkTieneHijos.Text = "Tiene hijos";
            chkTieneHijos.UseVisualStyleBackColor = true;
            chkTieneHijos.CheckedChanged += chkTieneHijos_CheckedChanged;

            // ── NÚMERO DE HIJOS ───────────────────────────────
            lblNumeroHijos.AutoSize = true;
            lblNumeroHijos.Location = new Point(270, 511);
            lblNumeroHijos.Text = "N° hijos:";

            nudNumeroHijos.Location = new Point(340, 508);
            nudNumeroHijos.Name = "nudNumeroHijos";
            nudNumeroHijos.Size = new Size(60, 23);
            nudNumeroHijos.Minimum = 0;
            nudNumeroHijos.Maximum = 20;
            nudNumeroHijos.Enabled = false;

            // ── BOTONES ───────────────────────────────────────
            btnNuevo.Location = new Point(30, 555);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(90, 28);
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;

            btnGrabar.Location = new Point(130, 555);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(90, 28);
            btnGrabar.Text = "GRABAR";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;

            btnEliminar.Location = new Point(230, 555);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(90, 28);
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;

            btnSalir.Location = new Point(330, 555);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(90, 28);
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;

            // ── FORMULARIO ────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mantenimiento de Empleados";
            Name = "FrmEmpleado";

            Controls.Add(lblCedula);        Controls.Add(txtCedula);
            Controls.Add(btnConsultar);
            Controls.Add(lblNombres);       Controls.Add(txtNombres);
            Controls.Add(lblApellidos);     Controls.Add(txtApellidos);
            Controls.Add(lblFechaNacimiento); Controls.Add(dtpFechaNacimiento);
            Controls.Add(lblSexo);          Controls.Add(rdbMasculino);  Controls.Add(rdbFemenino);
            Controls.Add(lblEstadoCivil);   Controls.Add(cbxEstadoCivil);
            Controls.Add(lblDireccion);     Controls.Add(txtDireccion);
            Controls.Add(lblTelefono);      Controls.Add(txtTelefono);
            Controls.Add(lblCorreo);        Controls.Add(txtCorreo);
            Controls.Add(lblDepartamento);  Controls.Add(cbxDepartamento);
            Controls.Add(lblCargo);         Controls.Add(txtCargo);
            Controls.Add(lblSueldo);        Controls.Add(txtSueldo);
            Controls.Add(lblTipoContrato);  Controls.Add(cbxTipoContrato);
            Controls.Add(lblFechaIngreso);  Controls.Add(dtpFechaIngreso);
            Controls.Add(chkTieneHijos);
            Controls.Add(lblNumeroHijos);   Controls.Add(nudNumeroHijos);
            Controls.Add(btnNuevo);         Controls.Add(btnGrabar);
            Controls.Add(btnEliminar);      Controls.Add(btnSalir);

            ((System.ComponentModel.ISupportInitialize)nudNumeroHijos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // ── Declaración de controles ──────────────────────────
        private Label lblCedula;
        private TextBox txtCedula;
        private Label lblNombres;
        private TextBox txtNombres;
        private Label lblApellidos;
        private TextBox txtApellidos;
        private Label lblFechaNacimiento;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblSexo;
        private RadioButton rdbMasculino;
        private RadioButton rdbFemenino;
        private Label lblEstadoCivil;
        private ComboBox cbxEstadoCivil;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblDepartamento;
        private ComboBox cbxDepartamento;
        private Label lblCargo;
        private TextBox txtCargo;
        private Label lblSueldo;
        private TextBox txtSueldo;
        private Label lblTipoContrato;
        private ComboBox cbxTipoContrato;
        private Label lblFechaIngreso;
        private DateTimePicker dtpFechaIngreso;
        private CheckBox chkTieneHijos;
        private Label lblNumeroHijos;
        private NumericUpDown nudNumeroHijos;
        private Button btnNuevo;
        private Button btnGrabar;
        private Button btnConsultar;
        private Button btnEliminar;
        private Button btnSalir;
    }
}
