namespace UI.ChildForms
{
    partial class frmRegistros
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
            this.pnlMenu = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRespaldos = new FontAwesome.Sharp.IconButton();
            this.btnControl = new FontAwesome.Sharp.IconButton();
            this.btnBitacora = new FontAwesome.Sharp.IconButton();
            this.ttpGlobo = new Guna.UI2.WinForms.Guna2HtmlToolTip();
            this.pnlChildForm = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.pnlMenu.BorderRadius = 30;
            this.pnlMenu.Controls.Add(this.guna2Panel1);
            this.pnlMenu.Controls.Add(this.btnBitacora);
            this.pnlMenu.Controls.Add(this.btnControl);
            this.pnlMenu.Controls.Add(this.btnRespaldos);
            this.pnlMenu.Controls.Add(this.guna2Panel3);
            this.pnlMenu.CustomizableEdges.BottomLeft = false;
            this.pnlMenu.CustomizableEdges.TopLeft = false;
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(105, 755);
            this.pnlMenu.TabIndex = 1;
            // 
            // btnRespaldos
            // 
            this.btnRespaldos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnRespaldos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRespaldos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnRespaldos.FlatAppearance.BorderSize = 0;
            this.btnRespaldos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRespaldos.IconChar = FontAwesome.Sharp.IconChar.CloudDownload;
            this.btnRespaldos.IconColor = System.Drawing.Color.Gray;
            this.btnRespaldos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRespaldos.Location = new System.Drawing.Point(0, 644);
            this.btnRespaldos.Margin = new System.Windows.Forms.Padding(0);
            this.btnRespaldos.Name = "btnRespaldos";
            this.btnRespaldos.Size = new System.Drawing.Size(105, 74);
            this.btnRespaldos.TabIndex = 10;
            this.ttpGlobo.SetToolTip(this.btnRespaldos, "Gestion de Respaldos");
            this.btnRespaldos.UseVisualStyleBackColor = false;
            this.btnRespaldos.Click += new System.EventHandler(this.btnRespaldos_Click);
            // 
            // btnControl
            // 
            this.btnControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnControl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnControl.FlatAppearance.BorderSize = 0;
            this.btnControl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnControl.IconChar = FontAwesome.Sharp.IconChar.ClipboardCheck;
            this.btnControl.IconColor = System.Drawing.Color.Gray;
            this.btnControl.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnControl.Location = new System.Drawing.Point(0, 570);
            this.btnControl.Margin = new System.Windows.Forms.Padding(0);
            this.btnControl.Name = "btnControl";
            this.btnControl.Size = new System.Drawing.Size(105, 74);
            this.btnControl.TabIndex = 9;
            this.ttpGlobo.SetToolTip(this.btnControl, "Control de Cambios");
            this.btnControl.UseVisualStyleBackColor = false;
            this.btnControl.Click += new System.EventHandler(this.btnControl_Click);
            // 
            // btnBitacora
            // 
            this.btnBitacora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.btnBitacora.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBitacora.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnBitacora.FlatAppearance.BorderSize = 0;
            this.btnBitacora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBitacora.IconChar = FontAwesome.Sharp.IconChar.Compass;
            this.btnBitacora.IconColor = System.Drawing.Color.Gray;
            this.btnBitacora.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnBitacora.Location = new System.Drawing.Point(0, 496);
            this.btnBitacora.Margin = new System.Windows.Forms.Padding(0);
            this.btnBitacora.Name = "btnBitacora";
            this.btnBitacora.Size = new System.Drawing.Size(105, 74);
            this.btnBitacora.TabIndex = 1;
            this.btnBitacora.Tag = "boton";
            this.ttpGlobo.SetToolTip(this.btnBitacora, "Bitacora");
            this.btnBitacora.UseVisualStyleBackColor = false;
            this.btnBitacora.Click += new System.EventHandler(this.btnBitacora_Click);
            // 
            // ttpGlobo
            // 
            this.ttpGlobo.AllowLinksHandling = true;
            this.ttpGlobo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ttpGlobo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ttpGlobo.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ttpGlobo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ttpGlobo.MaximumSize = new System.Drawing.Size(0, 0);
            // 
            // pnlChildForm
            // 
            this.pnlChildForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChildForm.Location = new System.Drawing.Point(105, 0);
            this.pnlChildForm.Margin = new System.Windows.Forms.Padding(0);
            this.pnlChildForm.Name = "pnlChildForm";
            this.pnlChildForm.Size = new System.Drawing.Size(1190, 755);
            this.pnlChildForm.TabIndex = 2;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.guna2Panel3.BorderRadius = 30;
            this.guna2Panel3.CustomizableEdges.BottomLeft = false;
            this.guna2Panel3.CustomizableEdges.TopLeft = false;
            this.guna2Panel3.CustomizableEdges.TopRight = false;
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.guna2Panel3.Location = new System.Drawing.Point(0, 718);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(105, 37);
            this.guna2Panel3.TabIndex = 11;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.guna2Panel1.BorderRadius = 30;
            this.guna2Panel1.CustomizableEdges.BottomLeft = false;
            this.guna2Panel1.CustomizableEdges.BottomRight = false;
            this.guna2Panel1.CustomizableEdges.TopLeft = false;
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.guna2Panel1.Location = new System.Drawing.Point(0, 459);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(105, 37);
            this.guna2Panel1.TabIndex = 12;
            // 
            // frmRegistros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1295, 755);
            this.Controls.Add(this.pnlChildForm);
            this.Controls.Add(this.pnlMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRegistros";
            this.Text = "frmMovimientos";
            this.Load += new System.EventHandler(this.frmMovimientos_Load);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlMenu;
        private FontAwesome.Sharp.IconButton btnControl;
        private FontAwesome.Sharp.IconButton btnBitacora;
        public Guna.UI2.WinForms.Guna2HtmlToolTip ttpGlobo;
        private Guna.UI2.WinForms.Guna2Panel pnlChildForm;
        private FontAwesome.Sharp.IconButton btnRespaldos;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
    }
}