using DSkin.Controls;
using DSkin.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 信道模拟器
{
    public partial class RayleighDeclined : Skin_VS_Dark
    {
        public int type;
        public float bandwidth;
        public float gauss_sigma;
        public int[] filter_coe_fixed = new int[512];
        public int Multipath_flag;
        public byte[] RayleighArrary= new byte [1036];
        public int Input_channel;
        public int Output_channel;
        //[输入端，输出端，多径号，数据种类（1多普勒频谱，2多普勒扩展fd，3高斯谱）]
        public double[,,,] rayleighsetting = new double[9,9,5,4];
        public double[,,,] rayleigh = new double[9, 9, 5, 4];


        public RayleighDeclined()
        {
            InitializeComponent();
        }

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);
        public delegate void RayleighArrayHandler(double[,,,] Rayleigh_send,int Input_channel,int Output_channel,int Multipath_flag);//定义委托
        public event RayleighArrayHandler RayleighArray;//定义事件

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int gen_freq_domin_filter(int type, float bandwidth, float gauss_sigma, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] int[] filter_coe_fixed);

        private void rayleighload(double[,,,] rayleigh)
        {
            for (int i = 1; i < 10; i++)
            {
                if (Input_channel == i)
                {
                    for (int j = 1; j < 10; j++)
                    {
                        if (Output_channel == j)
                        {
                            for (int k = 0; k < 4; k++)
                            {
                                if (Multipath_flag == k)
                                {
                                    dSkinComboBox1.SelectedIndex = Convert.ToInt16(rayleigh[i,j,k,1]);
                                    textBox1.Text = Convert.ToString(rayleigh[i, j, k, 2]);
                                    textBox2.Text = Convert.ToString(rayleigh[i, j, k, 3]);
                                }
                            }
                        }
                    }
                }
            }
        }


        private void RayleighDeclined_Load(object sender, EventArgs e)
        {
            LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
            rayleighload(rayleigh);
        }
        private void LoadDSkinComboBox(DSkinComboBox dSkinComboBox, List<String> list)
        {
            dSkinComboBox.DataSource = list;
            //dSkinComboBox.SelectedIndex = 0;
        }
        //扫频模式下拉栏
        private List<String> ListSource1()
        {
            List<String> list = new List<String>();
            list.Add("平坦谱");
            list.Add("SUI");
            list.Add("Jakes（经典）");
            list.Add("三角谱");
            list.Add("高斯谱");
            return list;
        }

        private void dSkinButton5_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox1.Text) >= 5 && Convert.ToDouble(textBox1.Text) <= 100 && Convert.ToDouble(textBox2.Text) >= 0)
            {
                for (int i = 0; i < 5; i++)
                {
                    if (dSkinComboBox1.SelectedIndex == i)
                        type = i;
                }
                bandwidth = Convert.ToSingle(textBox1.Text) / (float)468.75;
                gauss_sigma = Convert.ToSingle(textBox2.Text);

                gen_freq_domin_filter(type, bandwidth, gauss_sigma, filter_coe_fixed);
                //filter_coe_fixed[512] = Multipath_flag;

                //帧头
                RayleighArrary[0] = 0xfd;
                RayleighArrary[1] = 0xb1;
                RayleighArrary[2] = 0x85;
                RayleighArrary[3] = 0x40;
                //帧长度
                RayleighArrary[4] = (byte)(1028 & 0xff);
                RayleighArrary[5] = (byte)(1028 >> 8 & 0xff);

                //（多径瑞利衰落频域滤波系数      ID=6）
                RayleighArrary[6] = 6;//ID
                RayleighArrary[7] = 0;//参数长度
                                      //输入输出端
                for (int i = 1; i <= 8; i++)
                {
                    if (Input_channel == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (Output_channel == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1);
                                RayleighArrary[8] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                //多径号
                RayleighArrary[9] = Convert.ToByte(Multipath_flag);
                //参数
                for (int i = 0; i < 512; i++)
                {
                    RayleighArrary[10 + 2 * i] = (byte)(filter_coe_fixed[i] & 0xFF);
                    RayleighArrary[10 + 2 * i + 1] = (byte)(filter_coe_fixed[i] >> 8 & 0xFF);
                }
                //帧尾
                RayleighArrary[1034] = 0xae;
                RayleighArrary[1035] = 0x86;

                UpSend(RayleighArrary, 1036, 0);


                //点击确定传设置数据到setting
                for (int i = 0; i < 5; i++)
                {
                    if (dSkinComboBox1.SelectedIndex == i)
                        rayleighsetting[Input_channel, Output_channel, Multipath_flag, 1] = i;
                }
                rayleighsetting[Input_channel, Output_channel, Multipath_flag, 2] = Convert.ToDouble(textBox1.Text);
                rayleighsetting[Input_channel, Output_channel, Multipath_flag, 3] = Convert.ToDouble(textBox2.Text);
                RayleighArray(rayleighsetting, Input_channel, Output_channel, Multipath_flag);


                Array.Clear(RayleighArrary, 0, 1036);
                this.Close();
            }
            else MessageBox.Show("输入超限，多普勒扩展fd：5K～100K；高斯谱 σ/fd：0～∞");
        }
    }
}
