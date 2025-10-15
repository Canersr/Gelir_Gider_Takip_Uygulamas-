using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _25_04_24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int deger;

        private void kayit_ekle(string AD, string SOYAD, int GELIR, int GIDER)
    {
        dataGridView1.Rows.Add();
        dataGridView1.Rows[deger].Cells[1].Value = AD;
        dataGridView1.Rows[deger].Cells[2].Value = SOYAD;
        dataGridView1.Rows[deger].Cells[3].Value = GELIR;
        dataGridView1.Rows[deger].Cells[4].Value = GIDER;
        deger++;
    }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataGridViewCheckBoxColumn check = new DataGridViewCheckBoxColumn();
            check.Name = "C";
            check.HeaderText = "SECINIZ";
            dataGridView1.Columns.Add(check);
            dataGridView1.Columns.Add("A","ADI");
            dataGridView1.Columns.Add("S","SOYADI");
            dataGridView1.Columns.Add("GE","GELIR");
            dataGridView1.Columns.Add("GI","GIDER");

            kayit_ekle("SELAM", "KACMAZ", 8000, 5000);
            kayit_ekle("CANER", "SURMELIOGLU", 9000, 2000);
            kayit_ekle("ISMAIL", "ZORMAN", 7000, 6000);
            kayit_ekle("CEYDA", "ADIGUZEL", 4000, 1000);
            dataGridView1.ClearSelection();

        }

        int toplam, fark, topfark;

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear();

            toplam = 0; fark = 0; topfark = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dataGridView1.Rows[i].Cells[0].Value) == true)
                {
                    toplam += Convert.ToInt32(dataGridView1.Rows[i].Cells[3].Value.ToString() );
                    fark += Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value.ToString() );
                    topfark = toplam + fark;
                }

                dataGridView1.Rows[i].Cells[0].Value = false;
                dataGridView1.ClearSelection();

            }
            textBox1.Text = toplam.ToString("C2");
            textBox2.Text = fark.ToString("C2");
            textBox3.Text = topfark.ToString("C2");
        }
    }
}
