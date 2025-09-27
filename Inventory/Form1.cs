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
        /* public string Product_Name(string name)
         {
             if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                 MessageBox.Show("Product name should only contain letters", "StringFormatException", MessageBoxButtons.OK, MessageBoxIcon.Error);
             return name;
         }
         public int Quantity(string qty)
         {
             if (!Regex.IsMatch(qty, @"^[0-9]"))
             {
                 MessageBox.Show("Letters are not accepted for quantity", "NumberFormatException", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return 0; // or throw an exception
             }
             return Convert.ToInt32(qty);
         }
         public double SellingPrice(string price)
         {
             if (!Regex.IsMatch(price.ToString(), @"^(\d*\.)?\d+$"))

                 MessageBox.Show("Should be a valid decimal number", "CurrencyFormatException", MessageBoxButtons.OK, MessageBoxIcon.Error);


             return Convert.ToDouble(price);
         }
 */

        public string Product_Name(string name)
        {
            if (!Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
                throw new StringFormatException("Product name should only contain letters and spaces");
            return name;
        }

        public int Quantity(string qty)
        {
            if (!Regex.IsMatch(qty, @"^\d+$"))
                throw new NumberFormatException("Quantity should only contain numbers");

            return Convert.ToInt32(qty);
        }

        public double SellingPrice(string price)
        {
            if (!Regex.IsMatch(price, @"^\d+(\.\d{1,2})?$"))
                throw new CurrencyFormatException("Price should be a valid decimal number (e.g., 10.99)");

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
    // String Format Exception
    public class StringFormatException : ApplicationException
    {
        public StringFormatException()
            : base("Invalid string format.")
        {
        }

        public StringFormatException(string message)
            : base(message)
        {
        }

        public StringFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    // Number Format Exception
    public class NumberFormatException : ApplicationException
    {
        public NumberFormatException()
            : base("Invalid number format.")
        {
        }

        public NumberFormatException(string message)
            : base(message)
        {
        }

        public NumberFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    // Currency Format Exception
    public class CurrencyFormatException : ApplicationException
    {
        public CurrencyFormatException()
            : base("Invalid currency format.")
        {
        }

        public CurrencyFormatException(string message)
            : base(message)
        {
        }

        public CurrencyFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

}
