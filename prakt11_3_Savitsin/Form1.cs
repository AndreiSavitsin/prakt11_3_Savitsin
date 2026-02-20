using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prakt11_3_Savitsin
{
    public partial class Robots : Form
    {
        public int count = 0;
        public int[] box = new int[3];
        public Robots()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Robot[] robots = new Robot[3];
                for (int i = 0; i < 3; i++)
                {
                    robots[i] = new Robot();
                }
                if (Convert.ToInt32(textBox1.Text) <= 0 || Convert.ToInt32(textBox2.Text) <= 0 || Convert.ToInt32(textBox3.Text) <= 0)
                {
                    MessageBox.Show("Здоровье не может быть отрицательным");
                }
                else
                {
                    if (count == 0)
                    {
                        robots[0].SetLife(Convert.ToInt32(textBox1.Text));
                        robots[1].SetLife(Convert.ToInt32(textBox2.Text));
                        robots[2].SetLife(Convert.ToInt32(textBox3.Text));
                        count++;
                    }
                    else
                    {
                        robots[0].SetLife(box[0]);
                        robots[1].SetLife(box[1]);
                        robots[2].SetLife(box[2]);

                        textBox1.Visible = false;
                        textBox2.Visible = false;
                        textBox3.Visible = false;
                    }
                    
                    int startLife = robots[0].GetLife();
                    label1.Text = "Количество жизней робота1 в начале игры: " + robots[0].GetLife();
                    label3.Text = "Количество жизней робота2 в начале игры: " + robots[1].GetLife();
                    label5.Text = "Количество жизней робота3 в начале игры: " + robots[2].GetLife();
                    robots[0].min(startLife);
                    robots[0].kol(startLife, new Robot[] { robots[1], robots[2] });
                    label2.Text = "Количество жизней робота1 в конце игры: " + robots[0].GetLife();
                    label4.Text = "Количество жизней робота2 в конце игры: " + robots[1].GetLife();
                    label6.Text = "Количество жизней робота3 в конце игры: " + robots[2].GetLife();

                    box[0] = robots[0].GetLife();
                    box[1] = robots[1].GetLife();
                    box[2] = robots[2].GetLife();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода");
            }
        }
    }
}
