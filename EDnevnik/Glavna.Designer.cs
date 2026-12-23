namespace EDnevnik
{
    partial class Glavna
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.jedanBezToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.osobeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jedanSaFKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabelaBezToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabelaSaFKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.izvestajiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbl_user = new System.Windows.Forms.ToolStripLabel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.jedanBezToolStripMenuItem,
                this.jedanSaFKToolStripMenuItem,
                this.tabelaBezToolStripMenuItem,
                this.tabelaSaFKToolStripMenuItem,
                this.izvestajiToolStripMenuItem,
                this.lbl_user });
            this.menuStrip1.Name = "menuStrip1";
            this.jedanBezToolStripMenuItem.DropDownItems.Add(this.osobeToolStripMenuItem);
            this.jedanBezToolStripMenuItem.Text = "Jedan Bez";
            this.osobeToolStripMenuItem.Text = "Osobe";
            this.osobeToolStripMenuItem.Click += new System.EventHandler(this.osobeToolStripMenuItem_Click);
            this.jedanSaFKToolStripMenuItem.Text = "Jedan SaFK";
            this.tabelaBezToolStripMenuItem.Text = "Tabela Bez";
            this.tabelaSaFKToolStripMenuItem.Text = "Tabela SaFK";
            this.izvestajiToolStripMenuItem.Text = "Izvestaji";
            this.lbl_user.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lbl_user.Name = "lbl_user";
            this.ClientSize = new System.Drawing.Size(680, 230);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Glavna";
            this.Text = "Glavna";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Glavna_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem jedanBezToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem osobeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jedanSaFKToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tabelaBezToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tabelaSaFKToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem izvestajiToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel lbl_user;
    }
}
