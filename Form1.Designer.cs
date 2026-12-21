namespace MenuStrip
{
    partial class Form1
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
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            txtEditor = new TextBox();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            miNuevo = new ToolStripMenuItem();
            miSalir = new ToolStripMenuItem();
            verToolStripMenuItem = new ToolStripMenuItem();
            miAjuste = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, verToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "Archivo";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // txtEditor
            // 
            txtEditor.Dock = DockStyle.Fill;
            txtEditor.Location = new Point(0, 24);
            txtEditor.Multiline = true;
            txtEditor.Name = "txtEditor";
            txtEditor.Size = new Size(800, 426);
            txtEditor.TabIndex = 1;
            txtEditor.TextChanged += txtEditor_TextChanged;
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miNuevo, miSalir });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // miNuevo
            // 
            miNuevo.Name = "miNuevo";
            miNuevo.Size = new Size(180, 22);
            miNuevo.Text = "Nuevo";
            miNuevo.Click += miNuevo_Click;
            // 
            // miSalir
            // 
            miSalir.Name = "miSalir";
            miSalir.Size = new Size(180, 22);
            miSalir.Text = "Salir";
            miSalir.Click += miSalir_Click;
            // 
            // verToolStripMenuItem
            // 
            verToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miAjuste });
            verToolStripMenuItem.Name = "verToolStripMenuItem";
            verToolStripMenuItem.Size = new Size(35, 20);
            verToolStripMenuItem.Text = "Ver";
            // 
            // miAjuste
            // 
            miAjuste.CheckOnClick = true;
            miAjuste.Name = "miAjuste";
            miAjuste.Size = new Size(180, 22);
            miAjuste.Text = "Ajuste de Linea";
            miAjuste.Click += miAjuste_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtEditor);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private TextBox txtEditor;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem miNuevo;
        private ToolStripMenuItem miSalir;
        private ToolStripMenuItem verToolStripMenuItem;
        private ToolStripMenuItem miAjuste;
    }
}