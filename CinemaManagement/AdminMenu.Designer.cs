namespace CinemaManagement
{
    partial class AdminMenu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.управлениеФильмамиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.управлениеСеансамиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.просмотрОтчетовToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.управлениеФильмамиToolStripMenuItem,
            this.управлениеСеансамиToolStripMenuItem,
            this.просмотрОтчетовToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // управлениеФильмамиToolStripMenuItem
            // 
            this.управлениеФильмамиToolStripMenuItem.Name = "управлениеФильмамиToolStripMenuItem";
            this.управлениеФильмамиToolStripMenuItem.Size = new System.Drawing.Size(215, 29);
            this.управлениеФильмамиToolStripMenuItem.Text = "Управление фильмами";
            this.управлениеФильмамиToolStripMenuItem.Click += new System.EventHandler(this.управлениеФильмамиToolStripMenuItem_Click);
            // 
            // управлениеСеансамиToolStripMenuItem
            // 
            /*this.управлениеСеансамиToolStripMenuItem.Name = "управлениеСеансамиToolStripMenuItem";
            this.управлениеСеансамиToolStripMenuItem.Size = new System.Drawing.Size(206, 29);
            this.управлениеСеансамиToolStripMenuItem.Text = "Управление сеансами";
            this.управлениеСеансамиToolStripMenuItem.Click += new System.EventHandler(this.управлениеСеансамиToolStripMenuItem_Click);
            // */
            // просмотрОтчетовToolStripMenuItem
            // 
            this.просмотрОтчетовToolStripMenuItem.Name = "просмотрОтчетовToolStripMenuItem";
            this.просмотрОтчетовToolStripMenuItem.Size = new System.Drawing.Size(183, 29);
            this.просмотрОтчетовToolStripMenuItem.Text = "Просмотр отчетов";
            this.просмотрОтчетовToolStripMenuItem.Click += new System.EventHandler(this.просмотрОтчетовToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(80, 29);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // AdminMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "AdminMenu";
            this.Text = "Меню админа";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem управлениеФильмамиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem управлениеСеансамиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem просмотрОтчетовToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
    }
}