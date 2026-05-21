namespace UI.ChildForms
{
    partial class frmRespaldos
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
            this.pnlValor = new Guna.UI2.WinForms.Guna2Panel();
            this.ico1 = new FontAwesome.Sharp.IconPictureBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.btnBackUp = new Guna.UI2.WinForms.Guna2Button();
            this.lbl14 = new System.Windows.Forms.Label();
            this.txbDireccionBackUp = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnBrowseBackUp = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnBrowseRestore = new Guna.UI2.WinForms.Guna2Button();
            this.btnRestore = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txbDireccionRestore = new Guna.UI2.WinForms.Guna2TextBox();
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ttpListo = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.icoOKBackUp = new FontAwesome.Sharp.IconPictureBox();
            this.icoOKRestore = new FontAwesome.Sharp.IconPictureBox();
            this.pnlValor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ico1)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoOKBackUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoOKRestore)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlValor
            // 
            this.pnlValor.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlValor.BorderRadius = 30;
            this.pnlValor.Controls.Add(this.icoOKBackUp);
            this.pnlValor.Controls.Add(this.btnBrowseBackUp);
            this.pnlValor.Controls.Add(this.btnBackUp);
            this.pnlValor.Controls.Add(this.lbl14);
            this.pnlValor.Controls.Add(this.txbDireccionBackUp);
            this.pnlValor.Controls.Add(this.ico1);
            this.pnlValor.Controls.Add(this.lbl1);
            this.pnlValor.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.pnlValor.Location = new System.Drawing.Point(112, 164);
            this.pnlValor.Name = "pnlValor";
            this.pnlValor.Size = new System.Drawing.Size(969, 206);
            this.pnlValor.TabIndex = 124;
            // 
            // ico1
            // 
            this.ico1.BackColor = System.Drawing.Color.Transparent;
            this.ico1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.ico1.IconChar = FontAwesome.Sharp.IconChar.CloudDownload;
            this.ico1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.ico1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ico1.IconSize = 147;
            this.ico1.Location = new System.Drawing.Point(43, 33);
            this.ico1.Name = "ico1";
            this.ico1.Size = new System.Drawing.Size(147, 152);
            this.ico1.TabIndex = 120;
            this.ico1.TabStop = false;
            // 
            // lbl1
            // 
            this.lbl1.BackColor = System.Drawing.Color.Transparent;
            this.lbl1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.Gray;
            this.lbl1.Location = new System.Drawing.Point(0, 2);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(969, 46);
            this.lbl1.TabIndex = 108;
            this.lbl1.Text = "Back Up";
            this.lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBackUp
            // 
            this.btnBackUp.Animated = true;
            this.btnBackUp.AutoRoundedCorners = true;
            this.btnBackUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnBackUp.BorderColor = System.Drawing.Color.LightGray;
            this.btnBackUp.BorderRadius = 25;
            this.btnBackUp.CustomBorderColor = System.Drawing.Color.Green;
            this.btnBackUp.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBackUp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBackUp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBackUp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBackUp.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnBackUp.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBackUp.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackUp.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnBackUp.Location = new System.Drawing.Point(678, 118);
            this.btnBackUp.Name = "btnBackUp";
            this.btnBackUp.Size = new System.Drawing.Size(260, 53);
            this.btnBackUp.TabIndex = 150;
            this.btnBackUp.Text = "Guardar copia";
            this.btnBackUp.Click += new System.EventHandler(this.btnBackUp_Click);
            // 
            // lbl14
            // 
            this.lbl14.AutoSize = true;
            this.lbl14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl14.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl14.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl14.Location = new System.Drawing.Point(223, 65);
            this.lbl14.Name = "lbl14";
            this.lbl14.Size = new System.Drawing.Size(73, 19);
            this.lbl14.TabIndex = 151;
            this.lbl14.Text = "Direccion";
            // 
            // txbDireccionBackUp
            // 
            this.txbDireccionBackUp.Animated = true;
            this.txbDireccionBackUp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbDireccionBackUp.AutoRoundedCorners = true;
            this.txbDireccionBackUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.txbDireccionBackUp.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbDireccionBackUp.BorderRadius = 17;
            this.txbDireccionBackUp.CausesValidation = false;
            this.txbDireccionBackUp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbDireccionBackUp.DefaultText = "";
            this.txbDireccionBackUp.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbDireccionBackUp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbDireccionBackUp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbDireccionBackUp.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbDireccionBackUp.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbDireccionBackUp.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDireccionBackUp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbDireccionBackUp.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDireccionBackUp.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbDireccionBackUp.Location = new System.Drawing.Point(226, 87);
            this.txbDireccionBackUp.Name = "txbDireccionBackUp";
            this.txbDireccionBackUp.PasswordChar = '\0';
            this.txbDireccionBackUp.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbDireccionBackUp.PlaceholderText = "C:\\Ruta\\Para\\Guardar\\Backup.bak";
            this.txbDireccionBackUp.SelectedText = "";
            this.txbDireccionBackUp.Size = new System.Drawing.Size(400, 36);
            this.txbDireccionBackUp.TabIndex = 152;
            // 
            // btnBrowseBackUp
            // 
            this.btnBrowseBackUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnBrowseBackUp.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.btnBrowseBackUp.BorderRadius = 15;
            this.btnBrowseBackUp.BorderThickness = 3;
            this.btnBrowseBackUp.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBrowseBackUp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBrowseBackUp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBrowseBackUp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBrowseBackUp.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnBrowseBackUp.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseBackUp.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnBrowseBackUp.Location = new System.Drawing.Point(476, 138);
            this.btnBrowseBackUp.Name = "btnBrowseBackUp";
            this.btnBrowseBackUp.Size = new System.Drawing.Size(150, 33);
            this.btnBrowseBackUp.TabIndex = 153;
            this.btnBrowseBackUp.Text = "Browse";
            this.btnBrowseBackUp.Click += new System.EventHandler(this.btnBrowseBackUp_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.guna2Panel1.BorderRadius = 30;
            this.guna2Panel1.Controls.Add(this.icoOKRestore);
            this.guna2Panel1.Controls.Add(this.btnBrowseRestore);
            this.guna2Panel1.Controls.Add(this.btnRestore);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.txbDireccionRestore);
            this.guna2Panel1.Controls.Add(this.iconPictureBox1);
            this.guna2Panel1.Controls.Add(this.label2);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.guna2Panel1.Location = new System.Drawing.Point(112, 385);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(969, 206);
            this.guna2Panel1.TabIndex = 154;
            // 
            // btnBrowseRestore
            // 
            this.btnBrowseRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnBrowseRestore.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.btnBrowseRestore.BorderRadius = 15;
            this.btnBrowseRestore.BorderThickness = 3;
            this.btnBrowseRestore.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBrowseRestore.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBrowseRestore.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBrowseRestore.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBrowseRestore.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnBrowseRestore.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseRestore.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnBrowseRestore.Location = new System.Drawing.Point(476, 138);
            this.btnBrowseRestore.Name = "btnBrowseRestore";
            this.btnBrowseRestore.Size = new System.Drawing.Size(150, 33);
            this.btnBrowseRestore.TabIndex = 153;
            this.btnBrowseRestore.Text = "Browse";
            this.btnBrowseRestore.Click += new System.EventHandler(this.btnBrowseRestore_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.Animated = true;
            this.btnRestore.AutoRoundedCorners = true;
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnRestore.BorderColor = System.Drawing.Color.LightGray;
            this.btnRestore.BorderRadius = 25;
            this.btnRestore.CustomBorderColor = System.Drawing.Color.Green;
            this.btnRestore.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRestore.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRestore.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRestore.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRestore.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRestore.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnRestore.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestore.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnRestore.Location = new System.Drawing.Point(678, 118);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(260, 53);
            this.btnRestore.TabIndex = 150;
            this.btnRestore.Text = "Restarurar copia";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.label1.Location = new System.Drawing.Point(223, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 19);
            this.label1.TabIndex = 151;
            this.label1.Text = "Direccion";
            // 
            // txbDireccionRestore
            // 
            this.txbDireccionRestore.Animated = true;
            this.txbDireccionRestore.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbDireccionRestore.AutoRoundedCorners = true;
            this.txbDireccionRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.txbDireccionRestore.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbDireccionRestore.BorderRadius = 17;
            this.txbDireccionRestore.CausesValidation = false;
            this.txbDireccionRestore.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbDireccionRestore.DefaultText = "";
            this.txbDireccionRestore.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbDireccionRestore.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbDireccionRestore.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbDireccionRestore.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbDireccionRestore.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbDireccionRestore.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDireccionRestore.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbDireccionRestore.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDireccionRestore.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbDireccionRestore.Location = new System.Drawing.Point(226, 87);
            this.txbDireccionRestore.Name = "txbDireccionRestore";
            this.txbDireccionRestore.PasswordChar = '\0';
            this.txbDireccionRestore.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbDireccionRestore.PlaceholderText = "C:\\Ruta\\Para\\Guardar\\Backup.bak";
            this.txbDireccionRestore.SelectedText = "";
            this.txbDireccionRestore.Size = new System.Drawing.Size(400, 36);
            this.txbDireccionRestore.TabIndex = 152;
            // 
            // iconPictureBox1
            // 
            this.iconPictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.iconPictureBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.CloudUploadAlt;
            this.iconPictureBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox1.IconSize = 147;
            this.iconPictureBox1.Location = new System.Drawing.Point(43, 33);
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.Size = new System.Drawing.Size(147, 152);
            this.iconPictureBox1.TabIndex = 120;
            this.iconPictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(0, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(969, 46);
            this.label2.TabIndex = 108;
            this.label2.Text = "Restore";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ttpListo
            // 
            this.ttpListo.AllowLinksHandling = true;
            this.ttpListo.BackColor = System.Drawing.Color.PaleGreen;
            this.ttpListo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ttpListo.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ttpListo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ttpListo.MaximumSize = new System.Drawing.Size(0, 0);
            // 
            // icoOKBackUp
            // 
            this.icoOKBackUp.BackColor = System.Drawing.Color.Transparent;
            this.icoOKBackUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoOKBackUp.ForeColor = System.Drawing.Color.PaleGreen;
            this.icoOKBackUp.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            this.icoOKBackUp.IconColor = System.Drawing.Color.PaleGreen;
            this.icoOKBackUp.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icoOKBackUp.IconSize = 70;
            this.icoOKBackUp.Location = new System.Drawing.Point(872, 14);
            this.icoOKBackUp.Name = "icoOKBackUp";
            this.icoOKBackUp.Padding = new System.Windows.Forms.Padding(4, 2, 0, 0);
            this.icoOKBackUp.Size = new System.Drawing.Size(75, 70);
            this.icoOKBackUp.TabIndex = 154;
            this.icoOKBackUp.TabStop = false;
            this.ttpListo.SetToolTip(this.icoOKBackUp, "Se guardo la copia de seguridad");
            this.icoOKBackUp.Visible = false;
            this.icoOKBackUp.Click += new System.EventHandler(this.icoOKBackUp_Click);
            // 
            // icoOKRestore
            // 
            this.icoOKRestore.BackColor = System.Drawing.Color.Transparent;
            this.icoOKRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoOKRestore.ForeColor = System.Drawing.Color.PaleGreen;
            this.icoOKRestore.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            this.icoOKRestore.IconColor = System.Drawing.Color.PaleGreen;
            this.icoOKRestore.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icoOKRestore.IconSize = 70;
            this.icoOKRestore.Location = new System.Drawing.Point(872, 14);
            this.icoOKRestore.Name = "icoOKRestore";
            this.icoOKRestore.Padding = new System.Windows.Forms.Padding(4, 2, 0, 0);
            this.icoOKRestore.Size = new System.Drawing.Size(75, 70);
            this.icoOKRestore.TabIndex = 155;
            this.icoOKRestore.TabStop = false;
            this.ttpListo.SetToolTip(this.icoOKRestore, "Se restauro la copia de seguridad");
            this.icoOKRestore.Visible = false;
            this.icoOKRestore.Click += new System.EventHandler(this.icoOKRestore_Click);
            // 
            // frmRespaldos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1190, 755);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.pnlValor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRespaldos";
            this.Text = "frmRespaldos";
            this.Load += new System.EventHandler(this.frmRespaldos_Load);
            this.pnlValor.ResumeLayout(false);
            this.pnlValor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ico1)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoOKBackUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoOKRestore)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlValor;
        private System.Windows.Forms.Label lbl1;
        private FontAwesome.Sharp.IconPictureBox ico1;
        private Guna.UI2.WinForms.Guna2Button btnBackUp;
        private System.Windows.Forms.Label lbl14;
        private Guna.UI2.WinForms.Guna2TextBox txbDireccionBackUp;
        private Guna.UI2.WinForms.Guna2Button btnBrowseBackUp;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btnBrowseRestore;
        private Guna.UI2.WinForms.Guna2Button btnRestore;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txbDireccionRestore;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private System.Windows.Forms.Label label2;
        private FontAwesome.Sharp.IconPictureBox icoOKBackUp;
        private Guna.UI2.WinForms.Guna2HtmlToolTip ttpListo;
        private FontAwesome.Sharp.IconPictureBox icoOKRestore;
    }
}