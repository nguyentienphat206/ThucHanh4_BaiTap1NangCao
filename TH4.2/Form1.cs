using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void kếtThúcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult Result = MessageBox.Show("Bạn có muốn thoát chương trình không", "Xác nhận",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question);
            if(Result == DialogResult.Yes)
            {
                this.Close();
            }    
        }

        private void LopB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chuyểnSangLớpBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (LopA.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn học viên trước", "Thông báo");
                return;
            }
            foreach (var item in LopA.SelectedItems)
            {
                LopB.Items.Add(item);
            }
            while (LopA.SelectedItems.Count > 0)
            {
                LopA.Items.Remove(LopA.SelectedItems[0]);
            }
        }

        private void chuyểnSangLớpAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (LopB.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn học viên trước", "Thông báo");
                return;
            }
            foreach (var item in LopB.SelectedItems)
            {
                LopA.Items.Add(item);
            }
            while (LopB.SelectedItems.Count > 0)
            {
                LopB.Items.Remove(LopB.SelectedItems[0]);
            }
        }

        private void xóaHọcViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = LopA.SelectedIndices.Count - 1; i >= 0; i--)
            {
                LopA.Items.RemoveAt(LopA.SelectedIndices[i]);
            }

            for (int i = LopB.SelectedIndices.Count - 1; i >= 0; i--)
            {
                LopB.Items.RemoveAt(LopB.SelectedIndices[i]);
            }
        }
        public void ThemHocVien(string HoTen, string Lop)
        {
            if(Lop == "Lớp A")
            {
                LopA.Items.Add(HoTen);
            }
            else
            {
                LopB.Items.Add(HoTen);  
            } 
                
        }

        private void nhậpHọcViênMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThemHocVien f = new frmThemHocVien();
            f.Owner = this;
            f.ShowDialog();   
        }
    }
}
