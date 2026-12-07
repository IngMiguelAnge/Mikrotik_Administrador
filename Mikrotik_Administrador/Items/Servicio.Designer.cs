namespace Mikrotik_Administrador.Items
{
    partial class Servicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Servicio));
            this.llbNombreUsuario = new System.Windows.Forms.Label();
            this.txtNombreServicio = new System.Windows.Forms.TextBox();
            this.lblMikrotik = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblPlan = new System.Windows.Forms.Label();
            this.lblPlanOriginal = new System.Windows.Forms.Label();
            this.lblMikrotikOriginal = new System.Windows.Forms.Label();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.CBCambiar = new System.Windows.Forms.CheckBox();
            this.btnCambiarPlan = new System.Windows.Forms.Button();
            this.btnCambiarPlanOriginal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // llbNombreUsuario
            // 
            this.llbNombreUsuario.AutoSize = true;
            this.llbNombreUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.llbNombreUsuario.Location = new System.Drawing.Point(24, 26);
            this.llbNombreUsuario.Name = "llbNombreUsuario";
            this.llbNombreUsuario.Size = new System.Drawing.Size(193, 25);
            this.llbNombreUsuario.TabIndex = 0;
            this.llbNombreUsuario.Text = "*Nombre del servicio:";
            // 
            // txtNombreServicio
            // 
            this.txtNombreServicio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNombreServicio.Location = new System.Drawing.Point(29, 65);
            this.txtNombreServicio.Name = "txtNombreServicio";
            this.txtNombreServicio.Size = new System.Drawing.Size(267, 33);
            this.txtNombreServicio.TabIndex = 1;
            // 
            // lblMikrotik
            // 
            this.lblMikrotik.AutoSize = true;
            this.lblMikrotik.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblMikrotik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblMikrotik.Location = new System.Drawing.Point(28, 206);
            this.lblMikrotik.Name = "lblMikrotik";
            this.lblMikrotik.Size = new System.Drawing.Size(140, 25);
            this.lblMikrotik.TabIndex = 8;
            this.lblMikrotik.Text = "Mikrotik actual:";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblTipo.Location = new System.Drawing.Point(28, 116);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(53, 25);
            this.lblTipo.TabIndex = 2;
            this.lblTipo.Text = "Tipo:";
            // 
            // txtIP
            // 
            this.txtIP.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIP.Location = new System.Drawing.Point(374, 65);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(267, 33);
            this.txtIP.TabIndex = 5;
            this.txtIP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIP_KeyPress);
            this.txtIP.Validating += new System.ComponentModel.CancelEventHandler(this.txtIP_Validating);
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblIP.Location = new System.Drawing.Point(367, 26);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(97, 25);
            this.lblIP.TabIndex = 4;
            this.lblIP.Text = "*IP Actual:";
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblPlan.Location = new System.Drawing.Point(28, 154);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(106, 25);
            this.lblPlan.TabIndex = 6;
            this.lblPlan.Text = "Plan actual:";
            // 
            // lblPlanOriginal
            // 
            this.lblPlanOriginal.AutoSize = true;
            this.lblPlanOriginal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanOriginal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblPlanOriginal.Location = new System.Drawing.Point(369, 161);
            this.lblPlanOriginal.Name = "lblPlanOriginal";
            this.lblPlanOriginal.Size = new System.Drawing.Size(112, 25);
            this.lblPlanOriginal.TabIndex = 10;
            this.lblPlanOriginal.Text = "Plan origen:";
            // 
            // lblMikrotikOriginal
            // 
            this.lblMikrotikOriginal.AutoSize = true;
            this.lblMikrotikOriginal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblMikrotikOriginal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblMikrotikOriginal.Location = new System.Drawing.Point(369, 206);
            this.lblMikrotikOriginal.Name = "lblMikrotikOriginal";
            this.lblMikrotikOriginal.Size = new System.Drawing.Size(146, 25);
            this.lblMikrotikOriginal.TabIndex = 12;
            this.lblMikrotikOriginal.Text = "Mikrotik origen:";
            // 
            // txtContraseña
            // 
            this.txtContraseña.Enabled = false;
            this.txtContraseña.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtContraseña.Location = new System.Drawing.Point(29, 355);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(267, 33);
            this.txtContraseña.TabIndex = 15;
            this.txtContraseña.Visible = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(521, 350);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 38);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // CBCambiar
            // 
            this.CBCambiar.AutoSize = true;
            this.CBCambiar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.CBCambiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.CBCambiar.Location = new System.Drawing.Point(33, 320);
            this.CBCambiar.Name = "CBCambiar";
            this.CBCambiar.Size = new System.Drawing.Size(218, 29);
            this.CBCambiar.TabIndex = 21;
            this.CBCambiar.Text = "¿Cambiar contraseña?";
            this.CBCambiar.UseVisualStyleBackColor = true;
            this.CBCambiar.CheckedChanged += new System.EventHandler(this.CBCambiar_CheckedChanged);
            // 
            // btnCambiarPlan
            // 
            this.btnCambiarPlan.BackColor = System.Drawing.Color.White;
            this.btnCambiarPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarPlan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCambiarPlan.ForeColor = System.Drawing.Color.White;
            this.btnCambiarPlan.Image = ((System.Drawing.Image)(resources.GetObject("btnCambiarPlan.Image")));
            this.btnCambiarPlan.Location = new System.Drawing.Point(33, 257);
            this.btnCambiarPlan.Name = "btnCambiarPlan";
            this.btnCambiarPlan.Size = new System.Drawing.Size(139, 41);
            this.btnCambiarPlan.TabIndex = 22;
            this.btnCambiarPlan.UseVisualStyleBackColor = false;
            this.btnCambiarPlan.Click += new System.EventHandler(this.btnCambiarPlan_Click);
            // 
            // btnCambiarPlanOriginal
            // 
            this.btnCambiarPlanOriginal.BackColor = System.Drawing.Color.White;
            this.btnCambiarPlanOriginal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarPlanOriginal.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCambiarPlanOriginal.ForeColor = System.Drawing.Color.White;
            this.btnCambiarPlanOriginal.Image = ((System.Drawing.Image)(resources.GetObject("btnCambiarPlanOriginal.Image")));
            this.btnCambiarPlanOriginal.Location = new System.Drawing.Point(374, 257);
            this.btnCambiarPlanOriginal.Name = "btnCambiarPlanOriginal";
            this.btnCambiarPlanOriginal.Size = new System.Drawing.Size(139, 41);
            this.btnCambiarPlanOriginal.TabIndex = 23;
            this.btnCambiarPlanOriginal.UseVisualStyleBackColor = false;
            this.btnCambiarPlanOriginal.Click += new System.EventHandler(this.btnCambiarPlanOriginal_Click);
            // 
            // Servicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(679, 403);
            this.Controls.Add(this.btnCambiarPlanOriginal);
            this.Controls.Add(this.btnCambiarPlan);
            this.Controls.Add(this.CBCambiar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtContraseña);
            this.Controls.Add(this.lblMikrotikOriginal);
            this.Controls.Add(this.lblPlanOriginal);
            this.Controls.Add(this.lblPlan);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.lblIP);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblMikrotik);
            this.Controls.Add(this.txtNombreServicio);
            this.Controls.Add(this.llbNombreUsuario);
            this.Name = "Servicio";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Servicio_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label llbNombreUsuario;
        private System.Windows.Forms.TextBox txtNombreServicio;
        private System.Windows.Forms.Label lblMikrotik;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.Label lblPlanOriginal;
        private System.Windows.Forms.Label lblMikrotikOriginal;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.CheckBox CBCambiar;
        private System.Windows.Forms.Button btnCambiarPlan;
        private System.Windows.Forms.Button btnCambiarPlanOriginal;
    }
}