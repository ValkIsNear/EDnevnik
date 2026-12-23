namespace EDnevnik
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbl_naslov = new System.Windows.Forms.Label();
            this.lbl_email = new System.Windows.Forms.Label();
            this.lbl_pass = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.txt_pass = new System.Windows.Forms.TextBox();
            this.btn_ok = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lbl_naslov.AutoSize = true;
            this.lbl_naslov.Location = new System.Drawing.Point(135, 40);
            this.lbl_naslov.Name = "lbl_naslov";
            this.lbl_naslov.Text = "Dobrodosli! Da biste nastavili unesite:";
            this.lbl_email.AutoSize = true;
            this.lbl_email.Location = new System.Drawing.Point(80, 93);
            this.lbl_email.Name = "lbl_email";
            this.lbl_email.Text = "E-mail";
            this.lbl_pass.AutoSize = true;
            this.lbl_pass.Location = new System.Drawing.Point(80, 133);
            this.lbl_pass.Name = "lbl_pass";
            this.lbl_pass.Text = "Lozinka";
            this.txt_name.Location = new System.Drawing.Point(140, 90);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(200, 20);
            this.txt_name.TabIndex = 0;
            this.txt_pass.Location = new System.Drawing.Point(140, 130);
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.Size = new System.Drawing.Size(200, 20);
            this.txt_pass.TabIndex = 1;
            this.txt_pass.UseSystemPasswordChar = true;
            this.btn_ok.Location = new System.Drawing.Point(185, 185);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(80, 28);
            this.btn_ok.TabIndex = 2;
            this.btn_ok.Text = "Login";
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            this.AcceptButton = this.btn_ok;
            this.ClientSize = new System.Drawing.Size(450, 260);
            this.Controls.Add(this.lbl_naslov);
            this.Controls.Add(this.lbl_email);
            this.Controls.Add(this.lbl_pass);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.txt_pass);
            this.Controls.Add(this.btn_ok);
            this.Name = "Login";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lbl_naslov;
        private System.Windows.Forms.Label lbl_email;
        private System.Windows.Forms.Label lbl_pass;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.TextBox txt_pass;
        private System.Windows.Forms.Button btn_ok;
    }
}
