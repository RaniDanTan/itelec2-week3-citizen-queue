using System;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblStatus.Text = "Ready";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string entry = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(entry))
            {
                lblStatus.Text = "Error: Please enter a valid name.";
                MessageBox.Show("Please enter a name before adding.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            lstQueue.Items.Add(entry);
            txtName.Clear();
            txtName.Focus();
            lblStatus.Text = $"Added \"{entry}\" to the queue.";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex == -1)
            {
                lblStatus.Text = "Notice: Select an item first.";
                MessageBox.Show("Please select an item from the list to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string selectedItem = lstQueue.SelectedItem.ToString();
            DialogResult result = MessageBox.Show($"Remove \"{selectedItem}\" from the queue?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
                lblStatus.Text = $"Removed \"{selectedItem}\".";
            }
            else
            {
                lblStatus.Text = $"Removal canceled. \"{selectedItem}\" was kept.";
            }
        }
    }
}