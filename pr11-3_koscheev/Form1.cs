using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr11_3_koscheev
{
    public partial class RobotForm : Form
    {
        public RobotForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            int amount=0;
            Robot robot1 = new Robot();
            Robot robot2 = new Robot();
            Robot robot3 = new Robot();
            robot1.Kollife = Convert.ToInt32(textBoxLife.Text);
            robot2.Kollife = Convert.ToInt32(textBox1.Text);
            robot3.Kollife = Convert.ToInt32(textBox2.Text);
            int startLife1 = robot1.Kollife;
            int startLife2 = robot2.Kollife;
            int startLife3 = robot3.Kollife;
            robot1.DecreaseLife();
            robot2.DecreaseLife();
            robot3.DecreaseLife();
            int fecreasePercent1 = ((startLife1 - robot1.Kollife) * 100) / startLife1;
            int fecreasePercent2 = ((startLife2 - robot1.Kollife) * 100) / startLife2;
            int fecreasePercent3= ((startLife3 - robot1.Kollife) * 100) / startLife3;
            robot1.InOtherRobotsLife(amount);
            labelResult.Text = $"Робот1: было {startLife1} ,\n стало: {robot1.Kollife}";
            label3.Text = $"Робот2: было {startLife2} ,\n стало: {robot2.Kollife}";
            label6.Text = $"Робот3: было {startLife3} ,\n стало: {robot3.Kollife}";
        }
    }
}
