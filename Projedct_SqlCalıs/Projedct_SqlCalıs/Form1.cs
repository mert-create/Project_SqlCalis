using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Projedct_SqlCalıs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=DbRelationaldatabase;Integrated Security=True;");
       
        private void button1_Click(object sender, EventArgs e)
        {
            string sorgu = richTextBox1.Text;
            
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sorgu, bgl);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception)
            {

                MessageBox.Show("Sorgunuzu Kontrol Ediniz!");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sorgu = richTextBox1.Text;
            bgl.Open();
            SqlCommand komut = new SqlCommand(sorgu, bgl);
            komut.ExecuteNonQuery();
            bgl.Close();


            SqlDataAdapter da = new SqlDataAdapter("SELECT*FROM TBLMUSTERILER", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
           
        }
    }
}
