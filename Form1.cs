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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static string path = System.Windows.Forms.Application.StartupPath+"/DB.ini";

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_增加_Click(object sender, EventArgs e)
        {
            // 1. 获取Form增加的单例实例
            Form增加 form = Form增加.instances;

            // 2. 清空panel3里的所有控件
            panel3.Controls.Clear();

            // 3. 关键设置：让窗体可以被嵌入到其他控件里
            form.TopLevel = false; // 取消顶级控件
            form.FormBorderStyle = FormBorderStyle.None; // 去掉窗体边框，看起来和页面融为一体
            form.Dock = DockStyle.Fill; // 铺满整个panel3

            // 4. 添加到panel3并显示
            panel3.Controls.Add(form);
            form.Show(); // 必须调用Show()，否则不会显示

        }

        private void btn_查询_Click(object sender, EventArgs e)
        {
            // 1. 获取Form查询的单例实例
            Form查询 form = Form查询.instances;

            // 2. 清空panel3里的所有控件
            panel3.Controls.Clear();

            // 3. 关键设置：让窗体可以被嵌入到其他控件里
            form.TopLevel = false; // 取消顶级控件
            form.FormBorderStyle = FormBorderStyle.None; // 去掉窗体边框，看起来和页面融为一体
            form.Dock = DockStyle.Fill; // 铺满整个panel3

            // 4. 添加到panel3并显示
            panel3.Controls.Add(form);
            form.Show(); // 必须调用Show()，否则不会显示
            form.Select();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_删除_Click(object sender, EventArgs e)
        {

        }
    }
}
