using DSkin.Controls;
using DSkin.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 信道模拟器
{
    public partial class Pathdelay : Skin_VS_Dark
    {
        public byte[] pathdelay_send = new byte[10000];
        int pathdelay_len = 0;
        double pathdelay1;
        double pathdelay2;
        double pathdelay3;
        double pathdelay4;
        double pathdelay5;
        double pathdelay6;
        double pathdelay7;

        public Pathdelay()
        {
            InitializeComponent();
        }

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);

        private void Pathdelay_Load(object sender, EventArgs e)
        {
            LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
        }
        private void LoadDSkinComboBox(DSkinComboBox dSkinComboBox, List<String> list)
        {
            dSkinComboBox.DataSource = list;
            dSkinComboBox.SelectedIndex = 3;
        }
        private List<String> ListSource1()
        {
            List<String> list = new List<String>();
            list.Add("1");
            list.Add("1～2");
            list.Add("1～3");
            list.Add("1～4");
            list.Add("1～5");
            list.Add("1～6");
            list.Add("1～7");
            list.Add("1～8");
            return list;
        }




        private void dSkinButton4_Click(object sender, EventArgs e)
        {
            pathdelay_send[0] = 0xfd;
            pathdelay_send[1] = 0xb1;
            pathdelay_send[2] = 0x85;
            pathdelay_send[3] = 0x40;
            pathdelay_len += 4;

            pathdelay_len += 2;


            //路径时延（参数ID=12）
            if (textBox1.Text != "")
            {
                if (Convert.ToDouble(textBox1.Text) >= 0 && Convert.ToDouble(textBox1.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x0;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay1 = Convert.ToDouble(textBox1.Text);
                    pathdelay1 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay1 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay1 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay1 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay1 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox2.Text != "")
            {
                if (Convert.ToDouble(textBox2.Text) >= 0 && Convert.ToDouble(textBox2.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x10;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay2 = Convert.ToDouble(textBox2.Text);
                    pathdelay2 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay2 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay2 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay2 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay2 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox3.Text != "")
            {
                if (Convert.ToDouble(textBox3.Text) >= 0 && Convert.ToDouble(textBox3.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x20;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay3 = Convert.ToDouble(textBox3.Text);
                    pathdelay3 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay3 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay3 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay3 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay3 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox4.Text != "")
            {
                if (Convert.ToDouble(textBox4.Text) >= 0 && Convert.ToDouble(textBox4.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x30;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay4 = Convert.ToDouble(textBox4.Text);
                    pathdelay4 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay4 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay4 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay4 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay4 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox5.Text != "")
            {
                if (Convert.ToDouble(textBox5.Text) >= 0 && Convert.ToDouble(textBox5.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x40;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay5 = Convert.ToDouble(textBox5.Text);
                    pathdelay5 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay5 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay5 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay5 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay5 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox6.Text != "")
            {
                if (Convert.ToDouble(textBox6.Text) >= 0 && Convert.ToDouble(textBox6.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x50;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay6 = Convert.ToDouble(textBox6.Text);
                    pathdelay6 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay6 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay6 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay6 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay6 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox7.Text != "")
            {
                if (Convert.ToDouble(textBox7.Text) >= 0 && Convert.ToDouble(textBox7.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x60;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay7 = Convert.ToDouble(textBox7.Text);
                    pathdelay7 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay7 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay7 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay7 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay7 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }
            if (textBox8.Text != "")
            {
                if (Convert.ToDouble(textBox8.Text) >= 0 && Convert.ToDouble(textBox8.Text) <= 1200000)
                {
                    pathdelay_send[pathdelay_len] = 12;
                    pathdelay_send[pathdelay_len + 1] = 4;
                    pathdelay_send[pathdelay_len + 2] = 0x70;
                    pathdelay_send[pathdelay_len + 3] = 0;
                    pathdelay7 = Convert.ToDouble(textBox8.Text);
                    pathdelay7 *= 60;
                    pathdelay_send[pathdelay_len + 4] = (byte)((int)pathdelay7 & 0xFF);
                    pathdelay_send[pathdelay_len + 5] = (byte)(((int)pathdelay7 >> 8) & 0xFF);
                    pathdelay_send[pathdelay_len + 6] = (byte)(((int)pathdelay7 >> 16) & 0xFF);
                    pathdelay_send[pathdelay_len + 7] = (byte)(((int)pathdelay7 >> 24) & 0xFF);
                    pathdelay_len += 8;
                }
                else MessageBox.Show("输入时延超限，输入值0～1200000");
            }

            //拼接帧、发送

            //帧尾
            pathdelay_send[pathdelay_len] = 0xae;
            pathdelay_send[pathdelay_len + 1] = 0x86;
            pathdelay_len += 2;

            //帧长度
            pathdelay_send[4] = (byte)(pathdelay_len - 8 & 0xFF);
            pathdelay_send[5] = (byte)((pathdelay_len - 8) >> 8 & 0xFF);

            //发送
            UpSend(pathdelay_send, pathdelay_len, 0);
            
            //清空
            Array.Clear(pathdelay_send, 0, pathdelay_len);
            pathdelay_len = 0;

        }

        private void dSkinButton1_Click(object sender, EventArgs e)
        {
            Array.Clear(pathdelay_send, 0, 150);
            pathdelay_send[0] = 0xfd;
            pathdelay_send[1] = 0xb1;
            pathdelay_send[2] = 0x85;
            pathdelay_send[3] = 0x40;
            pathdelay_send[4] = 0x5;
            pathdelay_send[5] = 0x0;
            pathdelay_send[6] = 24;
            pathdelay_send[7] = 1;
            pathdelay_send[8] = 0;
            pathdelay_send[9] = 0;
            for (int i = 0; i < 8; i++)
            {
                if (dSkinComboBox1.SelectedIndex == i)
                    pathdelay_send[10] = (byte)(i+1);
            }
            pathdelay_send[11] = 0xae;
            pathdelay_send[12] = 0x86;
            UpSend(pathdelay_send, 13, 0);
            Array.Clear(pathdelay_send, 0, 13);
        }
    }
}
