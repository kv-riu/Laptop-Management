using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.MessageBox;
using Excel = Microsoft.Office.Interop.Excel;
using System.Globalization;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace LaptopManagement
{
    public partial class Form1 : Form
    {
        public List<Laptop> Laptops = new List<Laptop>();
        public int loadData = 0;
        static string ProjectPath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName; // path = "./LaptopManagement"
        string ExcelPath = ProjectPath + "\\Data\\LaptopList.xlsx";
        DataTable dataTable;
        BindingSource binding = new BindingSource();
        LaptopDBDataContext db = new LaptopDBDataContext();
        public Form1()
        {
            InitializeComponent();
            // Initialize DataTable structure

            picLaptopImage.Image = Image.FromFile(ProjectPath + "\\Images\\defaultLaptop.png");
            picLaptopImage.SizeMode = PictureBoxSizeMode.Zoom;
        }
        private void btnCloseApplication_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dgwLaptopList_SelectionChanged(object sender, EventArgs e)
        {
            if(dgwLaptopList.Focused == false || dgwLaptopList.CurrentCell == null || dgwLaptopList.CurrentRow == null)
            {
                return;
            }
            var selectedLaptop = dgwLaptopList.CurrentRow.DataBoundItem as Laptop;
            if (selectedLaptop == null)
            {
                return;
            }
            int CurrentLaptopIndex = dgwLaptopList.CurrentRow.Index;
            string SelectedLaptopID = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[0].Value.ToString();
            string LaptopImage = (from laptop in db.Laptops
                                  where laptop.LaptopID == SelectedLaptopID
                                  select laptop.ImageName).FirstOrDefault();
            if (LaptopImage == null) {
                return;
            }
            picLaptopImage.Image = Image.FromFile(ProjectPath + "\\Images\\" + LaptopImage);
            picLaptopImage.SizeMode = PictureBoxSizeMode.Zoom;
        }
        public void ReadDataFromSQL() //Using LinQ, Can be called after Add, Update, Delete to displaydata.
        {
            btnAdd.Enabled = true;
            btnDelete.Enabled = true;
            btnUpdate.Enabled = true;
            dgwLaptopList.DataSource = (from laptop in db.Laptops select laptop);
            dgwLaptopList.Columns[8].Visible = false;
            dgwLaptopList.Columns[0].ReadOnly = true;
        }
        private void btnLoadFromSql_Click(object sender, EventArgs e) //Using LinQ
        {
            ReadDataFromSQL();
            //MessageBox.Show("OK");
        }

        private void dgwLaptopList_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(ColumnPrice_KeyPress);
            if (dgwLaptopList.CurrentCell.ColumnIndex == 7) // column Price
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(ColumnPrice_KeyPress);
                }
            }
        }
        private void ColumnPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and control characters (e.g., enter, backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignore the input
            }
        }
        public string NextID(string currentID)
        {
            int id = 0;
            if(int.TryParse(currentID, out id))
            {
                id += 1;
                return id.ToString().PadLeft(3, '0');
            }
            throw new Exception("Non-numeric string passed as argument");
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Laptop checkedLaptop = new Laptop();
            List<Laptop> newLaptops = (from laptop in db.Laptops where laptop.LaptopID.Contains("NEW") select laptop).ToList();
            string newID = "NEW";
            if(newLaptops.Count == 0)
            {
                newID += "001";
            }
            else
            {
                checkedLaptop = newLaptops.Last();
                newID += NextID(checkedLaptop.LaptopID.Substring(checkedLaptop.LaptopID.Length - 3));
            }
            Laptop newLaptop = new Laptop()
            {
                LaptopID = newID,
                LaptopName = "Not Assigned",
                LaptopType = "Not Assigned",
                ProductDate = DateTime.Now,
                Processor = "Not Assigned",
                HDD = "Not Assigned",
                RAM = "Not Assigned",
                Price = 0,
                ImageName = "defaultLaptop.png"
            };
            db.Laptops.InsertOnSubmit(newLaptop);
            db.SubmitChanges();
            ReadDataFromSQL();

            MessageBox.Show("A new laptop record has been added.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //Delete in Database
            int CurrentLaptopIndex = dgwLaptopList.CurrentRow.Index;
            string SelectedLaptopID = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[0].Value.ToString();
            Laptop deletedLaptop = (from laptop in db.Laptops
                                    where laptop.LaptopID == SelectedLaptopID
                                    select laptop).FirstOrDefault();
            db.Laptops.DeleteOnSubmit(deletedLaptop);
            db.SubmitChanges();
            ReadDataFromSQL();

            MessageBox.Show("Laptop " + deletedLaptop.LaptopID + " has been deleted.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int CurrentLaptopIndex = dgwLaptopList.CurrentRow.Index;
            string SelectedLaptopID = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[0].Value.ToString();
            Laptop updatedLaptop = (from laptop in db.Laptops
                                    where laptop.LaptopID == SelectedLaptopID
                                    select laptop).FirstOrDefault();
            updatedLaptop.LaptopName = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[1].Value.ToString();
            updatedLaptop.LaptopType = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[2].Value.ToString();
            updatedLaptop.ProductDate = Convert.ToDateTime(dgwLaptopList.Rows[CurrentLaptopIndex].Cells[3].Value);
            updatedLaptop.Processor = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[4].Value.ToString();
            updatedLaptop.HDD = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[5].Value.ToString();
            updatedLaptop.RAM = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[6].Value.ToString();
            updatedLaptop.Price = Convert.ToDecimal(dgwLaptopList.Rows[CurrentLaptopIndex].Cells[7].Value);
            updatedLaptop.ImageName = dgwLaptopList.Rows[CurrentLaptopIndex].Cells[8].Value.ToString();
            db.SubmitChanges();
            ReadDataFromSQL();

            MessageBox.Show("Update finished");
        }
    }
}
