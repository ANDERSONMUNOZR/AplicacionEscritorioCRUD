namespace AplicacionesEscritorioCRUD
{
    partial class frmEstudiante
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            label2 = new Label();
            txtApellidos = new TextBox();
            label3 = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            label4 = new Label();
            rbMasculino = new RadioButton();
            rbFemenino = new RadioButton();
            label5 = new Label();
            cmbEstadoCivil = new ComboBox();
            chkBecado = new CheckBox();
            txtDireccion = new TextBox();
            cmbCarrera = new ComboBox();
            txtPension = new TextBox();
            cmbSemestre = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            btnNuevo = new Button();
            btnGrabar = new Button();
            btnConsultar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            label11 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 31);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 0;
            label1.Text = "Cédula";
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(131, 29);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(124, 23);
            txtCedula.TabIndex = 1;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(131, 70);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(124, 23);
            txtNombres.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 72);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "Nombres";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(437, 76);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(124, 23);
            txtApellidos.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(371, 78);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 4;
            label3.Text = "Apellidos";
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(474, 31);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(135, 23);
            dtpFechaNacimiento.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(371, 31);
            label4.Name = "label4";
            label4.Size = new Size(93, 15);
            label4.TabIndex = 7;
            label4.Text = "Fec. Nacimiento";
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Location = new Point(134, 154);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(36, 19);
            rbMasculino.TabIndex = 8;
            rbMasculino.TabStop = true;
            rbMasculino.Text = "M";
            rbMasculino.UseVisualStyleBackColor = true;
            // 
            // rbFemenino
            // 
            rbFemenino.AutoSize = true;
            rbFemenino.Location = new Point(188, 154);
            rbFemenino.Name = "rbFemenino";
            rbFemenino.Size = new Size(31, 19);
            rbFemenino.TabIndex = 9;
            rbFemenino.TabStop = true;
            rbFemenino.Text = "F";
            rbFemenino.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(92, 154);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 10;
            label5.Text = "Sexo";
            // 
            // cmbEstadoCivil
            // 
            cmbEstadoCivil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoCivil.FormattingEnabled = true;
            cmbEstadoCivil.Items.AddRange(new object[] { "Soltero", "Casado", "Divorsiado", "Viudo" });
            cmbEstadoCivil.Location = new Point(131, 113);
            cmbEstadoCivil.Name = "cmbEstadoCivil";
            cmbEstadoCivil.Size = new Size(164, 23);
            cmbEstadoCivil.TabIndex = 11;
            // 
            // chkBecado
            // 
            chkBecado.AutoSize = true;
            chkBecado.Location = new Point(131, 184);
            chkBecado.Name = "chkBecado";
            chkBecado.Size = new Size(35, 19);
            chkBecado.TabIndex = 12;
            chkBecado.Text = "SI";
            chkBecado.UseVisualStyleBackColor = true;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(423, 155);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(200, 18);
            txtDireccion.TabIndex = 13;
            // 
            // cmbCarrera
            // 
            cmbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCarrera.FormattingEnabled = true;
            cmbCarrera.Items.AddRange(new object[] { " Desarrollo de Software", " Administración", " Acción Pastoral", "Asistencia Pedagógica" });
            cmbCarrera.Location = new Point(430, 116);
            cmbCarrera.Name = "cmbCarrera";
            cmbCarrera.Size = new Size(200, 23);
            cmbCarrera.TabIndex = 14;
            // 
            // txtPension
            // 
            txtPension.Location = new Point(138, 215);
            txtPension.Name = "txtPension";
            txtPension.Size = new Size(68, 23);
            txtPension.TabIndex = 15;
            txtPension.TextAlign = HorizontalAlignment.Right;
            // 
            // cmbSemestre
            // 
            cmbSemestre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSemestre.FormattingEnabled = true;
            cmbSemestre.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cmbSemestre.Location = new Point(423, 215);
            cmbSemestre.Name = "cmbSemestre";
            cmbSemestre.Size = new Size(121, 23);
            cmbSemestre.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(53, 116);
            label6.Name = "label6";
            label6.Size = new Size(68, 15);
            label6.TabIndex = 17;
            label6.Text = "Estado Civil";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(356, 158);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 18;
            label7.Text = "Dirección";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(375, 124);
            label8.Name = "label8";
            label8.Size = new Size(45, 15);
            label8.TabIndex = 19;
            label8.Text = "Carrera";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(72, 223);
            label9.Name = "label9";
            label9.Size = new Size(49, 15);
            label9.TabIndex = 20;
            label9.Text = "Pensión";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(358, 218);
            label10.Name = "label10";
            label10.Size = new Size(55, 15);
            label10.TabIndex = 21;
            label10.Text = "Semestre";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(180, 292);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 22;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGrabar
            // 
            btnGrabar.Location = new Point(261, 292);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(75, 23);
            btnGrabar.TabIndex = 23;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(261, 31);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 24;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(342, 292);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 25;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(421, 292);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 26;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(77, 188);
            label11.Name = "label11";
            label11.Size = new Size(46, 15);
            label11.TabIndex = 27;
            label11.Text = "Becado";
            // 
            // frmEstudiante
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(665, 413);
            Controls.Add(label11);
            Controls.Add(btnSalir);
            Controls.Add(btnEliminar);
            Controls.Add(btnConsultar);
            Controls.Add(btnGrabar);
            Controls.Add(btnNuevo);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(cmbSemestre);
            Controls.Add(txtPension);
            Controls.Add(cmbCarrera);
            Controls.Add(txtDireccion);
            Controls.Add(chkBecado);
            Controls.Add(cmbEstadoCivil);
            Controls.Add(label5);
            Controls.Add(rbFemenino);
            Controls.Add(rbMasculino);
            Controls.Add(label4);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtApellidos);
            Controls.Add(label3);
            Controls.Add(txtNombres);
            Controls.Add(label2);
            Controls.Add(txtCedula);
            Controls.Add(label1);
            Name = "frmEstudiante";
            StartPosition = FormStartPosition.CenterScreen;
            Text = ".:: Mantenimiento de Estudiante ::.";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCedula;
        private TextBox txtNombres;
        private Label label2;
        private TextBox txtApellidos;
        private Label label3;
        private DateTimePicker dtpFechaNacimiento;
        private Label label4;
        private RadioButton rbMasculino;
        private RadioButton rbFemenino;
        private Label label5;
        private ComboBox cmbEstadoCivil;
        private CheckBox chkBecado;
        private TextBox txtDireccion;
        private ComboBox cmbCarrera;
        private TextBox txtPension;
        private ComboBox cmbSemestre;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button btnNuevo;
        private Button btnGrabar;
        private Button btnConsultar;
        private Button btnEliminar;
        private Button btnSalir;
        private Label label11;
    }
}
