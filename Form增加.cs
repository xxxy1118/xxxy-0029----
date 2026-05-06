using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xxxy_0029_窗体_学生系统
{
    public partial class Form增加 : Form
    {
        private Form增加()
        {
            InitializeComponent();
        }

        private static Form增加 _instances;

        public static Form增加 instances
        {
            get {
                if (_instances == null)
                {
                    _instances = new Form增加();
                }
                return _instances;
            }
        }


        private void Form增加_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //增加按钮
            //GridViewHelper.AddRow(Form查询.instances.dataGridView1,
            //new string[]{ textBox1.Text.Trim(), textBox2.Text.Trim() });
            string id = new Random().Next(1000, 9999).ToString();
            string name = textBox_name.Text.Trim();
            string age = textBox1_age.Text.Trim();
            FileHelper20264.Set_ini_data("学号", id, name + "-" + age, Form1.path);


            textBox1_age.Text = null;
            textBox_name.Text = null;
            MessageBox.Show("增加成功");
        }
    }
}
