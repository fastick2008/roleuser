using RolesUsers.ADO.NET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace RolesUsers
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }
        public static Users Enter_User;
        private void FormDirector_Load(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            label2.Text = FormDirector.Enter_User.First_Name + " " + FormDirector.Enter_User.Second_Name;
            label3.Text = model.Roles.First(x => x.ID == FormDirector.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + FormDirector.Enter_User.Pictures);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
