using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory
{
    public partial class FormAddProduct : Form
    {
        

        private string _ProductName;
        private string _Category;
        private string _MfgDate;
        private string _ExpDate;
        private string _Description;
        private int _Quantity;
        private double _SellPrice;

        public FormAddProduct()
        {
            InitializeComponent();

            
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] listOfProductCategory = new string[] 
            {
                "Beverages" , 
                "Bread/Bakery" , 
                "Canned/Jarred Goods" , 
                "Diary" , 
                "Frozen Goods" , 
                "Meat" , 
                "Personal Care" , 
                "Others"
            };
            foreach (string category in listOfProductCategory)
            { 
                cbCategory.Items.Add(category);
            }
        }

     

        private void btnAddProduct_Click(object sender, EventArgs e)
        {

         
        }
    }
}
