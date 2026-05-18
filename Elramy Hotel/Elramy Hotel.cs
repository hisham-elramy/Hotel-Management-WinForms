using Elramy_Hotel.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Elramy_Hotel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbView.SelectedItem.ToString() == "Details")
                lvClients.View = View.Details;

            else if (cbView.SelectedItem.ToString() == "Large Icons")
                lvClients.View = View.LargeIcon;

            else if (cbView.SelectedItem.ToString() == "Small Icons")
                lvClients.View = View.SmallIcon;

            else if (cbView.SelectedItem.ToString() == "Tile")
                lvClients.View = View.Tile;

            else if (cbView.SelectedItem.ToString() == "List")
                lvClients.View = View.List;
            
        }

        private void UpdateProgress() 
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 20;

            int Fileds = 0;

            if (!string.IsNullOrEmpty(txtEnterID.Text))
                Fileds++;

            if (!string.IsNullOrEmpty(txtEnterName.Text))
                Fileds++;

            if (!string.IsNullOrEmpty(txtEnterEmail.Text))
                Fileds++;

            if (!string.IsNullOrEmpty(txtEnterPhone.Text))
                Fileds++;

            if (rbFemale.Checked || rbMale.Checked)
                Fileds++;

            if (dateTimePicker1.Checked)
                Fileds++;

            progressBar1.Value = (Fileds * 100) / 6;
            
        }

        private void DesignListView() 
        {
            lvClients.GridLines = true;

            lvClients.Columns.Add("ID", 100);
            lvClients.Columns.Add("Name", 150);
            lvClients.Columns.Add("Email", 150);
            lvClients.Columns.Add("Phone", 100);
            lvClients.Columns.Add("Start Date", 150);
            lvClients.Columns.Add("End Date", 150);

        }

        private void ClearLabels() 
        {
            lblShowEmail.Text = "";
            lblShowEndDate.Text = "";
            lblShowID.Text = "";
            lblShowName.Text = "";
            lblShowPhone.Text = "";

        }

        private void DesignDateTimePicker() 
        {
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker1.ShowCheckBox = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DesignListView();
            ClearLabels();
            DesignDateTimePicker();

            this.Text = "Elramy Hotel";
        }

        private void txtEnterID_TextChanged(object sender, EventArgs e)
        {
            lblShowID.Text = txtEnterID.Text;
        }

        private void txtEnterName_TextChanged(object sender, EventArgs e)
        {
            lblShowName.Text = txtEnterName.Text;
        }

        private void txtEnterEmail_TextChanged(object sender, EventArgs e)
        {
            lblShowEmail.Text = txtEnterEmail.Text;
        }

        private void txtEnterPhone_TextChanged(object sender, EventArgs e)
        {
            lblShowPhone.Text = txtEnterPhone.Text;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            UpdateProgress();

            lblShowEndDate.Text = dateTimePicker1.Value.ToShortDateString();
        }

        private void AddNotification(string ClientName) 
        {
            notifyIcon1.Icon = SystemIcons.Application;
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.BalloonTipText = "Client Added Successfully!\n" + ClientName + " Was Added!";
            notifyIcon1.BalloonTipTitle = "Elramy Hotel";
            notifyIcon1.ShowBalloonTip(1000);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtEnterID.Text == "" || txtEnterEmail.Text == "" || txtEnterName.Text == "" || txtEnterPhone.Text == "")
            {
                MessageBox.Show("Data Not Complete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ListViewItem Item = new ListViewItem(txtEnterID.Text);

            Item.SubItems.Add(txtEnterName.Text);
            Item.SubItems.Add(txtEnterEmail.Text);
            Item.SubItems.Add(txtEnterPhone.Text);
            Item.SubItems.Add(DateTime.Now.ToString());
            Item.SubItems.Add(dateTimePicker1.Value.ToLongDateString());

            if (rbMale.Checked)
                Item.ImageIndex = 1;

            else
                Item.ImageIndex = 0;

            lvClients.Items.Add(Item);

            AddNotification(lblShowName.Text);
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProgress();

            pictureBox1.Image = Resources.boy;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProgress();

            pictureBox1.Image = Resources.girl;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            lvClients.Items.Remove(lvClients.SelectedItems[0]);
        }

        private void txtEnterID_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void txtEnterName_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void txtEnterEmail_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void txtEnterPhone_Leave(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void notifyIcon1_BalloonTipClicked(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome In Our Hotel", "Elramy Hotel", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
