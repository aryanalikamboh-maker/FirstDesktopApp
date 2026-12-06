using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FirstDesktopApp
{
    public partial class Form1 : Form
    {
        private TextBox txtName = null!;
        private TextBox txtMarks = null!;
        private ComboBox cmbType = null!;
        private Button btnSave = null!;
        private ListBox listBox1 = null!;
        private List<Person> personList = new List<Person>();

        public Form1()
        {
            InitializeComponent();
            BuildControls();
        }

        private void BuildControls()
        {
            this.Text = "Student OOP App";
            this.Size = new System.Drawing.Size(520, 340);

            txtName = new TextBox();
            txtName.Location = new System.Drawing.Point(20, 20);
            txtName.Width = 140;
            txtName.PlaceholderText = "Student Name";

            txtMarks = new TextBox();
            txtMarks.Location = new System.Drawing.Point(170, 20);
            txtMarks.Width = 70;
            txtMarks.PlaceholderText = "Marks";

            cmbType = new ComboBox();
            cmbType.Location = new System.Drawing.Point(250, 20);
            cmbType.Width = 120;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Add("Regular");
            cmbType.Items.Add("Scholarship");
            cmbType.SelectedIndex = 0;

            btnSave = new Button();
            btnSave.Location = new System.Drawing.Point(385, 19);
            btnSave.Size = new System.Drawing.Size(90, 25);
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;

            listBox1 = new ListBox();
            listBox1.Location = new System.Drawing.Point(20, 60);
            listBox1.Size = new System.Drawing.Size(455, 220);

            this.Controls.Add(txtName);
            this.Controls.Add(txtMarks);
            this.Controls.Add(cmbType);
            this.Controls.Add(btnSave);
            this.Controls.Add(listBox1);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int marks;

            if (name == "")
            {
                MessageBox.Show("Naam likho.");
                return;
            }

            if (!int.TryParse(txtMarks.Text, out marks))
            {
                MessageBox.Show("Marks number mein likho.");
                return;
            }

            Person p;
            if (cmbType.SelectedItem?.ToString() == "Scholarship")
            {
                p = new ScholarshipStudent(name, marks);
            }
            else
            {
                p = new Student(name, marks);
            }

            personList.Add(p);
            listBox1.Items.Add(p.GetSummary());

            txtName.Text = "";
            txtMarks.Text = "";
        }
    }
}