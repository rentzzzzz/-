using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class RulesForm : Form
    {
        public RulesForm()
        {
            InitializeComponent();
        }

        // Этот метод создается автоматически при двойном клике на кнопку
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрыть форму
        }
    }
}
