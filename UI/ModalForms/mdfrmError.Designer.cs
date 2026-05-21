namespace UI.ModalForms
{
    partial class mdfrmError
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
            this.components = new System.ComponentModel.Container();
            this.borde = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.btnVolver = new Guna.UI2.WinForms.Guna2Button();
            this.lbl1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.icoMensaje = new FontAwesome.Sharp.IconPictureBox();
            this.txbError = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl22 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.icoMensaje)).BeginInit();
            this.SuspendLayout();
            // 
            // borde
            // 
            this.borde.BorderRadius = 50;
            this.borde.ContainerControl = this;
            this.borde.DockIndicatorTransparencyValue = 0.6D;
            this.borde.TransparentWhileDrag = true;
            // 
            // btnVolver
            // 
            this.btnVolver.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnVolver.Animated = true;
            this.btnVolver.BorderColor = System.Drawing.Color.Beige;
            this.btnVolver.BorderRadius = 10;
            this.btnVolver.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnVolver.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnVolver.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnVolver.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnVolver.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnVolver.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnVolver.ForeColor = System.Drawing.Color.Firebrick;
            this.btnVolver.Location = new System.Drawing.Point(561, 369);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(209, 55);
            this.btnVolver.TabIndex = 29;
            this.btnVolver.Text = "Volver";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = false;
            this.lbl1.BackColor = System.Drawing.Color.Transparent;
            this.lbl1.Font = new System.Drawing.Font("Calibri", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.lbl1.Location = new System.Drawing.Point(253, 47);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(489, 137);
            this.lbl1.TabIndex = 28;
            this.lbl1.Text = "Ocurrio un error no contemplado en el sistema y fallo la compilacion del programa" +
    "";
            // 
            // icoMensaje
            // 
            this.icoMensaje.BackColor = System.Drawing.Color.Firebrick;
            this.icoMensaje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.icoMensaje.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.icoMensaje.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.icoMensaje.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.icoMensaje.IconSize = 191;
            this.icoMensaje.Location = new System.Drawing.Point(43, 25);
            this.icoMensaje.Name = "icoMensaje";
            this.icoMensaje.Size = new System.Drawing.Size(191, 193);
            this.icoMensaje.TabIndex = 30;
            this.icoMensaje.TabStop = false;
            // 
            // txbError
            // 
            this.txbError.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txbError.Animated = true;
            this.txbError.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbError.BorderColor = System.Drawing.Color.Firebrick;
            this.txbError.BorderRadius = 20;
            this.txbError.CausesValidation = false;
            this.txbError.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbError.DefaultText = "";
            this.txbError.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbError.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbError.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbError.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbError.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txbError.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txbError.ForeColor = System.Drawing.Color.Firebrick;
            this.txbError.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbError.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbError.Location = new System.Drawing.Point(32, 224);
            this.txbError.Multiline = true;
            this.txbError.Name = "txbError";
            this.txbError.PasswordChar = '\0';
            this.txbError.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbError.PlaceholderText = "";
            this.txbError.ReadOnly = true;
            this.txbError.SelectedText = "";
            this.txbError.Size = new System.Drawing.Size(738, 139);
            this.txbError.TabIndex = 120;
            // 
            // lbl22
            // 
            this.lbl22.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbl22.AutoSize = true;
            this.lbl22.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.lbl22.Location = new System.Drawing.Point(28, 199);
            this.lbl22.Name = "lbl22";
            this.lbl22.Size = new System.Drawing.Size(126, 19);
            this.lbl22.TabIndex = 119;
            this.lbl22.Text = "Mensaje de error";
            // 
            // mdfrmError
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txbError);
            this.Controls.Add(this.lbl22);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.icoMensaje);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "mdfrmError";
            this.Text = "mdfrmError";
            this.Load += new System.EventHandler(this.mdfrmError_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icoMensaje)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borde;
        private Guna.UI2.WinForms.Guna2Button btnVolver;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl1;
        private FontAwesome.Sharp.IconPictureBox icoMensaje;
        private Guna.UI2.WinForms.Guna2TextBox txbError;
        private System.Windows.Forms.Label lbl22;
    }
}