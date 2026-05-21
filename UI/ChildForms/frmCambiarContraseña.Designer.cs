namespace UI.ChildForms
{
    partial class frmCambiarContraseña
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
            this.icoErrorConfirmacion = new FontAwesome.Sharp.IconPictureBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txbClave = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txbConfirmarClave = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txbClaveActual = new Guna.UI2.WinForms.Guna2TextBox();
            this.ttpGlobo = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.icoErrorActual = new FontAwesome.Sharp.IconPictureBox();
            this.btnCambiar = new Guna.UI2.WinForms.Guna2Button();
            this.ttpListo = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.icoOK = new FontAwesome.Sharp.IconPictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.icoErrorConfirmacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoErrorActual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoOK)).BeginInit();
            this.SuspendLayout();
            // 
            // icoErrorConfirmacion
            // 
            this.icoErrorConfirmacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoErrorConfirmacion.ForeColor = System.Drawing.Color.Firebrick;
            this.icoErrorConfirmacion.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.icoErrorConfirmacion.IconColor = System.Drawing.Color.Firebrick;
            this.icoErrorConfirmacion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoErrorConfirmacion.IconSize = 35;
            this.icoErrorConfirmacion.Location = new System.Drawing.Point(803, 390);
            this.icoErrorConfirmacion.Name = "icoErrorConfirmacion";
            this.icoErrorConfirmacion.Size = new System.Drawing.Size(32, 32);
            this.icoErrorConfirmacion.TabIndex = 152;
            this.icoErrorConfirmacion.TabStop = false;
            this.ttpGlobo.SetToolTip(this.icoErrorConfirmacion, "Esta contraseña no coincide con la nueva");
            this.icoErrorConfirmacion.Visible = false;
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl2.Location = new System.Drawing.Point(490, 277);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(133, 19);
            this.lbl2.TabIndex = 148;
            this.lbl2.Text = "Nueva contraseña";
            // 
            // txbClave
            // 
            this.txbClave.Animated = true;
            this.txbClave.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbClave.AutoRoundedCorners = true;
            this.txbClave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbClave.BorderRadius = 17;
            this.txbClave.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbClave.DefaultText = "";
            this.txbClave.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbClave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbClave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbClave.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbClave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbClave.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbClave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbClave.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbClave.IconLeft = global::UI.Properties.Resources.key;
            this.txbClave.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            this.txbClave.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbClave.IconRight = global::UI.Properties.Resources.hide;
            this.txbClave.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.txbClave.IconRightOffset = new System.Drawing.Point(10, 0);
            this.txbClave.Location = new System.Drawing.Point(494, 301);
            this.txbClave.Name = "txbClave";
            this.txbClave.PasswordChar = '*';
            this.txbClave.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txbClave.PlaceholderText = "password123";
            this.txbClave.SelectedText = "";
            this.txbClave.Size = new System.Drawing.Size(303, 36);
            this.txbClave.TabIndex = 149;
            this.txbClave.IconRightClick += new System.EventHandler(this.txbClave_IconRightClick);
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl3.Location = new System.Drawing.Point(490, 364);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(157, 19);
            this.lbl3.TabIndex = 150;
            this.lbl3.Text = "Confirmar contraseña";
            // 
            // txbConfirmarClave
            // 
            this.txbConfirmarClave.Animated = true;
            this.txbConfirmarClave.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbConfirmarClave.AutoRoundedCorners = true;
            this.txbConfirmarClave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbConfirmarClave.BorderRadius = 17;
            this.txbConfirmarClave.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbConfirmarClave.DefaultText = "";
            this.txbConfirmarClave.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbConfirmarClave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbConfirmarClave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbConfirmarClave.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbConfirmarClave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbConfirmarClave.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbConfirmarClave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbConfirmarClave.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbConfirmarClave.IconLeft = global::UI.Properties.Resources.key;
            this.txbConfirmarClave.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            this.txbConfirmarClave.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbConfirmarClave.IconRight = global::UI.Properties.Resources.hide;
            this.txbConfirmarClave.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.txbConfirmarClave.IconRightOffset = new System.Drawing.Point(10, 0);
            this.txbConfirmarClave.Location = new System.Drawing.Point(494, 386);
            this.txbConfirmarClave.Name = "txbConfirmarClave";
            this.txbConfirmarClave.PasswordChar = '*';
            this.txbConfirmarClave.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txbConfirmarClave.PlaceholderText = "password123";
            this.txbConfirmarClave.SelectedText = "";
            this.txbConfirmarClave.Size = new System.Drawing.Size(303, 36);
            this.txbConfirmarClave.TabIndex = 151;
            this.txbConfirmarClave.IconRightClick += new System.EventHandler(this.txbConfirmarClave_IconRightClick);
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl1.Location = new System.Drawing.Point(490, 198);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(132, 19);
            this.lbl1.TabIndex = 153;
            this.lbl1.Text = "Contraseña actual";
            // 
            // txbClaveActual
            // 
            this.txbClaveActual.Animated = true;
            this.txbClaveActual.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbClaveActual.AutoRoundedCorners = true;
            this.txbClaveActual.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbClaveActual.BorderRadius = 17;
            this.txbClaveActual.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbClaveActual.DefaultText = "";
            this.txbClaveActual.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbClaveActual.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbClaveActual.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbClaveActual.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbClaveActual.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbClaveActual.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbClaveActual.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbClaveActual.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbClaveActual.IconLeft = global::UI.Properties.Resources.key;
            this.txbClaveActual.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            this.txbClaveActual.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbClaveActual.IconRight = global::UI.Properties.Resources.hide;
            this.txbClaveActual.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.txbClaveActual.IconRightOffset = new System.Drawing.Point(10, 0);
            this.txbClaveActual.Location = new System.Drawing.Point(494, 222);
            this.txbClaveActual.Name = "txbClaveActual";
            this.txbClaveActual.PasswordChar = '*';
            this.txbClaveActual.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txbClaveActual.PlaceholderText = "password123";
            this.txbClaveActual.SelectedText = "";
            this.txbClaveActual.Size = new System.Drawing.Size(303, 36);
            this.txbClaveActual.TabIndex = 154;
            this.txbClaveActual.IconRightClick += new System.EventHandler(this.txbClaveActual_IconRightClick);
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
            // icoErrorActual
            // 
            this.icoErrorActual.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoErrorActual.ForeColor = System.Drawing.Color.Firebrick;
            this.icoErrorActual.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.icoErrorActual.IconColor = System.Drawing.Color.Firebrick;
            this.icoErrorActual.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoErrorActual.IconSize = 35;
            this.icoErrorActual.Location = new System.Drawing.Point(803, 222);
            this.icoErrorActual.Name = "icoErrorActual";
            this.icoErrorActual.Size = new System.Drawing.Size(32, 32);
            this.icoErrorActual.TabIndex = 156;
            this.icoErrorActual.TabStop = false;
            this.ttpGlobo.SetToolTip(this.icoErrorActual, "La contraseña no es la correcta");
            this.icoErrorActual.Visible = false;
            // 
            // btnCambiar
            // 
            this.btnCambiar.Animated = true;
            this.btnCambiar.AutoRoundedCorners = true;
            this.btnCambiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnCambiar.BorderColor = System.Drawing.Color.LightGray;
            this.btnCambiar.BorderRadius = 25;
            this.btnCambiar.CustomBorderColor = System.Drawing.Color.Green;
            this.btnCambiar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCambiar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCambiar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCambiar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCambiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnCambiar.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCambiar.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiar.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.btnCambiar.Location = new System.Drawing.Point(494, 481);
            this.btnCambiar.Name = "btnCambiar";
            this.btnCambiar.Size = new System.Drawing.Size(302, 53);
            this.btnCambiar.TabIndex = 155;
            this.btnCambiar.Text = "Cambiar Contraseña";
            this.btnCambiar.Click += new System.EventHandler(this.btnCambiar_Click);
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
            // icoOK
            // 
            this.icoOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoOK.ForeColor = System.Drawing.Color.PaleGreen;
            this.icoOK.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            this.icoOK.IconColor = System.Drawing.Color.PaleGreen;
            this.icoOK.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icoOK.IconSize = 53;
            this.icoOK.Location = new System.Drawing.Point(799, 481);
            this.icoOK.Name = "icoOK";
            this.icoOK.Padding = new System.Windows.Forms.Padding(4, 2, 0, 0);
            this.icoOK.Size = new System.Drawing.Size(59, 53);
            this.icoOK.TabIndex = 157;
            this.icoOK.TabStop = false;
            this.ttpListo.SetToolTip(this.icoOK, "Se cambio la contraseña");
            this.icoOK.Visible = false;
            this.icoOK.Click += new System.EventHandler(this.icoOK_Click);
            // 
            // frmCambiarContraseña
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1295, 755);
            this.Controls.Add(this.icoOK);
            this.Controls.Add(this.icoErrorActual);
            this.Controls.Add(this.btnCambiar);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.txbClaveActual);
            this.Controls.Add(this.icoErrorConfirmacion);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.txbClave);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.txbConfirmarClave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCambiarContraseña";
            this.Text = "frmCambiarContraseña";
            this.Load += new System.EventHandler(this.frmCambiarContraseña_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icoErrorConfirmacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoErrorActual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoOK)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconPictureBox icoErrorConfirmacion;
        private System.Windows.Forms.Label lbl2;
        private Guna.UI2.WinForms.Guna2TextBox txbClave;
        private System.Windows.Forms.Label lbl3;
        private Guna.UI2.WinForms.Guna2TextBox txbConfirmarClave;
        private System.Windows.Forms.Label lbl1;
        private Guna.UI2.WinForms.Guna2TextBox txbClaveActual;
        private Guna.UI2.WinForms.Guna2HtmlToolTip ttpGlobo;
        private Guna.UI2.WinForms.Guna2Button btnCambiar;
        private FontAwesome.Sharp.IconPictureBox icoErrorActual;
        private Guna.UI2.WinForms.Guna2HtmlToolTip ttpListo;
        private FontAwesome.Sharp.IconPictureBox icoOK;
    }
}