using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Acount
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string constring = "Data Source=DESKTOP-3MJ11AA\\SQLEXPRESS; Initial catalog=Bank; Integrated Security=True";
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                //create connection using sqlConnection
                SqlConnection con = new SqlConnection(constring);
                con.Open();
                String query;

                //checking if date Empty using getdatemethod
                if (txtdatecreated.Text == "")
                {
                    query = "insert into Acounts(fullname, Deposit,DateOfCreatedAcount) values(@fullname, @Deposit,GETDATE())";
                }
                else {
                    query = "insert into Acounts(fullname, Deposit,DateOfCreatedAcount) values(@fullname, @Deposit,@DateOfCreatedAcount)";
                }

                //create sql commond
                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@Fullname", txtname.Text);
                command.Parameters.AddWithValue("@Deposit", txtdeposit.Text);
                command.Parameters.AddWithValue("@DateOfCreatedAcount", txtdatecreated.Text);

                command.ExecuteNonQuery();

                MessageBox.Show("successfull");
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                //create connection
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                //create query
                String query;
                query = "update Acounts set FullName = @fullname , Deposit= @Deposit ,DateOfCreatedAcount=@DateOfCreatedAcount where AcountID = @AcountID";

                //create sql commond
                SqlCommand comand = new SqlCommand(query, con);
                comand.Parameters.AddWithValue("@Fullname", txtname.Text);
                comand.Parameters.AddWithValue("@Deposit", txtdeposit.Text);
                comand.Parameters.AddWithValue("@AcountID", txtid.Text);
                comand.Parameters.AddWithValue("@DateOfCreatedAcount", txtdatecreated.Text);

                int rows = comand.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("waa lagu guulaystay");
                }
                else
                {
                    MessageBox.Show("id ayaa loo baahanyahy");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                //create sql connection
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                //create query
                string query = "delete Acounts where AcountId = @AcountId ";
                SqlCommand comand = new SqlCommand(query, con);
                comand.Parameters.AddWithValue("@AcountId", txtid.Text);
                int rows = comand.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("waala delte gareeyay");
                }
                else
                {
                    MessageBox.Show("error!");
                }

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            //clearing text box
            txtname.Clear();
            txtid.Clear();
            txtdeposit.Clear();
            txtdatecreated.Clear();

            //clearing label
            lblresult.Text = "";
        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            try
            {

                //craete connection
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                //create query
                String query = "select count(*) from Acounts";
                SqlCommand command = new SqlCommand(query, con);

                int total = (int)command.ExecuteScalar();
                lblresult.Text = total.ToString();

                //close connection
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                //craete connection
                SqlConnection con = new SqlConnection(constring);

                //craete query
                String query;
                query = "select * from Acounts";

                //create sql addapter
                SqlDataAdapter add = new SqlDataAdapter(query, con);
                DataSet ds = new DataSet();
                add.Fill(ds);

                //dispaly to datagrideview
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
