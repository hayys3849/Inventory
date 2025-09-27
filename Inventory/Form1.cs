using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory
{

    public partial class FormAddProduct : Form
    {
        BindingSource showProductList;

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

            showProductList = new BindingSource();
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

        public string Product_Name(string name)
        {
            if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                MessageBox.Show("Product name should only contain letters", "StringFormatException", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return name;
        }
        public int Quantity(string qty)
        {
            if (!Regex.IsMatch(qty, @"^[0-9]"))
                MessageBox.Show("Letters are not accepted for quantity", "NumberFormatException", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return Convert.ToInt32(qty);
        }
        public double SellingPrice(string price)
        {
            if (!Regex.IsMatch(price.ToString(), @"^(\d*\.)?\d+$"))
                MessageBox.Show("Should be a valid decimal number", "CurrencyFormatException", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return Convert.ToDouble(price);
        }




        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                _ProductName = Product_Name(textProductName.Text);
                _Category = cbCategory.Text;
                _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
                _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
                _Description = richTextDescription.Text;
                _Quantity = Quantity(textQuantity.Text);
                _SellPrice = SellingPrice(textSellPrice.Text);


                showProductList.Add(new ProductClass1(_ProductName, _Category, _MfgDate,
                _ExpDate, _SellPrice, _Quantity, _Description

                ));

                gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                gridViewProductList.DataSource = showProductList;
            }
            catch (StringFormatException ex)
            {
                MessageBox.Show(ex.Message, "String Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (NumberFormatException ex)
            {
                MessageBox.Show(ex.Message, "Number Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CurrencyFormatException ex)
            {
                MessageBox.Show(ex.Message, "Currency Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }

    [Serializable]
    internal class CurrencyFormatException : Exception
    {
        public CurrencyFormatException()
        {
        }

        public CurrencyFormatException(string message) : base(message)
        {
        }

        public CurrencyFormatException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected CurrencyFormatException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    [Serializable]
    internal class NumberFormatException : Exception
    {
        public NumberFormatException()
        {
        }

        public NumberFormatException(string message) : base(message)
        {
        }

        public NumberFormatException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected NumberFormatException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    [Serializable]
    internal class StringFormatException : Exception
    {
        public StringFormatException()
        {
        }

        public StringFormatException(string message) : base(message)
        {
        }

        public StringFormatException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected StringFormatException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
