namespace UI
{
    partial class frmDatosProfesional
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
            this.btnModificar = new Guna.UI2.WinForms.Guna2Button();
            this.lbl2 = new System.Windows.Forms.Label();
            this.cmbEspecialidad = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txbID = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSalir = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblProfesional = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txbConsultorio = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.cmbMatricula = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.icoError = new FontAwesome.Sharp.IconPictureBox();
            this.lblTomado = new System.Windows.Forms.Label();
            this.txbMatricula = new Guna.UI2.WinForms.Guna2TextBox();
            this.ttpGlobo = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.guna2Panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icoError)).BeginInit();
            this.SuspendLayout();
            // 
            // btnModificar
            // 
            this.btnModificar.Animated = true;
            this.btnModificar.AutoRoundedCorners = true;
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnModificar.BorderColor = System.Drawing.Color.LightGray;
            this.btnModificar.BorderRadius = 25;
            this.btnModificar.CustomBorderColor = System.Drawing.Color.Green;
            this.btnModificar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnModificar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnModificar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnModificar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnModificar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnModificar.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnModificar.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnModificar.Location = new System.Drawing.Point(491, 485);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(302, 53);
            this.btnModificar.TabIndex = 79;
            this.btnModificar.Text = "Modificar Profesional";
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl2.Location = new System.Drawing.Point(490, 316);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(93, 19);
            this.lbl2.TabIndex = 100;
            this.lbl2.Text = "Especialidad";
            // 
            // cmbEspecialidad
            // 
            this.cmbEspecialidad.AllowDrop = true;
            this.cmbEspecialidad.BackColor = System.Drawing.Color.Transparent;
            this.cmbEspecialidad.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbEspecialidad.BorderRadius = 17;
            this.cmbEspecialidad.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEspecialidad.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbEspecialidad.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEspecialidad.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEspecialidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEspecialidad.ForeColor = System.Drawing.Color.Silver;
            this.cmbEspecialidad.ItemHeight = 30;
            this.cmbEspecialidad.Items.AddRange(new object[] {
            "Alergología",
            "Anestesiología",
            "Angiología",
            "Cardiología",
            "Endocrinología",
            "Estomatología",
            "Farmacología Clínica",
            "Gastroenterología",
            "Genética",
            "Geriatría",
            "Hematología",
            "Hepatología",
            "Infectología",
            "Medicina aeroespacial",
            "Medicina de emergencia",
            "Medicina del deporte",
            "Medicina familiar y comunitaria",
            "Medicina física y rehabilitación",
            "Medicina forense",
            "Medicina intensiva",
            "Medicina interna",
            "Medicina preventiva y salud pública",
            "Medicina del trabajo",
            "Nefrología",
            "Neumología",
            "Neurología",
            "Nutriología",
            "Odontologia",
            "Oftalmología",
            "Oncología médica",
            "Oncología radioterápica",
            "Otorrinolaringología",
            "Pediatría",
            "Psiquiatría",
            "Reumatología",
            "Toxicología",
            "Traumatología",
            "Urología"});
            this.cmbEspecialidad.Location = new System.Drawing.Point(494, 338);
            this.cmbEspecialidad.Name = "cmbEspecialidad";
            this.cmbEspecialidad.Size = new System.Drawing.Size(299, 36);
            this.cmbEspecialidad.TabIndex = 101;
            // 
            // txbID
            // 
            this.txbID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbID.DefaultText = "0";
            this.txbID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbID.FillColor = System.Drawing.Color.IndianRed;
            this.txbID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbID.ForeColor = System.Drawing.Color.Black;
            this.txbID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txbID.Location = new System.Drawing.Point(736, 567);
            this.txbID.Name = "txbID";
            this.txbID.PasswordChar = '\0';
            this.txbID.PlaceholderText = "";
            this.txbID.SelectedText = "";
            this.txbID.Size = new System.Drawing.Size(40, 36);
            this.txbID.TabIndex = 102;
            this.txbID.Visible = false;
            // 
            // btnSalir
            // 
            this.btnSalir.Animated = true;
            this.btnSalir.AutoRoundedCorners = true;
            this.btnSalir.BorderColor = System.Drawing.Color.LightGray;
            this.btnSalir.BorderRadius = 25;
            this.btnSalir.CustomBorderColor = System.Drawing.Color.Green;
            this.btnSalir.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSalir.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSalir.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSalir.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSalir.FillColor = System.Drawing.Color.Firebrick;
            this.btnSalir.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnSalir.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnSalir.Location = new System.Drawing.Point(491, 667);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(302, 53);
            this.btnSalir.TabIndex = 103;
            this.btnSalir.Text = "Cancelar modificacion";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.BorderRadius = 30;
            this.guna2Panel4.Controls.Add(this.lblProfesional);
            this.guna2Panel4.Controls.Add(this.lbl1);
            this.guna2Panel4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.guna2Panel4.Location = new System.Drawing.Point(491, 204);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(302, 98);
            this.guna2Panel4.TabIndex = 113;
            // 
            // lblProfesional
            // 
            this.lblProfesional.BackColor = System.Drawing.Color.Transparent;
            this.lblProfesional.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfesional.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lblProfesional.Location = new System.Drawing.Point(23, 46);
            this.lblProfesional.Name = "lblProfesional";
            this.lblProfesional.Size = new System.Drawing.Size(169, 38);
            this.lblProfesional.TabIndex = 112;
            this.lblProfesional.Text = "#profesional#";
            this.lblProfesional.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.Gray;
            this.lbl1.Location = new System.Drawing.Point(19, 24);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(159, 19);
            this.lbl1.TabIndex = 111;
            this.lbl1.Text = "Modificando datos de";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl3.Location = new System.Drawing.Point(488, 391);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(88, 19);
            this.lbl3.TabIndex = 114;
            this.lbl3.Text = "Consultorio";
            // 
            // txbConsultorio
            // 
            this.txbConsultorio.Animated = true;
            this.txbConsultorio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbConsultorio.AutoRoundedCorners = true;
            this.txbConsultorio.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbConsultorio.BorderRadius = 17;
            this.txbConsultorio.CausesValidation = false;
            this.txbConsultorio.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbConsultorio.DefaultText = "";
            this.txbConsultorio.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbConsultorio.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbConsultorio.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbConsultorio.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbConsultorio.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbConsultorio.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbConsultorio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbConsultorio.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbConsultorio.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbConsultorio.Location = new System.Drawing.Point(491, 413);
            this.txbConsultorio.Name = "txbConsultorio";
            this.txbConsultorio.PasswordChar = '\0';
            this.txbConsultorio.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbConsultorio.PlaceholderText = "1A";
            this.txbConsultorio.SelectedText = "";
            this.txbConsultorio.Size = new System.Drawing.Size(92, 36);
            this.txbConsultorio.TabIndex = 115;
            this.txbConsultorio.TextChanged += new System.EventHandler(this.txbConsultorio_TextChanged);
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl4.Location = new System.Drawing.Point(601, 391);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(156, 19);
            this.lbl4.TabIndex = 116;
            this.lbl4.Text = "Numero de Matricula";
            // 
            // cmbMatricula
            // 
            this.cmbMatricula.AllowDrop = true;
            this.cmbMatricula.BackColor = System.Drawing.Color.Transparent;
            this.cmbMatricula.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbMatricula.BorderRadius = 17;
            this.cmbMatricula.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMatricula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMatricula.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbMatricula.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbMatricula.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbMatricula.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMatricula.ForeColor = System.Drawing.Color.Silver;
            this.cmbMatricula.ItemHeight = 30;
            this.cmbMatricula.Items.AddRange(new object[] {
            "MN",
            "MP"});
            this.cmbMatricula.Location = new System.Drawing.Point(605, 413);
            this.cmbMatricula.Name = "cmbMatricula";
            this.cmbMatricula.Size = new System.Drawing.Size(74, 36);
            this.cmbMatricula.TabIndex = 118;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.label9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Gray;
            this.label9.Location = new System.Drawing.Point(680, 420);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(14, 19);
            this.label9.TabIndex = 119;
            this.label9.Text = "-";
            // 
            // icoError
            // 
            this.icoError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoError.ForeColor = System.Drawing.Color.Firebrick;
            this.icoError.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.icoError.IconColor = System.Drawing.Color.Firebrick;
            this.icoError.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoError.IconSize = 35;
            this.icoError.Location = new System.Drawing.Point(799, 413);
            this.icoError.Name = "icoError";
            this.icoError.Size = new System.Drawing.Size(32, 32);
            this.icoError.TabIndex = 96;
            this.icoError.TabStop = false;
            this.ttpGlobo.SetToolTip(this.icoError, "Ya existe un profesional con este numero de matricula");
            this.icoError.Visible = false;
            // 
            // lblTomado
            // 
            this.lblTomado.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTomado.ForeColor = System.Drawing.Color.Gray;
            this.lblTomado.Location = new System.Drawing.Point(26, 421);
            this.lblTomado.Name = "lblTomado";
            this.lblTomado.Size = new System.Drawing.Size(459, 19);
            this.lblTomado.TabIndex = 95;
            this.lblTomado.Text = "Este consultorio ya tiene un profesional";
            this.lblTomado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTomado.Visible = false;
            // 
            // txbMatricula
            // 
            this.txbMatricula.Animated = true;
            this.txbMatricula.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbMatricula.AutoRoundedCorners = true;
            this.txbMatricula.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbMatricula.BorderRadius = 17;
            this.txbMatricula.CausesValidation = false;
            this.txbMatricula.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbMatricula.DefaultText = "";
            this.txbMatricula.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbMatricula.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbMatricula.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbMatricula.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbMatricula.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbMatricula.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbMatricula.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbMatricula.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbMatricula.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbMatricula.Location = new System.Drawing.Point(692, 413);
            this.txbMatricula.Name = "txbMatricula";
            this.txbMatricula.PasswordChar = '\0';
            this.txbMatricula.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbMatricula.PlaceholderText = "12345";
            this.txbMatricula.SelectedText = "";
            this.txbMatricula.Size = new System.Drawing.Size(101, 36);
            this.txbMatricula.TabIndex = 117;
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
            // frmDatosProfesional
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1280, 755);
            this.Controls.Add(this.icoError);
            this.Controls.Add(this.txbMatricula);
            this.Controls.Add(this.lblTomado);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmbMatricula);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.txbConsultorio);
            this.Controls.Add(this.guna2Panel4);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.txbID);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.cmbEspecialidad);
            this.Controls.Add(this.btnModificar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDatosProfesional";
            this.Text = "frmDatosProfesional";
            this.Load += new System.EventHandler(this.frmDatosProfesional_Load);
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icoError)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btnModificar;
        private System.Windows.Forms.Label lbl2;
        private Guna.UI2.WinForms.Guna2ComboBox cmbEspecialidad;
        private Guna.UI2.WinForms.Guna2TextBox txbID;
        private Guna.UI2.WinForms.Guna2Button btnSalir;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private System.Windows.Forms.Label lbl1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblProfesional;
        private System.Windows.Forms.Label lbl3;
        private Guna.UI2.WinForms.Guna2TextBox txbConsultorio;
        private System.Windows.Forms.Label lbl4;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMatricula;
        private System.Windows.Forms.Label label9;
        private FontAwesome.Sharp.IconPictureBox icoError;
        private System.Windows.Forms.Label lblTomado;
        private Guna.UI2.WinForms.Guna2TextBox txbMatricula;
        private Guna.UI2.WinForms.Guna2HtmlToolTip ttpGlobo;
    }
}