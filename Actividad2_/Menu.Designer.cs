namespace Actividad2_
{
    partial class Menu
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
            saludoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            datosPersonalesToolStripMenuItem = new ToolStripMenuItem();
            operacionesBasicasToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // saludoToolStripMenuItem
            // 
            saludoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            saludoToolStripMenuItem.Name = "saludoToolStripMenuItem";
            saludoToolStripMenuItem.Size = new Size(55, 20);
            saludoToolStripMenuItem.Text = "Saludo";
            saludoToolStripMenuItem.Click += saludoToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(96, 22);
            salirToolStripMenuItem.Text = "Salir";
            // 
            // datosPersonalesToolStripMenuItem
            // 
            datosPersonalesToolStripMenuItem.Name = "datosPersonalesToolStripMenuItem";
            datosPersonalesToolStripMenuItem.Size = new Size(108, 20);
            datosPersonalesToolStripMenuItem.Text = "Datos personales";
            datosPersonalesToolStripMenuItem.Click += datosPersonalesToolStripMenuItem_Click_1;
            // 
            // operacionesBasicasToolStripMenuItem
            // 
            operacionesBasicasToolStripMenuItem.Name = "operacionesBasicasToolStripMenuItem";
            operacionesBasicasToolStripMenuItem.Size = new Size(126, 20);
            operacionesBasicasToolStripMenuItem.Text = "Operaciones basicas";
            operacionesBasicasToolStripMenuItem.Click += operacionesBasicasToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem1
            // 
            salirToolStripMenuItem1.Name = "salirToolStripMenuItem1";
            salirToolStripMenuItem1.Size = new Size(41, 20);
            salirToolStripMenuItem1.Text = "Salir";
            salirToolStripMenuItem1.Click += salirToolStripMenuItem1_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { saludoToolStripMenuItem, datosPersonalesToolStripMenuItem, operacionesBasicasToolStripMenuItem, salirToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Menu";
            Text = "Menu";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripMenuItem saludoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem datosPersonalesToolStripMenuItem;
        private ToolStripMenuItem operacionesBasicasToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem1;
        private MenuStrip menuStrip1;
    }
}
