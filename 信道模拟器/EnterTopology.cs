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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 信道模拟器
{
    public partial class EnterTopology : Skin_VS_Dark
    {
        public byte[] topology_send = new byte[10000];
        public int topology_len = 0;

        public delegate void paintDelegate(float penWidth, int a);
        public paintDelegate paintdelegate;

        public EnterTopology()
        {
            InitializeComponent();   
        }

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);

        private void LoadDSkinComboBox(DSkinComboBox dSkinComboBox, List<String> list)
        {
            dSkinComboBox.DataSource = list;
            dSkinComboBox.SelectedIndex = 0;
        }
        private void EnterTopology_Load(object sender, EventArgs e)
        {
            LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
        }
        private List<String> ListSource1()
        {
            List<String> list = new List<String>();
            list.Add("8*8");
            list.Add("4*8");
            list.Add("2*8");
            list.Add("1*8");
            return list;
        }

        private void dSkinButton4_Click(object sender, EventArgs e)
        {
            if (dSkinComboBox1.Text == "")
            {
                MessageBox.Show("请选择输入拓扑");
                return;
            }
            else
            {
                topology_send[0] = 0xfd;
                topology_send[1] = 0xb1;
                topology_send[2] = 0x85;
                topology_send[3] = 0x40;
                topology_len += 4;

                topology_len += 2;


                if (dSkinComboBox1.Text == "8*8")
                {
                    topology_send[topology_len] = 21;
                    topology_send[topology_len + 1] = 1;
                    topology_send[topology_len + 2] = 0;
                    topology_send[topology_len + 3] = 0;
                    topology_send[topology_len + 4] = 0;
                    topology_len += 5;
                    //拓扑连接
                    paintdelegate(1, 0);
                }
                if (dSkinComboBox1.Text == "4*8")
                {
                    topology_send[topology_len] = 21;
                    topology_send[topology_len + 1] = 1;
                    topology_send[topology_len + 2] = 0;
                    topology_send[topology_len + 3] = 0;
                    topology_send[topology_len + 4] = 1;
                    topology_len += 5;
                    //拓扑连接
                    paintdelegate(1, 1);
                }
                if (dSkinComboBox1.Text == "2*8")
                {
                    topology_send[topology_len] = 21;
                    topology_send[topology_len + 1] = 1;
                    topology_send[topology_len + 2] = 0;
                    topology_send[topology_len + 3] = 0;
                    topology_send[topology_len + 4] = 2;
                    topology_len += 5;
                    //拓扑连接
                    paintdelegate(1, 2);
                }
                if (dSkinComboBox1.Text == "1*8")
                {
                    topology_send[topology_len] = 21;
                    topology_send[topology_len + 1] = 1;
                    topology_send[topology_len + 2] = 0;
                    topology_send[topology_len + 3] = 0;
                    topology_send[topology_len + 4] = 3;
                    topology_len += 5;
                    //拓扑连接
                    paintdelegate(1, 3);
                }

                //拼接发送

                //帧尾
                topology_send[topology_len] = 0xae;
                topology_send[topology_len + 1] = 0x86;
                topology_len += 2;

                topology_send[4] = (byte)(topology_len - 8 & 0xFF);
                topology_send[5] = (byte)((topology_len - 8) >> 8 & 0xFF);


                UpSend(topology_send, topology_len , 0);
                Array.Clear(topology_send, 0, topology_len);
                topology_len = 0;
            }
        }
    }
}
