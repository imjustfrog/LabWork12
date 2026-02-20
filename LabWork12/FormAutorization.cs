using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LabWork12.ADO.NET;

namespace LabWork12
{
    public partial class FormAutorization : System.Windows.Forms.Form
    {
        public FormAutorization()
        {
            InitializeComponent();
        }

        public static Users Enter_User;

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            Enter_User = null;
            Model1 model = new Model1();
            Enter_User = model.Users.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == textBoxPassword.Text);
            if (Enter_User != null)
            {
                switch (Enter_User.RoleID)
                {
                    case 1:
                        FormManager formManager = new FormManager();
                        formManager.ShowDialog();
                        break;
                    case 2:
                        FormSeller FormSeller = new FormSeller();
                        FormSeller.ShowDialog();
                        break;
                    case 3:
                        FormDirector FormDirector = new FormDirector();
                        FormDirector.ShowDialog();
                        break;
                        default: throw new Exception("Роль не найдена!");
                }
            }
        }
    }
}
