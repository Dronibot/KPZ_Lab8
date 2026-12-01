using System;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string species = string.IsNullOrWhiteSpace(textBox1.Text) ? "Дерево" : textBox1.Text;
            int height = (int)numericUpDown1.Value;

            ITree tree = new Tree(species, height);

            if (checkBox1.Checked)
            {
                tree = new ConsoleDisplayDecorator(tree);
            }

            if (checkBox2.Checked)
            {
                var visual = new VisualDisplayDecorator(tree);
                visual.Displayed += line => listBox1.Items.Add(line);
                tree = visual;
            }

            tree.Display();

            if (!checkBox1.Checked && !checkBox2.Checked)
            {
                MessageBox.Show("Дерево створено, але жоден декоратор не додано - нічого не відображено.\n" +
                                 "Опис дерева: " + tree.Describe());
            }
        }
    }
}
