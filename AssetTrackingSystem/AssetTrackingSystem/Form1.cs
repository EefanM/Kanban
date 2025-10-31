using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AssetTrackingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection conn;
        SqlCommand cmd;
        private void Form1_Load(object sender, EventArgs e)
        {

            conn = new SqlConnection("Data Source=tolmount.abertay.ac.uk;Initial Catalog=mssql0800323;User ID=mssql0800323;Password=F6JqmNx9MD;");
            cmd = new SqlCommand();
            cmd.Connection = conn;

            displaydata();

        }

        private void displaydata()
        {
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from AssetDB";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Get values from boxes
            string assetName = txtName.Text.ToString();
            string model = txtModel.Text.ToString();
            string manufacturer = txtMan.Text.ToString();
            string type = txtType.Text.ToString();
            int IP = int.Parse(txtIP.Text.ToString());
            DateTime purDate = dateBox.Value;
            string note = txtNote.Text.ToString();
            int empID = 0;

            //SQL injection
            string query = "insert into[mssql0800323].[dbo].[AssetDB](AssetName, Model, Manufacturer, AssetType, IPAdd, PurDate, Notes, EmpID)" +
            "values(@name, @model, @man, @type, @address, @date, @notes, 0);";

            //Test values
            //string query = "insert into[mssql0800323].[dbo].[AssetDB](AssetName, Model, Manufacturer, AssetType, IPAdd, PurDate, Notes, EmpID)" +
            //"values('Reception', 'Pavilion', 'HP', 'PC Tower', 16212211, '2000-04-23', ' ', 0);";

            SqlCommand comm = new SqlCommand(query, conn);
             
            //Change SQL values to box variable values
            comm.Parameters.Add(new SqlParameter("@name", assetName));
            comm.Parameters.Add(new SqlParameter("@model", model));
            comm.Parameters.Add(new SqlParameter("@man", manufacturer));
            comm.Parameters.Add(new SqlParameter("@type", type));
            comm.Parameters.Add(new SqlParameter("@address", IP));
            comm.Parameters.Add(new SqlParameter("@date", purDate));
            comm.Parameters.Add(new SqlParameter("@notes", note));
            comm.Parameters.Add(new SqlParameter("@emp", empID));

            //Execute command with catch for errors
            try
            {
                conn.Open();
                comm.ExecuteNonQuery();
                MessageBox.Show("Asset added successfully!");
                conn.Close();
                cleardata();
                displaydata();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting data: " + ex.Message);
                conn.Close();
            }

        }

        private void cleardata()
        {
            txtName.Clear();
            txtModel.Clear();
            txtMan.Clear();
            txtType.Clear();
            txtIP.Clear();
            //txtDate.Clear();
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            displaydata();
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            //Get values from boxes
            int ID = int.Parse(txtID.Text.ToString());
            string assetName = txtName.Text.ToString();
            string model = txtModel.Text.ToString();
            string manufacturer = txtMan.Text.ToString();
            string type = txtType.Text.ToString();
            int IP = int.Parse(txtIP.Text.ToString());
            DateTime purDate = dateBox.Value;
            string note = txtNote.Text.ToString();
            int empID = 0;

            //SQL injection
            string query = "update [mssql0800323].[dbo].[AssetDB] SET AssetName = @name, Model = @model, Manufacturer = @man, AssetType = @type, IPAdd = @address, PurDate = @date, Notes = @notes, EmpID = @emp " +
            "where ID = @ID;";


            SqlCommand comm = new SqlCommand(query, conn);

            //Change SQL values to box variable values
            comm.Parameters.Add(new SqlParameter("@ID", ID));
            comm.Parameters.Add(new SqlParameter("@name", assetName));
            comm.Parameters.Add(new SqlParameter("@model", model));
            comm.Parameters.Add(new SqlParameter("@man", manufacturer));
            comm.Parameters.Add(new SqlParameter("@type", type));
            comm.Parameters.Add(new SqlParameter("@address", IP));
            comm.Parameters.Add(new SqlParameter("@date", purDate));
            comm.Parameters.Add(new SqlParameter("@notes", note));
            comm.Parameters.Add(new SqlParameter("@emp", empID));

            //Execute command with catch for errors
            try
            {
                conn.Open();
                comm.ExecuteNonQuery();
                MessageBox.Show("Asset updated successfully!");
                conn.Close();
                cleardata();
                displaydata();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
                conn.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //Get values from boxes
            int ID = int.Parse(txtID.Text.ToString());
           
            //SQL injection
            string query = "delete [mssql0800323].[dbo].[AssetDB] where ID = @ID;";


            SqlCommand comm = new SqlCommand(query, conn);

            //Change SQL values to box variable values
            comm.Parameters.Add(new SqlParameter("@ID", ID));

            //Execute command with catch for errors
            try
            {
                conn.Open();
                comm.ExecuteNonQuery();
                MessageBox.Show("Asset deleted successfully!");
                conn.Close();
                cleardata();
                displaydata();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
                conn.Close();
            }
        }
    
    }
}
