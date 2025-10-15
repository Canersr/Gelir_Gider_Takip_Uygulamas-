using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace _25_04_24
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        OleDbConnection baglan = new OleDbConnection("Provider=Microsoft.Ace.Oledb.12.0; data source=bilgiler.accdb");

        void gnc()
            
        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adapter = new OleDbDataAdapter("SELECT * FROM Tablo1",baglan);
            adapter.Fill(tablo);
            dataGridView1.DataSource = tablo;
        }
        private void Form2_Load(object sender, EventArgs e)
        {
          

            DataGridViewCheckBoxColumn ekle = new DataGridViewCheckBoxColumn();
            ekle.Name = "E";
            ekle.HeaderText = "SEC";
            ekle.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.ReadOnly = false; dataGridView1.Columns.Add(ekle);
            gnc();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int gelir = 0; int gider = 0; int fark = 0;

            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                bool durum;
                durum = Convert.ToBoolean(satir.Cells[0].Value);

                if (durum)
                {
                    gelir = gelir + Convert.ToInt32(satir.Cells[5].Value);
                    gider = gider + Convert.ToInt32(satir.Cells[6].Value);
                }
                satir.Cells[0].Value = false;
            }
            textBox1.Text = gelir.ToString("C2"); textBox2.Text = gider.ToString("C2");
            fark = gelir - gider;
            textBox3.Text = fark.ToString("C2");
            dataGridView1.ClearSelection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglan.Open();
            foreach (DataGridViewRow secilen in dataGridView1.Rows)

            {
                if (Convert.ToBoolean(secilen.Cells[0].Value) )
                {
                    var komut = new OleDbCommand("DELETE FROM TABLO1 WHERE ADI=? AND SOYADI=?", baglan);

                    komut.Parameters.AddWithValue("?",secilen.Cells["adi"].Value);
                    komut.Parameters.AddWithValue("?", secilen.Cells["soyadi"].Value);
                    komut.ExecuteNonQuery();
                }

            }
            baglan.Close();
            gnc();
            dataGridView1.ClearSelection();

        }


    }
}
