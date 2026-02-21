using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication45
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void abcSave_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;

            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                progressBar1.Refresh();
                System.Threading.Thread.Sleep(10);
            }
            try
            {
                if (abcName.Text == "" && Age.Text == "")
                {
                    MessageBox.Show("PLease enter a name.");
                }

                string name = (abcName.Text);
                int age - int.Parse(txtAge.Text);
                
                abcPreview.Text = ("Name: {name}, ID: {ID}");

                tabCrlForm.SelectedIndex = 1;
                abcName.Clear();
                abcID.Clear();
            }
            catch
            {
                MessageBox.Show("Something went wrong: " + ex.Message
                    + "\n" + ex.StackTrace);
            }
        }


        private void abcUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog{};
            openFileDialog.Filter = "Image File* .jpg;*jpeg;*.png;";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(_imagePath);
                tabCrlForm.selectedTab = tabPage1;
            }
        }
    
public  string imagePath { get; set; }}
}
        