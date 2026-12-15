namespace Mikrotik_Administrador.Items
{
    partial class PlanesyMikrotiks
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
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.lblInfoPlan = new System.Windows.Forms.Label();
            this.lblPlan = new System.Windows.Forms.Label();
            this.CBPlanes = new System.Windows.Forms.ComboBox();
            this.lblMikrotik = new System.Windows.Forms.Label();
            this.CBMikrotiks = new System.Windows.Forms.ComboBox();
            this.btnContinuar = new System.Windows.Forms.Button();
            this.panelContenedor.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContenedor
            // 
            this.panelContenedor.Controls.Add(this.lblInfoPlan);
            this.panelContenedor.Controls.Add(this.lblPlan);
            this.panelContenedor.Controls.Add(this.CBPlanes);
            this.panelContenedor.Controls.Add(this.lblMikrotik);
            this.panelContenedor.Controls.Add(this.CBMikrotiks);
            this.panelContenedor.Controls.Add(this.btnContinuar);
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(0, 0);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Padding = new System.Windows.Forms.Padding(20);
            this.panelContenedor.Size = new System.Drawing.Size(509, 274);
            this.panelContenedor.TabIndex = 4;
            // 
            // lblInfoPlan
            // 
            this.lblInfoPlan.AutoSize = true;
            this.lblInfoPlan.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblInfoPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblInfoPlan.Location = new System.Drawing.Point(24, 177);
            this.lblInfoPlan.Name = "lblInfoPlan";
            this.lblInfoPlan.Size = new System.Drawing.Size(408, 23);
            this.lblInfoPlan.TabIndex = 10;
            this.lblInfoPlan.Text = "Información de plan: Costo $0.00, Velocidad 0M/0M";
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblPlan.Location = new System.Drawing.Point(23, 90);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(52, 25);
            this.lblPlan.TabIndex = 8;
            this.lblPlan.Text = "Plan:";
            // 
            // CBPlanes
            // 
            this.CBPlanes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBPlanes.FormattingEnabled = true;
            this.CBPlanes.Location = new System.Drawing.Point(28, 129);
            this.CBPlanes.Name = "CBPlanes";
            this.CBPlanes.Size = new System.Drawing.Size(374, 33);
            this.CBPlanes.TabIndex = 9;
            this.CBPlanes.SelectedIndexChanged += new System.EventHandler(this.CBPlanes_SelectedIndexChanged);
            // 
            // lblMikrotik
            // 
            this.lblMikrotik.AutoSize = true;
            this.lblMikrotik.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMikrotik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(115)))), ((int)(((byte)(126)))));
            this.lblMikrotik.Location = new System.Drawing.Point(23, 9);
            this.lblMikrotik.Name = "lblMikrotik";
            this.lblMikrotik.Size = new System.Drawing.Size(87, 25);
            this.lblMikrotik.TabIndex = 6;
            this.lblMikrotik.Text = "Mikrotik:";
            // 
            // CBMikrotiks
            // 
            this.CBMikrotiks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBMikrotiks.FormattingEnabled = true;
            this.CBMikrotiks.Location = new System.Drawing.Point(28, 48);
            this.CBMikrotiks.Name = "CBMikrotiks";
            this.CBMikrotiks.Size = new System.Drawing.Size(374, 33);
            this.CBMikrotiks.TabIndex = 7;
            this.CBMikrotiks.SelectedIndexChanged += new System.EventHandler(this.CBMikrotiks_SelectedIndexChanged);
            // 
            // btnContinuar
            // 
            this.btnContinuar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinuar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnContinuar.ForeColor = System.Drawing.Color.White;
            this.btnContinuar.Location = new System.Drawing.Point(366, 224);
            this.btnContinuar.Name = "btnContinuar";
            this.btnContinuar.Size = new System.Drawing.Size(120, 38);
            this.btnContinuar.TabIndex = 5;
            this.btnContinuar.Text = "Continuar";
            this.btnContinuar.UseVisualStyleBackColor = false;
            this.btnContinuar.Click += new System.EventHandler(this.btnContinuar_Click);
            // 
            // PlanesyMikrotiks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(509, 274);
            this.Controls.Add(this.panelContenedor);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PlanesyMikrotiks";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.PlanesyMikrotiks_Load);
            this.panelContenedor.ResumeLayout(false);
            this.panelContenedor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Button btnContinuar;
        private System.Windows.Forms.Label lblMikrotik;
        private System.Windows.Forms.ComboBox CBMikrotiks;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox CBPlanes;
        private System.Windows.Forms.Label lblInfoPlan;
    }
}