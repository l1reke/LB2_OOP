using System;
using System.Windows.Forms;

namespace oop2
{
    public partial class Form1 : Form
    {
        StringLinkedList list = new StringLinkedList();

        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateList()
        {
            listBox1.Items.Clear();

            foreach (var item in list.ToList())
            {
                listBox1.Items.Add(item);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть значення!");
                return;
            }

            list.Add(textBox1.Text);
            UpdateList();
            textBox1.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть значення!");
                return;
            }

            list.Remove(textBox1.Text);
            UpdateList();
            textBox1.Clear();
        }

        private void btnRemoveFrom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть значення!");
                return;
            }

            list.RemoveFrom(textBox1.Text);
            UpdateList();
            textBox1.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            list.Clear();
            UpdateList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}