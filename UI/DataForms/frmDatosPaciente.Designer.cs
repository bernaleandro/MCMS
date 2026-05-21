namespace UI
{
    partial class frmDatosPaciente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txbIDPaciente = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txbEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txbDocumento = new Guna.UI2.WinForms.Guna2TextBox();
            this.txbApellido = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txbNombre = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.btnSexoO = new Guna.UI2.WinForms.Guna2Button();
            this.btnSexoM = new Guna.UI2.WinForms.Guna2Button();
            this.btnSexoF = new Guna.UI2.WinForms.Guna2Button();
            this.lbl5 = new System.Windows.Forms.Label();
            this.txbTelefono = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlFicha = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvDatos = new Guna.UI2.WinForms.Guna2DataGridView();
            this.IDObservacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDFicha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAgregarObservacion = new Guna.UI2.WinForms.Guna2Button();
            this.lbl14 = new System.Windows.Forms.Label();
            this.txbNombreObservacion = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbTipo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lbl13 = new System.Windows.Forms.Label();
            this.txbIDFicha = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbSangre = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lbl12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lbl11 = new System.Windows.Forms.Label();
            this.txbPeso = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl10 = new System.Windows.Forms.Label();
            this.txbAltura = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl9 = new System.Windows.Forms.Label();
            this.pnlObservacion = new Guna.UI2.WinForms.Guna2Panel();
            this.btnEliminarObservacion = new Guna.UI2.WinForms.Guna2Button();
            this.txbIDObservacion = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl15 = new System.Windows.Forms.Label();
            this.lblObservacion = new System.Windows.Forms.Label();
            this.pnlErrorObservacion = new Guna.UI2.WinForms.Guna2Panel();
            this.iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            this.lbl17 = new System.Windows.Forms.Label();
            this.lbl6 = new System.Windows.Forms.Label();
            this.txbCalle = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl7 = new System.Windows.Forms.Label();
            this.txbLocalidad = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl16 = new System.Windows.Forms.Label();
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.pnlError = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl8 = new System.Windows.Forms.Label();
            this.cmbObraSocial = new Guna.UI2.WinForms.Guna2ComboBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnSalir = new Guna.UI2.WinForms.Guna2Button();
            this.btnAplicar = new Guna.UI2.WinForms.Guna2Button();
            this.icoErrorDocumento = new FontAwesome.Sharp.IconPictureBox();
            this.ttpGlobo = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.pnlFicha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.pnlObservacion.SuspendLayout();
            this.pnlErrorObservacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            this.pnlError.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icoErrorDocumento)).BeginInit();
            this.SuspendLayout();
            // 
            // txbIDPaciente
            // 
            this.txbIDPaciente.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbIDPaciente.DefaultText = "0";
            this.txbIDPaciente.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbIDPaciente.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbIDPaciente.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbIDPaciente.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbIDPaciente.FillColor = System.Drawing.Color.IndianRed;
            this.txbIDPaciente.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbIDPaciente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbIDPaciente.ForeColor = System.Drawing.Color.Black;
            this.txbIDPaciente.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbIDPaciente.Location = new System.Drawing.Point(122, 524);
            this.txbIDPaciente.Name = "txbIDPaciente";
            this.txbIDPaciente.PasswordChar = '\0';
            this.txbIDPaciente.PlaceholderText = "";
            this.txbIDPaciente.SelectedText = "";
            this.txbIDPaciente.Size = new System.Drawing.Size(40, 36);
            this.txbIDPaciente.TabIndex = 84;
            this.txbIDPaciente.Visible = false;
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl3.Location = new System.Drawing.Point(186, 138);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(136, 19);
            this.lbl3.TabIndex = 49;
            this.lbl3.Text = "Correo Electronico";
            // 
            // txbEmail
            // 
            this.txbEmail.Animated = true;
            this.txbEmail.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbEmail.AutoRoundedCorners = true;
            this.txbEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbEmail.BorderRadius = 17;
            this.txbEmail.CausesValidation = false;
            this.txbEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbEmail.DefaultText = "";
            this.txbEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbEmail.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbEmail.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbEmail.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbEmail.IconLeft = global::UI.Properties.Resources.email;
            this.txbEmail.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbEmail.Location = new System.Drawing.Point(189, 160);
            this.txbEmail.Name = "txbEmail";
            this.txbEmail.PasswordChar = '\0';
            this.txbEmail.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbEmail.PlaceholderText = "username@email.com";
            this.txbEmail.SelectedText = "";
            this.txbEmail.Size = new System.Drawing.Size(303, 36);
            this.txbEmail.TabIndex = 50;
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl4.Location = new System.Drawing.Point(187, 207);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(170, 19);
            this.lbl4.TabIndex = 55;
            this.lbl4.Text = "Numero de Documento";
            // 
            // txbDocumento
            // 
            this.txbDocumento.Animated = true;
            this.txbDocumento.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbDocumento.AutoRoundedCorners = true;
            this.txbDocumento.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbDocumento.BorderRadius = 17;
            this.txbDocumento.CausesValidation = false;
            this.txbDocumento.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbDocumento.DefaultText = "";
            this.txbDocumento.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbDocumento.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbDocumento.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbDocumento.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbDocumento.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbDocumento.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDocumento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbDocumento.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDocumento.IconLeft = global::UI.Properties.Resources.email;
            this.txbDocumento.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbDocumento.Location = new System.Drawing.Point(190, 229);
            this.txbDocumento.Name = "txbDocumento";
            this.txbDocumento.PasswordChar = '\0';
            this.txbDocumento.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbDocumento.PlaceholderText = "12.345.678";
            this.txbDocumento.SelectedText = "";
            this.txbDocumento.Size = new System.Drawing.Size(303, 36);
            this.txbDocumento.TabIndex = 56;
            this.txbDocumento.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbDocumento_KeyPress);
            // 
            // txbApellido
            // 
            this.txbApellido.Animated = true;
            this.txbApellido.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbApellido.AutoRoundedCorners = true;
            this.txbApellido.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbApellido.BorderRadius = 17;
            this.txbApellido.CausesValidation = false;
            this.txbApellido.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbApellido.DefaultText = "";
            this.txbApellido.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbApellido.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbApellido.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbApellido.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbApellido.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbApellido.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbApellido.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbApellido.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbApellido.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbApellido.Location = new System.Drawing.Point(344, 46);
            this.txbApellido.Name = "txbApellido";
            this.txbApellido.PasswordChar = '\0';
            this.txbApellido.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbApellido.PlaceholderText = "";
            this.txbApellido.SelectedText = "";
            this.txbApellido.Size = new System.Drawing.Size(150, 36);
            this.txbApellido.TabIndex = 54;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl1.Location = new System.Drawing.Point(185, 24);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(65, 19);
            this.lbl1.TabIndex = 51;
            this.lbl1.Text = "Nombre";
            // 
            // txbNombre
            // 
            this.txbNombre.Animated = true;
            this.txbNombre.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbNombre.AutoRoundedCorners = true;
            this.txbNombre.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbNombre.BorderRadius = 17;
            this.txbNombre.CausesValidation = false;
            this.txbNombre.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbNombre.DefaultText = "";
            this.txbNombre.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbNombre.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbNombre.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbNombre.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbNombre.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbNombre.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbNombre.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbNombre.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbNombre.Location = new System.Drawing.Point(188, 46);
            this.txbNombre.Name = "txbNombre";
            this.txbNombre.PasswordChar = '\0';
            this.txbNombre.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbNombre.PlaceholderText = "";
            this.txbNombre.SelectedText = "";
            this.txbNombre.Size = new System.Drawing.Size(147, 36);
            this.txbNombre.TabIndex = 52;
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl2.Location = new System.Drawing.Point(341, 24);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(66, 19);
            this.lbl2.TabIndex = 53;
            this.lbl2.Text = "Apellido";
            // 
            // btnSexoO
            // 
            this.btnSexoO.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnSexoO.BorderRadius = 15;
            this.btnSexoO.BorderThickness = 3;
            this.btnSexoO.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSexoO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSexoO.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSexoO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSexoO.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnSexoO.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSexoO.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSexoO.Location = new System.Drawing.Point(419, 94);
            this.btnSexoO.Name = "btnSexoO";
            this.btnSexoO.Size = new System.Drawing.Size(75, 33);
            this.btnSexoO.TabIndex = 65;
            this.btnSexoO.Text = "Otro";
            this.btnSexoO.Click += new System.EventHandler(this.btnSexoO_Click);
            // 
            // btnSexoM
            // 
            this.btnSexoM.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.btnSexoM.BorderRadius = 15;
            this.btnSexoM.BorderThickness = 3;
            this.btnSexoM.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSexoM.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSexoM.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSexoM.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSexoM.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnSexoM.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSexoM.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnSexoM.Location = new System.Drawing.Point(185, 94);
            this.btnSexoM.Name = "btnSexoM";
            this.btnSexoM.Size = new System.Drawing.Size(116, 33);
            this.btnSexoM.TabIndex = 63;
            this.btnSexoM.Text = "Masculino";
            this.btnSexoM.Click += new System.EventHandler(this.btnSexoM_Click);
            // 
            // btnSexoF
            // 
            this.btnSexoF.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSexoF.BorderRadius = 15;
            this.btnSexoF.BorderThickness = 3;
            this.btnSexoF.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSexoF.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSexoF.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSexoF.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSexoF.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnSexoF.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSexoF.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.btnSexoF.Location = new System.Drawing.Point(307, 94);
            this.btnSexoF.Name = "btnSexoF";
            this.btnSexoF.Size = new System.Drawing.Size(106, 33);
            this.btnSexoF.TabIndex = 64;
            this.btnSexoF.Text = "Femenino";
            this.btnSexoF.Click += new System.EventHandler(this.btnSexoF_Click);
            // 
            // lbl5
            // 
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl5.Location = new System.Drawing.Point(187, 277);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(148, 19);
            this.lbl5.TabIndex = 85;
            this.lbl5.Text = "Numero de telefono\r\n";
            // 
            // txbTelefono
            // 
            this.txbTelefono.Animated = true;
            this.txbTelefono.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbTelefono.AutoRoundedCorners = true;
            this.txbTelefono.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbTelefono.BorderRadius = 17;
            this.txbTelefono.CausesValidation = false;
            this.txbTelefono.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbTelefono.DefaultText = "";
            this.txbTelefono.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbTelefono.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbTelefono.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbTelefono.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbTelefono.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbTelefono.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbTelefono.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbTelefono.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbTelefono.IconLeft = global::UI.Properties.Resources.email;
            this.txbTelefono.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbTelefono.Location = new System.Drawing.Point(190, 299);
            this.txbTelefono.Name = "txbTelefono";
            this.txbTelefono.PasswordChar = '\0';
            this.txbTelefono.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbTelefono.PlaceholderText = "11 2345-6789";
            this.txbTelefono.SelectedText = "";
            this.txbTelefono.Size = new System.Drawing.Size(303, 36);
            this.txbTelefono.TabIndex = 86;
            this.txbTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbTelefono_KeyPress);
            // 
            // pnlFicha
            // 
            this.pnlFicha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.pnlFicha.BorderRadius = 30;
            this.pnlFicha.Controls.Add(this.dgvDatos);
            this.pnlFicha.Controls.Add(this.btnAgregarObservacion);
            this.pnlFicha.Controls.Add(this.lbl14);
            this.pnlFicha.Controls.Add(this.txbNombreObservacion);
            this.pnlFicha.Controls.Add(this.cmbTipo);
            this.pnlFicha.Controls.Add(this.lbl13);
            this.pnlFicha.Controls.Add(this.txbIDFicha);
            this.pnlFicha.Controls.Add(this.cmbSangre);
            this.pnlFicha.Controls.Add(this.lbl12);
            this.pnlFicha.Controls.Add(this.label10);
            this.pnlFicha.Controls.Add(this.label9);
            this.pnlFicha.Controls.Add(this.lbl11);
            this.pnlFicha.Controls.Add(this.txbPeso);
            this.pnlFicha.Controls.Add(this.lbl10);
            this.pnlFicha.Controls.Add(this.txbAltura);
            this.pnlFicha.Controls.Add(this.lbl9);
            this.pnlFicha.Controls.Add(this.pnlObservacion);
            this.pnlFicha.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.pnlFicha.Location = new System.Drawing.Point(524, 26);
            this.pnlFicha.Name = "pnlFicha";
            this.pnlFicha.Size = new System.Drawing.Size(603, 534);
            this.pnlFicha.TabIndex = 87;
            // 
            // dgvDatos
            // 
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToResizeRows = false;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvDatos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvDatos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(237)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(237)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgvDatos.ColumnHeadersHeight = 30;
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDObservacion,
            this.Tipo,
            this.Nombre,
            this.IDFicha});
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDatos.DefaultCellStyle = dataGridViewCellStyle15;
            this.dgvDatos.GridColor = System.Drawing.Color.PaleTurquoise;
            this.dgvDatos.Location = new System.Drawing.Point(0, 273);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDatos.RowHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvDatos.RowHeadersVisible = false;
            this.dgvDatos.RowTemplate.Height = 25;
            this.dgvDatos.Size = new System.Drawing.Size(603, 163);
            this.dgvDatos.TabIndex = 105;
            this.dgvDatos.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDatos.ThemeStyle.AlternatingRowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDatos.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgvDatos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDatos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvDatos.ThemeStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.dgvDatos.ThemeStyle.GridColor = System.Drawing.Color.PaleTurquoise;
            this.dgvDatos.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvDatos.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDatos.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDatos.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDatos.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDatos.ThemeStyle.HeaderStyle.Height = 30;
            this.dgvDatos.ThemeStyle.ReadOnly = false;
            this.dgvDatos.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.Aqua;
            this.dgvDatos.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDatos.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDatos.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvDatos.ThemeStyle.RowsStyle.Height = 25;
            this.dgvDatos.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDatos.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDatos_CellContentClick);
            // 
            // IDObservacion
            // 
            this.IDObservacion.HeaderText = "IDObservacion";
            this.IDObservacion.Name = "IDObservacion";
            this.IDObservacion.ReadOnly = true;
            this.IDObservacion.Visible = false;
            // 
            // Tipo
            // 
            this.Tipo.HeaderText = "Tipo";
            this.Tipo.Name = "Tipo";
            this.Tipo.ReadOnly = true;
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.ReadOnly = true;
            // 
            // IDFicha
            // 
            this.IDFicha.HeaderText = "IDFicha";
            this.IDFicha.Name = "IDFicha";
            this.IDFicha.ReadOnly = true;
            this.IDFicha.Visible = false;
            // 
            // btnAgregarObservacion
            // 
            this.btnAgregarObservacion.Animated = true;
            this.btnAgregarObservacion.AutoRoundedCorners = true;
            this.btnAgregarObservacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnAgregarObservacion.BorderColor = System.Drawing.Color.LightGray;
            this.btnAgregarObservacion.BorderRadius = 25;
            this.btnAgregarObservacion.CustomBorderColor = System.Drawing.Color.Green;
            this.btnAgregarObservacion.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarObservacion.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAgregarObservacion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAgregarObservacion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAgregarObservacion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnAgregarObservacion.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAgregarObservacion.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarObservacion.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnAgregarObservacion.Location = new System.Drawing.Point(319, 200);
            this.btnAgregarObservacion.Name = "btnAgregarObservacion";
            this.btnAgregarObservacion.Size = new System.Drawing.Size(260, 53);
            this.btnAgregarObservacion.TabIndex = 100;
            this.btnAgregarObservacion.Text = "Agregar Observacion";
            this.btnAgregarObservacion.Click += new System.EventHandler(this.btnAgregarObservacion_Click);
            // 
            // lbl14
            // 
            this.lbl14.AutoSize = true;
            this.lbl14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl14.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl14.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl14.Location = new System.Drawing.Point(27, 195);
            this.lbl14.Name = "lbl14";
            this.lbl14.Size = new System.Drawing.Size(189, 19);
            this.lbl14.TabIndex = 103;
            this.lbl14.Text = "Nombre de la observacion";
            // 
            // txbNombreObservacion
            // 
            this.txbNombreObservacion.Animated = true;
            this.txbNombreObservacion.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbNombreObservacion.AutoRoundedCorners = true;
            this.txbNombreObservacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.txbNombreObservacion.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbNombreObservacion.BorderRadius = 17;
            this.txbNombreObservacion.CausesValidation = false;
            this.txbNombreObservacion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbNombreObservacion.DefaultText = "";
            this.txbNombreObservacion.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbNombreObservacion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbNombreObservacion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbNombreObservacion.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbNombreObservacion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbNombreObservacion.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbNombreObservacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbNombreObservacion.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbNombreObservacion.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbNombreObservacion.Location = new System.Drawing.Point(30, 217);
            this.txbNombreObservacion.Name = "txbNombreObservacion";
            this.txbNombreObservacion.PasswordChar = '\0';
            this.txbNombreObservacion.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbNombreObservacion.PlaceholderText = "";
            this.txbNombreObservacion.SelectedText = "";
            this.txbNombreObservacion.Size = new System.Drawing.Size(256, 36);
            this.txbNombreObservacion.TabIndex = 104;
            // 
            // cmbTipo
            // 
            this.cmbTipo.BackColor = System.Drawing.Color.Transparent;
            this.cmbTipo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbTipo.BorderRadius = 17;
            this.cmbTipo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbTipo.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTipo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipo.ForeColor = System.Drawing.Color.Silver;
            this.cmbTipo.ItemHeight = 30;
            this.cmbTipo.Items.AddRange(new object[] {
            "Alergia",
            "Operacion",
            "Enfermedad",
            "Medicamento"});
            this.cmbTipo.Location = new System.Drawing.Point(143, 146);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(143, 36);
            this.cmbTipo.TabIndex = 102;
            this.cmbTipo.SelectionChangeCommitted += new System.EventHandler(this.cmbTipo_SelectionChangeCommitted);
            // 
            // lbl13
            // 
            this.lbl13.AutoSize = true;
            this.lbl13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl13.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl13.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl13.Location = new System.Drawing.Point(26, 155);
            this.lbl13.Name = "lbl13";
            this.lbl13.Size = new System.Drawing.Size(94, 19);
            this.lbl13.TabIndex = 101;
            this.lbl13.Text = "Observacion";
            // 
            // txbIDFicha
            // 
            this.txbIDFicha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbIDFicha.DefaultText = "0";
            this.txbIDFicha.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbIDFicha.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbIDFicha.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbIDFicha.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbIDFicha.FillColor = System.Drawing.Color.IndianRed;
            this.txbIDFicha.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbIDFicha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbIDFicha.ForeColor = System.Drawing.Color.Black;
            this.txbIDFicha.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbIDFicha.Location = new System.Drawing.Point(539, 20);
            this.txbIDFicha.Name = "txbIDFicha";
            this.txbIDFicha.PasswordChar = '\0';
            this.txbIDFicha.PlaceholderText = "";
            this.txbIDFicha.SelectedText = "";
            this.txbIDFicha.Size = new System.Drawing.Size(40, 36);
            this.txbIDFicha.TabIndex = 100;
            this.txbIDFicha.Visible = false;
            // 
            // cmbSangre
            // 
            this.cmbSangre.BackColor = System.Drawing.Color.Transparent;
            this.cmbSangre.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbSangre.BorderRadius = 17;
            this.cmbSangre.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSangre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSangre.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbSangre.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSangre.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSangre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSangre.ForeColor = System.Drawing.Color.Silver;
            this.cmbSangre.ItemHeight = 30;
            this.cmbSangre.Items.AddRange(new object[] {
            "A postivo (A+)",
            "A negativo (A-)",
            "B positivo (B+)",
            "B negativo (B-)",
            "AB positivo (AB+)",
            "AB negativo (AB-)",
            "O positivo (O+)",
            "O negativo (O-)"});
            this.cmbSangre.Location = new System.Drawing.Point(426, 79);
            this.cmbSangre.Name = "cmbSangre";
            this.cmbSangre.Size = new System.Drawing.Size(143, 36);
            this.cmbSangre.TabIndex = 98;
            // 
            // lbl12
            // 
            this.lbl12.AutoSize = true;
            this.lbl12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl12.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl12.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl12.Location = new System.Drawing.Point(309, 88);
            this.lbl12.Name = "lbl12";
            this.lbl12.Size = new System.Drawing.Size(111, 19);
            this.lbl12.TabIndex = 97;
            this.lbl12.Text = "Tipo de Sangre";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.label10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Gray;
            this.label10.Location = new System.Drawing.Point(261, 90);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(25, 19);
            this.label10.TabIndex = 96;
            this.label10.Text = "kg";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.label9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Gray;
            this.label9.Location = new System.Drawing.Point(112, 90);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(22, 19);
            this.label9.TabIndex = 95;
            this.label9.Text = "m";
            // 
            // lbl11
            // 
            this.lbl11.AutoSize = true;
            this.lbl11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl11.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl11.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl11.Location = new System.Drawing.Point(169, 57);
            this.lbl11.Name = "lbl11";
            this.lbl11.Size = new System.Drawing.Size(41, 19);
            this.lbl11.TabIndex = 94;
            this.lbl11.Text = "Peso";
            // 
            // txbPeso
            // 
            this.txbPeso.Animated = true;
            this.txbPeso.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbPeso.AutoRoundedCorners = true;
            this.txbPeso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.txbPeso.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbPeso.BorderRadius = 17;
            this.txbPeso.CausesValidation = false;
            this.txbPeso.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbPeso.DefaultText = "";
            this.txbPeso.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbPeso.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbPeso.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbPeso.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbPeso.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbPeso.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbPeso.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbPeso.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbPeso.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbPeso.Location = new System.Drawing.Point(173, 79);
            this.txbPeso.Name = "txbPeso";
            this.txbPeso.PasswordChar = '\0';
            this.txbPeso.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbPeso.PlaceholderText = "70";
            this.txbPeso.SelectedText = "";
            this.txbPeso.Size = new System.Drawing.Size(82, 36);
            this.txbPeso.TabIndex = 93;
            this.txbPeso.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbPeso_KeyPress);
            // 
            // lbl10
            // 
            this.lbl10.AutoSize = true;
            this.lbl10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl10.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl10.Location = new System.Drawing.Point(22, 57);
            this.lbl10.Name = "lbl10";
            this.lbl10.Size = new System.Drawing.Size(52, 19);
            this.lbl10.TabIndex = 92;
            this.lbl10.Text = "Altura\r\n";
            // 
            // txbAltura
            // 
            this.txbAltura.Animated = true;
            this.txbAltura.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbAltura.AutoRoundedCorners = true;
            this.txbAltura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.txbAltura.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbAltura.BorderRadius = 17;
            this.txbAltura.CausesValidation = false;
            this.txbAltura.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbAltura.DefaultText = "";
            this.txbAltura.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbAltura.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbAltura.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbAltura.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbAltura.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbAltura.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbAltura.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbAltura.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbAltura.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbAltura.Location = new System.Drawing.Point(26, 79);
            this.txbAltura.Name = "txbAltura";
            this.txbAltura.PasswordChar = '\0';
            this.txbAltura.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbAltura.PlaceholderText = "1,70";
            this.txbAltura.SelectedText = "";
            this.txbAltura.Size = new System.Drawing.Size(82, 36);
            this.txbAltura.TabIndex = 88;
            this.txbAltura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbAltura_KeyPress);
            // 
            // lbl9
            // 
            this.lbl9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl9.ForeColor = System.Drawing.Color.Gray;
            this.lbl9.Location = new System.Drawing.Point(30, 20);
            this.lbl9.Name = "lbl9";
            this.lbl9.Size = new System.Drawing.Size(549, 19);
            this.lbl9.TabIndex = 88;
            this.lbl9.Text = "Ficha Medica del Paciente";
            this.lbl9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlObservacion
            // 
            this.pnlObservacion.Controls.Add(this.btnEliminarObservacion);
            this.pnlObservacion.Controls.Add(this.txbIDObservacion);
            this.pnlObservacion.Controls.Add(this.lbl15);
            this.pnlObservacion.Controls.Add(this.lblObservacion);
            this.pnlObservacion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.pnlObservacion.Location = new System.Drawing.Point(13, 454);
            this.pnlObservacion.Name = "pnlObservacion";
            this.pnlObservacion.Size = new System.Drawing.Size(574, 68);
            this.pnlObservacion.TabIndex = 110;
            this.pnlObservacion.Visible = false;
            // 
            // btnEliminarObservacion
            // 
            this.btnEliminarObservacion.Animated = true;
            this.btnEliminarObservacion.AutoRoundedCorners = true;
            this.btnEliminarObservacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnEliminarObservacion.BorderColor = System.Drawing.Color.LightGray;
            this.btnEliminarObservacion.BorderRadius = 25;
            this.btnEliminarObservacion.CustomBorderColor = System.Drawing.Color.Green;
            this.btnEliminarObservacion.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEliminarObservacion.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEliminarObservacion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEliminarObservacion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEliminarObservacion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnEliminarObservacion.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnEliminarObservacion.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarObservacion.ForeColor = System.Drawing.Color.Firebrick;
            this.btnEliminarObservacion.Location = new System.Drawing.Point(300, 7);
            this.btnEliminarObservacion.Name = "btnEliminarObservacion";
            this.btnEliminarObservacion.Size = new System.Drawing.Size(260, 53);
            this.btnEliminarObservacion.TabIndex = 106;
            this.btnEliminarObservacion.Text = "Eliminar Observacion";
            this.btnEliminarObservacion.Click += new System.EventHandler(this.btnEliminarObservacion_Click);
            // 
            // txbIDObservacion
            // 
            this.txbIDObservacion.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbIDObservacion.DefaultText = "0";
            this.txbIDObservacion.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbIDObservacion.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbIDObservacion.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbIDObservacion.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbIDObservacion.FillColor = System.Drawing.Color.IndianRed;
            this.txbIDObservacion.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbIDObservacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbIDObservacion.ForeColor = System.Drawing.Color.Black;
            this.txbIDObservacion.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbIDObservacion.Location = new System.Drawing.Point(252, 15);
            this.txbIDObservacion.Name = "txbIDObservacion";
            this.txbIDObservacion.PasswordChar = '\0';
            this.txbIDObservacion.PlaceholderText = "";
            this.txbIDObservacion.SelectedText = "";
            this.txbIDObservacion.Size = new System.Drawing.Size(40, 36);
            this.txbIDObservacion.TabIndex = 109;
            this.txbIDObservacion.Visible = false;
            // 
            // lbl15
            // 
            this.lbl15.AutoSize = true;
            this.lbl15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl15.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl15.ForeColor = System.Drawing.Color.Gray;
            this.lbl15.Location = new System.Drawing.Point(13, 13);
            this.lbl15.Name = "lbl15";
            this.lbl15.Size = new System.Drawing.Size(103, 19);
            this.lbl15.TabIndex = 108;
            this.lbl15.Text = "Seleccionado:";
            // 
            // lblObservacion
            // 
            this.lblObservacion.AutoSize = true;
            this.lblObservacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lblObservacion.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObservacion.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lblObservacion.Location = new System.Drawing.Point(14, 32);
            this.lblObservacion.Name = "lblObservacion";
            this.lblObservacion.Size = new System.Drawing.Size(75, 19);
            this.lblObservacion.TabIndex = 107;
            this.lblObservacion.Text = "{nombre}";
            // 
            // pnlErrorObservacion
            // 
            this.pnlErrorObservacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.pnlErrorObservacion.Controls.Add(this.iconPictureBox2);
            this.pnlErrorObservacion.Controls.Add(this.lbl17);
            this.pnlErrorObservacion.Location = new System.Drawing.Point(630, 172);
            this.pnlErrorObservacion.Name = "pnlErrorObservacion";
            this.pnlErrorObservacion.Size = new System.Drawing.Size(399, 194);
            this.pnlErrorObservacion.TabIndex = 98;
            // 
            // iconPictureBox2
            // 
            this.iconPictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.iconPictureBox2.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.BookMedical;
            this.iconPictureBox2.IconColor = System.Drawing.Color.PaleTurquoise;
            this.iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox2.IconSize = 106;
            this.iconPictureBox2.Location = new System.Drawing.Point(145, 35);
            this.iconPictureBox2.Name = "iconPictureBox2";
            this.iconPictureBox2.Size = new System.Drawing.Size(108, 106);
            this.iconPictureBox2.TabIndex = 96;
            this.iconPictureBox2.TabStop = false;
            // 
            // lbl17
            // 
            this.lbl17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.lbl17.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl17.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl17.Location = new System.Drawing.Point(81, 144);
            this.lbl17.Name = "lbl17";
            this.lbl17.Size = new System.Drawing.Size(234, 38);
            this.lbl17.TabIndex = 106;
            this.lbl17.Text = "Las observaciones solo se aplican a pacientes ya registrados";
            this.lbl17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl6
            // 
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl6.Location = new System.Drawing.Point(188, 353);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(113, 19);
            this.lbl6.TabIndex = 88;
            this.lbl6.Text = "Calle y Numero";
            // 
            // txbCalle
            // 
            this.txbCalle.Animated = true;
            this.txbCalle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbCalle.AutoRoundedCorners = true;
            this.txbCalle.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbCalle.BorderRadius = 17;
            this.txbCalle.CausesValidation = false;
            this.txbCalle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbCalle.DefaultText = "";
            this.txbCalle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbCalle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbCalle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbCalle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbCalle.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbCalle.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbCalle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbCalle.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbCalle.IconLeft = global::UI.Properties.Resources.email;
            this.txbCalle.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbCalle.Location = new System.Drawing.Point(191, 375);
            this.txbCalle.Name = "txbCalle";
            this.txbCalle.PasswordChar = '\0';
            this.txbCalle.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbCalle.PlaceholderText = "Madrid 912";
            this.txbCalle.SelectedText = "";
            this.txbCalle.Size = new System.Drawing.Size(303, 36);
            this.txbCalle.TabIndex = 89;
            // 
            // lbl7
            // 
            this.lbl7.AutoSize = true;
            this.lbl7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl7.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl7.Location = new System.Drawing.Point(189, 426);
            this.lbl7.Name = "lbl7";
            this.lbl7.Size = new System.Drawing.Size(74, 19);
            this.lbl7.TabIndex = 90;
            this.lbl7.Text = "Localidad";
            // 
            // txbLocalidad
            // 
            this.txbLocalidad.Animated = true;
            this.txbLocalidad.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbLocalidad.AutoRoundedCorners = true;
            this.txbLocalidad.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbLocalidad.BorderRadius = 17;
            this.txbLocalidad.CausesValidation = false;
            this.txbLocalidad.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbLocalidad.DefaultText = "";
            this.txbLocalidad.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbLocalidad.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbLocalidad.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbLocalidad.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbLocalidad.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbLocalidad.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbLocalidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbLocalidad.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbLocalidad.IconLeft = global::UI.Properties.Resources.email;
            this.txbLocalidad.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbLocalidad.Location = new System.Drawing.Point(192, 448);
            this.txbLocalidad.Name = "txbLocalidad";
            this.txbLocalidad.PasswordChar = '\0';
            this.txbLocalidad.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbLocalidad.PlaceholderText = "Lomas de Zamora";
            this.txbLocalidad.SelectedText = "";
            this.txbLocalidad.Size = new System.Drawing.Size(303, 36);
            this.txbLocalidad.TabIndex = 91;
            // 
            // lbl16
            // 
            this.lbl16.AutoSize = true;
            this.lbl16.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl16.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl16.Location = new System.Drawing.Point(49, 9);
            this.lbl16.Name = "lbl16";
            this.lbl16.Size = new System.Drawing.Size(182, 19);
            this.lbl16.TabIndex = 95;
            this.lbl16.Text = "Complete todos los datos";
            // 
            // iconPictureBox1
            // 
            this.iconPictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.iconPictureBox1.ForeColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.iconPictureBox1.IconColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox1.IconSize = 35;
            this.iconPictureBox1.Location = new System.Drawing.Point(11, 4);
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.Size = new System.Drawing.Size(32, 32);
            this.iconPictureBox1.TabIndex = 96;
            this.iconPictureBox1.TabStop = false;
            // 
            // pnlError
            // 
            this.pnlError.Controls.Add(this.iconPictureBox1);
            this.pnlError.Controls.Add(this.lbl16);
            this.pnlError.Location = new System.Drawing.Point(721, 615);
            this.pnlError.Name = "pnlError";
            this.pnlError.Size = new System.Drawing.Size(240, 36);
            this.pnlError.TabIndex = 97;
            this.pnlError.Visible = false;
            // 
            // lbl8
            // 
            this.lbl8.AutoSize = true;
            this.lbl8.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl8.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl8.Location = new System.Drawing.Point(189, 502);
            this.lbl8.Name = "lbl8";
            this.lbl8.Size = new System.Drawing.Size(87, 19);
            this.lbl8.TabIndex = 98;
            this.lbl8.Text = "Obra Social";
            // 
            // cmbObraSocial
            // 
            this.cmbObraSocial.BackColor = System.Drawing.Color.Transparent;
            this.cmbObraSocial.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbObraSocial.BorderRadius = 17;
            this.cmbObraSocial.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbObraSocial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbObraSocial.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbObraSocial.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObraSocial.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbObraSocial.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbObraSocial.ForeColor = System.Drawing.Color.Silver;
            this.cmbObraSocial.ItemHeight = 30;
            this.cmbObraSocial.Items.AddRange(new object[] {
            "Sin Obra Social",
            "Sancor Salud",
            "Plan de Salud del Hospital Austral",
            "OMINT",
            "Cobertura médica sin cuota mensual aprovechando los aportes del recibo de sueldo",
            "Prepaga para mayores de 60 años",
            "ACA Salud",
            "Accord Salud",
            "Alta Salud",
            "Amur Medicina Prepaga",
            "Apres Salud",
            "Bristol Medicine",
            "Casa Salud",
            "CEMIC",
            "Centro Médico Pueyrredón",
            "Cobermed",
            "Cobertec",
            "ENSALUD",
            "Federada Salud",
            "FEMÉDICA",
            "Galeno",
            "GEA Cobertura de Salud",
            "Hominis",
            "Hospital Alemán Plan de Salud",
            "Hospital Británico Plan de Salud",
            "Hospital Italiano Plan de Salud",
            "Medical’s",
            "Medifé",
            "Medicus",
            "Nivel Salud",
            "Nobis Salud",
            "OSDE",
            "Parque Salud",
            "PREMEDIC",
            "Prevención Salud",
            "Red Argentina de Sanatorios",
            "SAMI Salud",
            "Staff Médico",
            "Swiss Medical",
            "Tarjeta de Beneficios",
            "UAI Salud",
            "William Hope Salud"});
            this.cmbObraSocial.Location = new System.Drawing.Point(193, 524);
            this.cmbObraSocial.Name = "cmbObraSocial";
            this.cmbObraSocial.Size = new System.Drawing.Size(299, 36);
            this.cmbObraSocial.TabIndex = 99;
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnSalir.BorderRadius = 20;
            this.btnSalir.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSalir.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSalir.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSalir.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSalir.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnSalir.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnSalir.Location = new System.Drawing.Point(320, 657);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(209, 70);
            this.btnSalir.TabIndex = 146;
            this.btnSalir.Text = "Volver a Pacientes";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnAplicar
            // 
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnAplicar.BorderRadius = 20;
            this.btnAplicar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAplicar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAplicar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAplicar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAplicar.FillColor = System.Drawing.Color.PaleTurquoise;
            this.btnAplicar.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAplicar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnAplicar.Location = new System.Drawing.Point(535, 657);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(426, 70);
            this.btnAplicar.TabIndex = 145;
            this.btnAplicar.Text = "Registrar Paciente";
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            // 
            // icoErrorDocumento
            // 
            this.icoErrorDocumento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoErrorDocumento.ForeColor = System.Drawing.Color.Firebrick;
            this.icoErrorDocumento.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.icoErrorDocumento.IconColor = System.Drawing.Color.Firebrick;
            this.icoErrorDocumento.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoErrorDocumento.IconSize = 35;
            this.icoErrorDocumento.Location = new System.Drawing.Point(152, 233);
            this.icoErrorDocumento.Name = "icoErrorDocumento";
            this.icoErrorDocumento.Size = new System.Drawing.Size(32, 32);
            this.icoErrorDocumento.TabIndex = 96;
            this.icoErrorDocumento.TabStop = false;
            this.ttpGlobo.SetToolTip(this.icoErrorDocumento, "Ya existe un usuario con \r\neste numero de documento");
            this.icoErrorDocumento.Visible = false;
            // 
            // ttpGlobo
            // 
            this.ttpGlobo.AllowLinksHandling = true;
            this.ttpGlobo.BackColor = System.Drawing.Color.Firebrick;
            this.ttpGlobo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ttpGlobo.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ttpGlobo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ttpGlobo.MaximumSize = new System.Drawing.Size(0, 0);
            // 
            // frmDatosPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1280, 755);
            this.Controls.Add(this.pnlFicha);
            this.Controls.Add(this.icoErrorDocumento);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.txbIDPaciente);
            this.Controls.Add(this.lbl8);
            this.Controls.Add(this.lbl7);
            this.Controls.Add(this.txbLocalidad);
            this.Controls.Add(this.lbl6);
            this.Controls.Add(this.txbCalle);
            this.Controls.Add(this.lbl5);
            this.Controls.Add(this.txbTelefono);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.txbApellido);
            this.Controls.Add(this.txbEmail);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.txbNombre);
            this.Controls.Add(this.txbDocumento);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.btnSexoO);
            this.Controls.Add(this.btnSexoM);
            this.Controls.Add(this.btnSexoF);
            this.Controls.Add(this.pnlError);
            this.Controls.Add(this.cmbObraSocial);
            this.Controls.Add(this.pnlErrorObservacion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDatosPaciente";
            this.Text = "frmDatosPaciente";
            this.Load += new System.EventHandler(this.frmDatosPaciente_Load);
            this.pnlFicha.ResumeLayout(false);
            this.pnlFicha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.pnlObservacion.ResumeLayout(false);
            this.pnlObservacion.PerformLayout();
            this.pnlErrorObservacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            this.pnlError.ResumeLayout(false);
            this.pnlError.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icoErrorDocumento)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txbIDPaciente;
        private System.Windows.Forms.Label lbl3;
        private Guna.UI2.WinForms.Guna2TextBox txbEmail;
        private System.Windows.Forms.Label lbl4;
        private Guna.UI2.WinForms.Guna2TextBox txbDocumento;
        private Guna.UI2.WinForms.Guna2TextBox txbApellido;
        private System.Windows.Forms.Label lbl1;
        private Guna.UI2.WinForms.Guna2TextBox txbNombre;
        private System.Windows.Forms.Label lbl2;
        private Guna.UI2.WinForms.Guna2Button btnSexoO;
        private Guna.UI2.WinForms.Guna2Button btnSexoM;
        private Guna.UI2.WinForms.Guna2Button btnSexoF;
        private System.Windows.Forms.Label lbl5;
        private Guna.UI2.WinForms.Guna2TextBox txbTelefono;
        private Guna.UI2.WinForms.Guna2Panel pnlFicha;
        private System.Windows.Forms.Label lbl12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbl11;
        private Guna.UI2.WinForms.Guna2TextBox txbPeso;
        private System.Windows.Forms.Label lbl10;
        private Guna.UI2.WinForms.Guna2TextBox txbAltura;
        private System.Windows.Forms.Label lbl9;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSangre;
        private System.Windows.Forms.Label lbl6;
        private Guna.UI2.WinForms.Guna2TextBox txbCalle;
        private System.Windows.Forms.Label lbl7;
        private Guna.UI2.WinForms.Guna2TextBox txbLocalidad;
        private System.Windows.Forms.Label lbl16;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private Guna.UI2.WinForms.Guna2Panel pnlError;
        private System.Windows.Forms.Label lbl8;
        private Guna.UI2.WinForms.Guna2ComboBox cmbObraSocial;
        private Guna.UI2.WinForms.Guna2TextBox txbIDFicha;
        private System.Windows.Forms.Label lbl14;
        private Guna.UI2.WinForms.Guna2TextBox txbNombreObservacion;
        private Guna.UI2.WinForms.Guna2ComboBox cmbTipo;
        private System.Windows.Forms.Label lbl13;
        private Guna.UI2.WinForms.Guna2Button btnAgregarObservacion;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDatos;
        private Guna.UI2.WinForms.Guna2Panel pnlErrorObservacion;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private System.Windows.Forms.Label lbl17;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDObservacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDFicha;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Guna.UI2.WinForms.Guna2Button btnSalir;
        private Guna.UI2.WinForms.Guna2Button btnAplicar;
        private Guna.UI2.WinForms.Guna2TextBox txbIDObservacion;
        private System.Windows.Forms.Label lbl15;
        private System.Windows.Forms.Label lblObservacion;
        private Guna.UI2.WinForms.Guna2Button btnEliminarObservacion;
        private Guna.UI2.WinForms.Guna2Panel pnlObservacion;
        private FontAwesome.Sharp.IconPictureBox icoErrorDocumento;
        private Guna.UI2.WinForms.Guna2HtmlToolTip ttpGlobo;
    }
}