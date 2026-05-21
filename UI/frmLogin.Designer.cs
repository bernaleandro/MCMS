namespace UI
{
    partial class frmLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.btnIngresar = new Guna.UI2.WinForms.Guna2Button();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.txbPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txbDocumento = new Guna.UI2.WinForms.Guna2TextBox();
            this.icoMinimize = new FontAwesome.Sharp.IconPictureBox();
            this.icoExit = new FontAwesome.Sharp.IconPictureBox();
            this.pnlExit = new Guna.UI2.WinForms.Guna2Panel();
            this.iconPictureBox2 = new FontAwesome.Sharp.IconPictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnExit = new Guna.UI2.WinForms.Guna2Button();
            this.icoReturn = new FontAwesome.Sharp.IconPictureBox();
            this.Bordes = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.pnlError = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlLogin = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlClave = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNombre = new System.Windows.Forms.Label();
            this.iconPictureBox5 = new FontAwesome.Sharp.IconPictureBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.pnlErrorDocumento = new Guna.UI2.WinForms.Guna2Panel();
            this.iconPictureBox6 = new FontAwesome.Sharp.IconPictureBox();
            this.lbl6 = new System.Windows.Forms.Label();
            this.tmrBloqueo = new System.Windows.Forms.Timer(this.components);
            this.pnlUsuarioBloqueado = new Guna.UI2.WinForms.Guna2Panel();
            this.btnReturn = new Guna.UI2.WinForms.Guna2Button();
            this.iconPictureBox4 = new FontAwesome.Sharp.IconPictureBox();
            this.lbl5 = new System.Windows.Forms.Label();
            this.cmbIdioma = new Guna.UI2.WinForms.Guna2ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMinimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoExit)).BeginInit();
            this.pnlExit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoReturn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            this.pnlError.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlClave.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox5)).BeginInit();
            this.pnlErrorDocumento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox6)).BeginInit();
            this.pnlUsuarioBloqueado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIngresar
            // 
            this.btnIngresar.Animated = true;
            this.btnIngresar.AutoRoundedCorners = true;
            this.btnIngresar.BorderColor = System.Drawing.Color.LightGray;
            this.btnIngresar.BorderRadius = 25;
            this.btnIngresar.CustomBorderColor = System.Drawing.Color.Green;
            this.btnIngresar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnIngresar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnIngresar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnIngresar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnIngresar.FillColor = System.Drawing.Color.PaleTurquoise;
            this.btnIngresar.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.btnIngresar, "btnIngresar");
            this.btnIngresar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // lbl1
            // 
            resources.ApplyResources(this.lbl1, "lbl1");
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lbl1.Name = "lbl1";
            // 
            // lbl2
            // 
            resources.ApplyResources(this.lbl2, "lbl2");
            this.lbl2.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl2.Name = "lbl2";
            // 
            // lbl3
            // 
            resources.ApplyResources(this.lbl3, "lbl3");
            this.lbl3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lbl3.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lbl3.Name = "lbl3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.label4.Name = "label4";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::UI.Properties.Resources.image2;
            this.guna2PictureBox1.ImageRotate = 0F;
            resources.ApplyResources(this.guna2PictureBox1, "guna2PictureBox1");
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.TabStop = false;
            // 
            // txbPassword
            // 
            this.txbPassword.Animated = true;
            this.txbPassword.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.txbPassword.AutoRoundedCorners = true;
            this.txbPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.txbPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbPassword.BorderRadius = 17;
            this.txbPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txbPassword.DefaultText = "";
            this.txbPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txbPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txbPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txbPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.txbPassword.FocusedState.BorderColor = System.Drawing.Color.PaleTurquoise;
            resources.ApplyResources(this.txbPassword, "txbPassword");
            this.txbPassword.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbPassword.IconLeft = global::UI.Properties.Resources.key;
            this.txbPassword.IconLeftCursor = System.Windows.Forms.Cursors.IBeam;
            this.txbPassword.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbPassword.IconRight = global::UI.Properties.Resources.hide;
            this.txbPassword.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.txbPassword.IconRightOffset = new System.Drawing.Point(10, 0);
            this.txbPassword.Name = "txbPassword";
            this.txbPassword.PasswordChar = '*';
            this.txbPassword.PlaceholderForeColor = System.Drawing.Color.DimGray;
            this.txbPassword.PlaceholderText = "password123";
            this.txbPassword.SelectedText = "";
            this.txbPassword.IconRightClick += new System.EventHandler(this.txbPassword_IconRightClick);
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
            resources.ApplyResources(this.txbDocumento, "txbDocumento");
            this.txbDocumento.HoverState.BorderColor = System.Drawing.Color.PaleTurquoise;
            this.txbDocumento.IconLeft = global::UI.Properties.Resources.email;
            this.txbDocumento.IconLeftOffset = new System.Drawing.Point(10, 0);
            this.txbDocumento.Name = "txbDocumento";
            this.txbDocumento.PasswordChar = '\0';
            this.txbDocumento.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txbDocumento.PlaceholderText = "12345678";
            this.txbDocumento.SelectedText = "";
            this.txbDocumento.TextChanged += new System.EventHandler(this.txbDocumento_TextChanged);
            // 
            // icoMinimize
            // 
            resources.ApplyResources(this.icoMinimize, "icoMinimize");
            this.icoMinimize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoMinimize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.icoMinimize.IconChar = FontAwesome.Sharp.IconChar.CircleMinus;
            this.icoMinimize.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.icoMinimize.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icoMinimize.Name = "icoMinimize";
            this.icoMinimize.TabStop = false;
            this.icoMinimize.Click += new System.EventHandler(this.icoMinimize_Click);
            // 
            // icoExit
            // 
            resources.ApplyResources(this.icoExit, "icoExit");
            this.icoExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoExit.ForeColor = System.Drawing.Color.Firebrick;
            this.icoExit.IconChar = FontAwesome.Sharp.IconChar.TimesCircle;
            this.icoExit.IconColor = System.Drawing.Color.Firebrick;
            this.icoExit.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icoExit.Name = "icoExit";
            this.icoExit.TabStop = false;
            this.icoExit.Click += new System.EventHandler(this.icoExit_Click);
            // 
            // pnlExit
            // 
            this.pnlExit.BackColor = System.Drawing.Color.Transparent;
            this.pnlExit.Controls.Add(this.iconPictureBox2);
            this.pnlExit.Controls.Add(this.label5);
            this.pnlExit.Controls.Add(this.btnExit);
            this.pnlExit.Controls.Add(this.icoReturn);
            this.pnlExit.FillColor = System.Drawing.Color.Firebrick;
            resources.ApplyResources(this.pnlExit, "pnlExit");
            this.pnlExit.Name = "pnlExit";
            // 
            // iconPictureBox2
            // 
            this.iconPictureBox2.BackColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.iconPictureBox2.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.iconPictureBox2.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.iconPictureBox2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox2.IconSize = 35;
            resources.ApplyResources(this.iconPictureBox2, "iconPictureBox2");
            this.iconPictureBox2.Name = "iconPictureBox2";
            this.iconPictureBox2.TabStop = false;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.Firebrick;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.label5.Name = "label5";
            // 
            // btnExit
            // 
            this.btnExit.Animated = true;
            this.btnExit.BackColor = System.Drawing.Color.Firebrick;
            this.btnExit.BorderColor = System.Drawing.Color.Beige;
            this.btnExit.BorderRadius = 10;
            this.btnExit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            resources.ApplyResources(this.btnExit, "btnExit");
            this.btnExit.ForeColor = System.Drawing.Color.Firebrick;
            this.btnExit.Name = "btnExit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // icoReturn
            // 
            resources.ApplyResources(this.icoReturn, "icoReturn");
            this.icoReturn.BackColor = System.Drawing.Color.Firebrick;
            this.icoReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoReturn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoReturn.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleRight;
            this.icoReturn.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.icoReturn.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.icoReturn.Name = "icoReturn";
            this.icoReturn.TabStop = false;
            this.icoReturn.Click += new System.EventHandler(this.icoReturn_Click);
            // 
            // Bordes
            // 
            this.Bordes.BorderRadius = 50;
            this.Bordes.ContainerControl = this;
            this.Bordes.DockIndicatorTransparencyValue = 0.6D;
            this.Bordes.TransparentWhileDrag = true;
            // 
            // iconPictureBox1
            // 
            this.iconPictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.iconPictureBox1.ForeColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.iconPictureBox1.IconColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox1.IconSize = 38;
            resources.ApplyResources(this.iconPictureBox1, "iconPictureBox1");
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.TabStop = false;
            // 
            // lbl4
            // 
            resources.ApplyResources(this.lbl4, "lbl4");
            this.lbl4.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl4.Name = "lbl4";
            // 
            // pnlError
            // 
            this.pnlError.Controls.Add(this.lbl4);
            this.pnlError.Controls.Add(this.iconPictureBox1);
            resources.ApplyResources(this.pnlError, "pnlError");
            this.pnlError.Name = "pnlError";
            // 
            // pnlLogin
            // 
            this.pnlLogin.Controls.Add(this.pnlClave);
            this.pnlLogin.Controls.Add(this.txbDocumento);
            this.pnlLogin.Controls.Add(this.pnlError);
            this.pnlLogin.Controls.Add(this.pnlErrorDocumento);
            this.pnlLogin.Controls.Add(this.btnIngresar);
            this.pnlLogin.Controls.Add(this.lbl1);
            this.pnlLogin.Controls.Add(this.lbl2);
            this.pnlLogin.Controls.Add(this.label4);
            resources.ApplyResources(this.pnlLogin, "pnlLogin");
            this.pnlLogin.Name = "pnlLogin";
            // 
            // pnlClave
            // 
            this.pnlClave.BorderRadius = 30;
            this.pnlClave.Controls.Add(this.lblNombre);
            this.pnlClave.Controls.Add(this.iconPictureBox5);
            this.pnlClave.Controls.Add(this.lblRol);
            this.pnlClave.Controls.Add(this.lbl3);
            this.pnlClave.Controls.Add(this.txbPassword);
            this.pnlClave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            resources.ApplyResources(this.pnlClave, "pnlClave");
            this.pnlClave.Name = "pnlClave";
            // 
            // lblNombre
            // 
            resources.ApplyResources(this.lblNombre, "lblNombre");
            this.lblNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lblNombre.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.lblNombre.Name = "lblNombre";
            // 
            // iconPictureBox5
            // 
            this.iconPictureBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.iconPictureBox5.ForeColor = System.Drawing.Color.Gray;
            this.iconPictureBox5.IconChar = FontAwesome.Sharp.IconChar.UserAlt;
            this.iconPictureBox5.IconColor = System.Drawing.Color.Gray;
            this.iconPictureBox5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox5.IconSize = 62;
            resources.ApplyResources(this.iconPictureBox5, "iconPictureBox5");
            this.iconPictureBox5.Name = "iconPictureBox5";
            this.iconPictureBox5.TabStop = false;
            // 
            // lblRol
            // 
            resources.ApplyResources(this.lblRol, "lblRol");
            this.lblRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.lblRol.ForeColor = System.Drawing.Color.Gray;
            this.lblRol.Name = "lblRol";
            // 
            // pnlErrorDocumento
            // 
            this.pnlErrorDocumento.Controls.Add(this.iconPictureBox6);
            this.pnlErrorDocumento.Controls.Add(this.lbl6);
            resources.ApplyResources(this.pnlErrorDocumento, "pnlErrorDocumento");
            this.pnlErrorDocumento.Name = "pnlErrorDocumento";
            // 
            // iconPictureBox6
            // 
            this.iconPictureBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.iconPictureBox6.ForeColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox6.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.iconPictureBox6.IconColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox6.IconSize = 90;
            resources.ApplyResources(this.iconPictureBox6, "iconPictureBox6");
            this.iconPictureBox6.Name = "iconPictureBox6";
            this.iconPictureBox6.TabStop = false;
            // 
            // lbl6
            // 
            resources.ApplyResources(this.lbl6, "lbl6");
            this.lbl6.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl6.Name = "lbl6";
            // 
            // pnlUsuarioBloqueado
            // 
            this.pnlUsuarioBloqueado.Controls.Add(this.btnReturn);
            this.pnlUsuarioBloqueado.Controls.Add(this.iconPictureBox4);
            this.pnlUsuarioBloqueado.Controls.Add(this.lbl5);
            resources.ApplyResources(this.pnlUsuarioBloqueado, "pnlUsuarioBloqueado");
            this.pnlUsuarioBloqueado.Name = "pnlUsuarioBloqueado";
            // 
            // btnReturn
            // 
            this.btnReturn.Animated = true;
            this.btnReturn.AutoRoundedCorners = true;
            this.btnReturn.BorderColor = System.Drawing.Color.LightGray;
            this.btnReturn.BorderRadius = 25;
            this.btnReturn.CustomBorderColor = System.Drawing.Color.Green;
            this.btnReturn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReturn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReturn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReturn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReturn.FillColor = System.Drawing.Color.Firebrick;
            this.btnReturn.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.btnReturn, "btnReturn");
            this.btnReturn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // iconPictureBox4
            // 
            this.iconPictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.iconPictureBox4.ForeColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox4.IconChar = FontAwesome.Sharp.IconChar.ExclamationCircle;
            this.iconPictureBox4.IconColor = System.Drawing.Color.Firebrick;
            this.iconPictureBox4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox4.IconSize = 90;
            resources.ApplyResources(this.iconPictureBox4, "iconPictureBox4");
            this.iconPictureBox4.Name = "iconPictureBox4";
            this.iconPictureBox4.TabStop = false;
            // 
            // lbl5
            // 
            resources.ApplyResources(this.lbl5, "lbl5");
            this.lbl5.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl5.Name = "lbl5";
            // 
            // cmbIdioma
            // 
            this.cmbIdioma.BackColor = System.Drawing.Color.Transparent;
            this.cmbIdioma.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbIdioma.BorderRadius = 17;
            this.cmbIdioma.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbIdioma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdioma.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.cmbIdioma.FocusedColor = System.Drawing.Color.Gray;
            this.cmbIdioma.FocusedState.BorderColor = System.Drawing.Color.Gray;
            resources.ApplyResources(this.cmbIdioma, "cmbIdioma");
            this.cmbIdioma.ForeColor = System.Drawing.Color.Silver;
            this.cmbIdioma.Name = "cmbIdioma";
            this.cmbIdioma.SelectionChangeCommitted += new System.EventHandler(this.cmbIdioma_SelectionChangeCommitted);
            // 
            // frmLogin
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlUsuarioBloqueado);
            this.Controls.Add(this.pnlExit);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.icoMinimize);
            this.Controls.Add(this.icoExit);
            this.Controls.Add(this.cmbIdioma);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLogin";
            this.Load += new System.EventHandler(this.frmLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoMinimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoExit)).EndInit();
            this.pnlExit.ResumeLayout(false);
            this.pnlExit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icoReturn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            this.pnlError.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.pnlClave.ResumeLayout(false);
            this.pnlClave.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox5)).EndInit();
            this.pnlErrorDocumento.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox6)).EndInit();
            this.pnlUsuarioBloqueado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnIngresar;
        private Guna.UI2.WinForms.Guna2TextBox txbPassword;
        private Guna.UI2.WinForms.Guna2TextBox txbDocumento;
        private FontAwesome.Sharp.IconPictureBox icoMinimize;
        private FontAwesome.Sharp.IconPictureBox icoExit;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2Panel pnlExit;
        private FontAwesome.Sharp.IconPictureBox icoReturn;
        private Guna.UI2.WinForms.Guna2Button btnExit;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox2;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2BorderlessForm Bordes;
        private Guna.UI2.WinForms.Guna2Panel pnlError;
        private System.Windows.Forms.Label lbl4;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private Guna.UI2.WinForms.Guna2Panel pnlLogin;
        private System.Windows.Forms.Timer tmrBloqueo;
        private Guna.UI2.WinForms.Guna2Panel pnlUsuarioBloqueado;
        private Guna.UI2.WinForms.Guna2Button btnReturn;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox4;
        private System.Windows.Forms.Label lbl5;
        private Guna.UI2.WinForms.Guna2Panel pnlClave;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.Label lblNombre;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox5;
        private Guna.UI2.WinForms.Guna2Panel pnlErrorDocumento;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox6;
        private System.Windows.Forms.Label lbl6;
        private Guna.UI2.WinForms.Guna2ComboBox cmbIdioma;
    }
}

