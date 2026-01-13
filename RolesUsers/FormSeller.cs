using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RolesUsers.ADO.NET;

namespace RolesUsers
{
    public partial class FormSeller : Form
    {
        public FormSeller()
        {
            InitializeComponent();
        }
        public static Users Enter_User;
        private void FormSeller_Load(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            label2.Text = FormSeller.Enter_User.First_Name + " " + FormSeller.Enter_User.Second_Name;
            label3.Text = model.Roles.First(x => x.ID == FormSeller.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + FormSeller.Enter_User.Pictures);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
