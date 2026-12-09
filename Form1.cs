namespace Week3_Prototype
{
    // Main task: add names to a queue and remove a selected one safely.
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Add: validate first, then change data, then report the result.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a name before adding.",
                    "Missing input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Status: Nothing added. The name field is empty.";
                txtName.Clear();
                txtName.Focus();
                return;
            }

            lstQueue.Items.Add(name);
            lblStatus.Text = $"Status: \"{name}\" added. Queue count: {lstQueue.Items.Count}.";
            txtName.Clear();
            txtName.Focus();
        }

        // Remove: handle no selection, require confirmation, preserve item if canceled.
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an item in the queue to remove.",
                    "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = "Status: Nothing removed. No item is selected.";
                return;
            }

            string name = lstQueue.SelectedItem?.ToString() ?? string.Empty;

            DialogResult result = MessageBox.Show(
                $"Remove \"{name}\" from the queue?",
                "Confirm removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = $"Status: Removal canceled. \"{name}\" was kept.";
                return;
            }

            lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
            lblStatus.Text = $"Status: \"{name}\" removed. Queue count: {lstQueue.Items.Count}.";
        }
    }
}
