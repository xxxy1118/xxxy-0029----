namespace xxxy_0029_窗体_学生系统
{
    partial class Form增加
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
            this.txt_age = new System.Windows.Forms.Label();
            this.textBox1_age = new System.Windows.Forms.TextBox();
            this.txt_name = new System.Windows.Forms.Label();
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_age
            // 
            this.txt_age.AutoSize = true;
            this.txt_age.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_age.Location = new System.Drawing.Point(260, 97);
            this.txt_age.Name = "txt_age";
            this.txt_age.Size = new System.Drawing.Size(55, 16);
            this.txt_age.TabIndex = 0;
            this.txt_age.Text = "年龄：";
            // 
            // textBox1_age
            // 
            this.textBox1_age.Location = new System.Drawing.Point(321, 92);
            this.textBox1_age.Name = "textBox1_age";
            this.textBox1_age.Size = new System.Drawing.Size(100, 21);
            this.textBox1_age.TabIndex = 1;
            this.textBox1_age.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txt_name
            // 
            this.txt_name.AutoSize = true;
            this.txt_name.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_name.Location = new System.Drawing.Point(260, 134);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(55, 16);
            this.txt_name.TabIndex = 0;
            this.txt_name.Text = "姓名：";
            // 
            // textBox_name
            // 
            this.textBox_name.Location = new System.Drawing.Point(321, 134);
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.Size = new System.Drawing.Size(100, 21);
            this.textBox_name.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(290, 180);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(96, 50);
            this.button1.TabIndex = 2;
            this.button1.Text = "增加";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form增加
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox_name);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.textBox1_age);
            this.Controls.Add(this.txt_age);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form增加";
            this.Text = "Form增加";
            this.Load += new System.EventHandler(this.Form增加_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txt_age;
        private System.Windows.Forms.TextBox textBox1_age;
        private System.Windows.Forms.Label txt_name;
        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.Button button1;
    }
}