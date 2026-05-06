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
    public partial class Form查询 : Form
    {
        private Form查询()
        {
            InitializeComponent();
        }

        private static Form查询 _instances;

        public static Form查询 instances
        {
            get
            {
                if (_instances == null)
                {
                    _instances = new Form查询();
                    
                }
                return _instances;
            }
        }
        private void Form查询_Load(object sender, EventArgs e)
        {
            GridViewHelper.AddColumns(Form查询.instances.dataGridView1, new string[] { "学号", "姓名" ,"年龄"});
        }
        public void Select()
        {
            Dictionary<string, string> dic = FileHelper20264.GetKeyValuePairs(Form1.path,"学号");
            List< string> list = dic.Keys.ToList();

            GridViewHelper.Clear(Form查询.instances.dataGridView1);

            list.ForEach(key =>
            {
                string value = dic[key];
                GridViewHelper.AddRow(Form查询.instances.dataGridView1, new string[] { key, value.Split('-')[0], value.Split('-')[1] });

            } );
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
