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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 信道模拟器
{
    public partial class Setting : Skin_VS_Dark
    {
        public byte[] setting_send = new byte[10000];
        public byte[] SettingArrary = new byte[10000];
        public int setting_len = 0;
        public double Multipath_delay;
        public double Multipath_frequency;
        public double Amplitude_decay;
        public double ChannelDelay;
        public double sweep_end;
        public double sweep_speed;
        public double[,,,] settingLoad=new double[9,9,5,4];
        public bool[,,,] settingLoad2 = new bool[9,9,5,3];
        public int input;
        public int output;
        public double[,,,] rayleighLoad = new double[9, 9, 5, 4];
        public double[,,,] sweepload = new double[9,9,5,5];
        public bool[,] paintData = new bool[8, 8];

        public int waittime = 50;

        //public int[] rayleighsend1 = new int[512];
        //public int[] rayleighsend2 = new int[512];
        //public int[] rayleighsend3 = new int[512];
        //public int[] rayleighsend4 = new int[512];

        //public double[] sweepsend1 = new double[4];
        //public double[] sweepsend2 = new double[4];
        //public double[] sweepsend3 = new double[4];
        //public double[] sweepsend4 = new double[4];

        public Setting()
        {
            InitializeComponent();
        }

        //信道连接拓扑图
        //public delegate void paintDelegate(float penWidth, int a1, int a2, bool b);
        public delegate void paintDelegate(float penWidth, bool [,] a);
        public paintDelegate paintdelegate;

        public delegate void paintDelegate1(float penWidth, bool[] a);
        public paintDelegate1 paintdelegate1;


        //public delegate void ChangeArrayHandler(byte[] setting_send,int setting_len);//定义委托
        //public event ChangeArrayHandler ChangeArray;//定义事件
        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);


        private void Setting_Load(object sender, EventArgs e)
        {
            LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
            LoadDSkinComboBox(this.dSkinComboBox2, ListSource2());
            for(int i=0;i<9;i++)
            {
                for(int j=0;j<9;j++)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        rayleighLoad[i, j, k, 2] = 100;
                        rayleighLoad[i, j, k, 3] = 1;
                    }
                }
            }
        }
        //输入信道下拉栏
        private List<String> ListSource1()
        {
            List<String> list = new List<String>();
            for (int i = 1; i <= 8; i++)
            {
                list.Add(i.ToString());
            }
            return list;
        }
        //输出信道下拉栏
        private List<String> ListSource2()  
        {
            List<String> list = new List<String>();
            for (int i = 1; i <= 8; i++)
            {
                list.Add(i.ToString());
            }
            return list;
        }
        /// <summary>
        /// 加载DskinComboBox的数据源
        /// </summary>
        /// <param name="dSkinComboBox"></param>
        /// <param name="list"></param>
        private void LoadDSkinComboBox(DSkinComboBox dSkinComboBox, List<String> list)
        {
            dSkinComboBox.DataSource = list;
        }

        private void tableLayoutPanel1_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            //设置边框颜色
            Pen pp = new Pen(Color.FromArgb(201, 201, 201));
            e.Graphics.DrawRectangle(pp, e.CellBounds.X, e.CellBounds.Y, e.CellBounds.X + this.Width - 1, e.CellBounds.Y + this.Height - 1);
        }
        private void tableLayoutPanel_Paint(object sender, PaintEventArgs e)
        {
            Pen pp = new Pen(Color.FromArgb(201, 201, 201));
            e.Graphics.DrawRectangle(pp, e.ClipRectangle.X - 1, e.ClipRectangle.Y - 1, e.ClipRectangle.X + e.ClipRectangle.Width - 0, e.ClipRectangle.Y + e.ClipRectangle.Height - 0);
        }


        private void dSkinButton5_Click(object sender, EventArgs e)
        {  
            if(dSkinComboBox1.Text==""|| dSkinComboBox2.Text == "")
            {
                MessageBox.Show("请选择输入输出端");
                return;
            }
            //多径信道使能（参数ID=2）
            //多径1
                setting_send[setting_len] = 2;
                setting_send[setting_len+1] = 1;
                for (int i = 1; i <= 8;i++)
                {
                    if(int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1) ;
                                setting_send[setting_len+2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x0;
            if (checkBox5.Checked)
                setting_send[setting_len + 4] = 1;
            if (!checkBox5.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len = setting_len + 5;

            //多径2
                setting_send[setting_len] = 2;
                setting_send[setting_len + 1] = 1;
            for (int i = 1; i <= 8; i++)
            {
                if (int.Parse(dSkinComboBox1.Text) == i)
                {
                    for (int j = 1; j <= 8; j++)
                    {
                        if (int.Parse(dSkinComboBox2.Text) == j)
                        {
                            int channel = (i - 1) * 16 + (j - 1);
                            setting_send[setting_len + 2] = Convert.ToByte(channel);
                        }
                    }
                }
            }
                setting_send[setting_len + 3] = 0x1;
                if (checkBox6.Checked)
                    setting_send[setting_len + 4] = 1;
                if (!checkBox6.Checked)
                    setting_send[setting_len + 4] = 0;
                setting_len = setting_len + 5;
            
            //多径3
                setting_send[setting_len] = 2;
                setting_send[setting_len + 1] = 1;
                for (int i = 1; i <= 8; i++)
                {
                    if (int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1) ;
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x2;
            if (checkBox7.Checked) 
                setting_send[setting_len + 4] = 1;
            if (!checkBox7.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len = setting_len + 5;
            

            //多径4
                setting_send[setting_len] = 2;
                setting_send[setting_len + 1] = 1;
                for (int i = 1; i <= 8; i++)
                {
                    if (int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1) ;
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x3;
            if (checkBox8.Checked)
                setting_send[setting_len + 4] = 1;
            if (!checkBox8.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len = setting_len + 5;

            //多径相对时延（参数ID=3）
            if (checkBox5.Checked && textBox1.Text != "")
            {
                if (Convert.ToDouble(textBox1.Text) >= 0 && Convert.ToDouble(textBox1.Text) <= 6400)
                {
                    setting_send[setting_len] = 3;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x0;
                    //多径时延范围0-1000，小端，低位在前 textbox的值0-8333.3333
                    Multipath_delay = Convert.ToDouble(textBox1.Text);
                    Multipath_delay = Multipath_delay / 50 * 3;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                    //setting_send[setting_len + 4] = Convert.ToByte(Multipath_delay);
                    //setting_send[setting_len + 5] = 0x0;
                    setting_len = setting_len + 6;
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }
            if (checkBox6.Checked && textBox2.Text != "")
            {
                if (Convert.ToDouble(textBox2.Text) >= 0 && Convert.ToDouble(textBox2.Text) <= 6400)
                {
                    setting_send[setting_len] = 3;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x1;
                    Multipath_delay = Convert.ToDouble(textBox2.Text);
                    Multipath_delay = Multipath_delay / 50 * 3;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                    setting_len = setting_len + 6;
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }
            if (checkBox7.Checked && textBox3.Text != "")
            {
                if (Convert.ToDouble(textBox3.Text) >= 0 && Convert.ToDouble(textBox3.Text) <= 6400)
                {
                    setting_send[setting_len] = 3;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x2;
                    Multipath_delay = Convert.ToDouble(textBox3.Text);
                    Multipath_delay = Multipath_delay / 50 * 3;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                    setting_len = setting_len + 6;
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }
            if (checkBox8.Checked && textBox4.Text != "")
            {
                if (Convert.ToDouble(textBox4.Text) >= 0 && Convert.ToDouble(textBox4.Text) <= 6400)
                {
                    setting_send[setting_len] = 3;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x3;
                    Multipath_delay = Convert.ToDouble(textBox4.Text);
                    Multipath_delay = Multipath_delay / 50 * 3;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                    setting_len = setting_len + 6;
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }

            //多径频移（参数ID=4）
            if (checkBox5.Checked && textBox9.Text != "")
            {
                if (Convert.ToDouble(textBox9.Text) >= -1.8e6 && Convert.ToDouble(textBox9.Text) <= 1.8e6)
                {
                    setting_send[setting_len] = 4;
                    setting_send[setting_len + 1] = 4;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x0;
                    //-2^27-2^27
                    Multipath_frequency = Convert.ToDouble(textBox9.Text);
                    Multipath_frequency = Multipath_frequency * 71.58278827;
                    //if (Multipath_frequency >= 0)
                    //{
                    setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                    setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                    setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                    //}
                    //else
                    //{
                    //    //Multipath_frequency = -Multipath_frequency;
                    //    //Multipath_frequency = ~Multipath_frequency + 1;
                    //    setting_send[setting_len + 4] = (byte)(Multipath_frequency & 0xFF);
                    //    setting_send[setting_len + 5] = (byte)((Multipath_frequency >> 8) & 0xFF);
                    //    setting_send[setting_len + 6] = (byte)((Multipath_frequency >> 16) & 0xFF);
                    //    setting_send[setting_len + 7] = (byte)((Multipath_frequency >> 24) & 0xFF);
                    //}
                    setting_len = setting_len + 8;
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }
            if (checkBox6.Checked && textBox10.Text != "")
            {
                if (Convert.ToDouble(textBox10.Text) >= -1.8e6 && Convert.ToDouble(textBox10.Text) <= 1.8e6)
                {
                    setting_send[setting_len] = 4;
                    setting_send[setting_len + 1] = 4;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x1;
                    //-2^27-2^27
                    Multipath_frequency = Convert.ToDouble(textBox10.Text);
                    Multipath_frequency = Multipath_frequency * 71.58278827;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                    setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                    setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                    setting_len = setting_len + 8;
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }
            if (checkBox7.Checked && textBox11.Text != "")
            {
                if (Convert.ToDouble(textBox11.Text) >= -1.8e6 && Convert.ToDouble(textBox11.Text) <= 1.8e6)
                {
                    setting_send[setting_len] = 4;
                    setting_send[setting_len + 1] = 4;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x2;
                    //-2^27-2^27
                    Multipath_frequency = Convert.ToDouble(textBox11.Text);
                    Multipath_frequency = Multipath_frequency * 71.58278827;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                    setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                    setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                    setting_len = setting_len + 8;
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }
            if (checkBox8.Checked && textBox12.Text != "")
            {
                if (Convert.ToDouble(textBox12.Text) >= -1.8e6 && Convert.ToDouble(textBox12.Text) <= 1.8e6)
                {
                    setting_send[setting_len] = 4;
                    setting_send[setting_len + 1] = 4;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x3;
                    //-2^27-2^27
                    Multipath_frequency = Convert.ToDouble(textBox12.Text);
                    Multipath_frequency = Multipath_frequency * 71.58278827;
                    setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                    setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                    setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                    setting_len = setting_len + 8;
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }

                //多径瑞利衰落使能（ID=5）
                //多径1瑞利衰落使能
                setting_send[setting_len] = 5;
                setting_send[setting_len + 1] = 1;
                for (int i = 1; i <= 8; i++)
                {
                    if (int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x0;
            if (checkBox1.Checked)
                setting_send[setting_len + 4] = 1;
            if(!checkBox1.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len += 5;

            //多径2瑞利衰落使能
                setting_send[setting_len] = 5;
                setting_send[setting_len + 1] = 1;
                for (int i = 1; i <= 8; i++)
                {
                    if (int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x1;
            if (checkBox2.Checked)
                setting_send[setting_len + 4] = 1;
            if (!checkBox2.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len += 5;
            
            //多径3瑞利衰落使能
                setting_send[setting_len] = 5;
                setting_send[setting_len + 1] = 1;
                for (int i = 1; i <= 8; i++)
                {
                    if (int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x2;
            if (checkBox3.Checked)
                setting_send[setting_len + 4] = 1;
            if (!checkBox3.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len += 5;

            //多径4瑞利衰落使能
                setting_send[setting_len] = 5;
                setting_send[setting_len + 1] = 1;
                for (int i = 1; i <= 8; i++)
                {
                    if (int.Parse(dSkinComboBox1.Text) == i)
                    {
                        for (int j = 1; j <= 8; j++)
                        {
                            if (int.Parse(dSkinComboBox2.Text) == j)
                            {
                                int channel = (i - 1) * 16 + (j - 1);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                setting_send[setting_len + 3] = 0x3;
            if (checkBox4.Checked)
                setting_send[setting_len + 4] = 1;
            if (!checkBox4.Checked)
                setting_send[setting_len + 4] = 0;
            setting_len += 5;







            //幅值衰减（ID=7）
            if (checkBox5.Checked && textBox5.Text != "")
            {
                if (Convert.ToDouble(textBox5.Text) >=-6)
                {
                    setting_send[setting_len] = 7;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x0;
                    Amplitude_decay = Convert.ToDouble(textBox5.Text);
                    Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                    Amplitude_decay = 1 / Amplitude_decay;
                    Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                    Amplitude_decay *= 32768;
                    setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                    setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                    setting_len += 6;
                }
                else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
            }

            if (checkBox6.Checked && textBox6.Text != "")
            {
                if (Convert.ToDouble(textBox6.Text) >=-6)
                {
                    setting_send[setting_len] = 7;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x1;
                    Amplitude_decay = Convert.ToDouble(textBox6.Text);
                    Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                    Amplitude_decay = 1 / Amplitude_decay;
                    Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                    Amplitude_decay *= 32768;
                    setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                    setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                    setting_len += 6;
                }
                else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
            }

            if (checkBox7.Checked && textBox7.Text != "")
            {
                if (Convert.ToDouble(textBox7.Text) >=-6)
                {
                    setting_send[setting_len] = 7;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x2;
                    Amplitude_decay = Convert.ToDouble(textBox7.Text);
                    Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                    Amplitude_decay = 1 / Amplitude_decay;
                    Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                    Amplitude_decay *= 32768;
                    setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                    setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                    setting_len += 6;
                }
                else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
            }

            if (checkBox8.Checked && textBox8.Text != "")
            {
                if (Convert.ToDouble(textBox8.Text) >=-6)
                {
                    setting_send[setting_len] = 7;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x3;
                    Amplitude_decay = Convert.ToDouble(textBox8.Text);
                    Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                    Amplitude_decay = 1 / Amplitude_decay;
                    Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                    Amplitude_decay *= 32768;
                    setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                    setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                    setting_len += 6;
                }
                else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
            }

            //信道时延（ID=31）
            if (textBox25.Text != "")
            {
                if (Convert.ToDouble(textBox25.Text) >= 0&& Convert.ToDouble(textBox25.Text) <= 1e5)
                {
                    setting_send[setting_len] = 31;
                    setting_send[setting_len + 1] = 2;
                    for (int i = 1; i <= 8; i++)
                    {
                        if (int.Parse(dSkinComboBox1.Text) == i)
                        {
                            for (int j = 1; j <= 8; j++)
                            {
                                if (int.Parse(dSkinComboBox2.Text) == j)
                                {
                                    int channel = (i - 1) * 16 + (j - 1);
                                    setting_send[setting_len + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    setting_send[setting_len + 3] = 0x0;
                    ChannelDelay = Convert.ToDouble(textBox25.Text);
                    ChannelDelay = ChannelDelay / 50 * 3;
                    setting_send[setting_len + 4] = (byte)((int)ChannelDelay & 0xFF);
                    setting_send[setting_len + 5] = (byte)(((int)ChannelDelay >> 8) & 0xFF);
                    setting_len += 6;
                }
                else MessageBox.Show("信道时延超限，输入值[0,100000]");
            }




            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;
            
            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len+8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            //存setting数据
            input = Convert.ToInt16(dSkinComboBox1.Text);
            output = Convert.ToInt16(dSkinComboBox2.Text);
            //信道时延
            settingLoad[input, output, 0, 1] = Convert.ToDouble(textBox25.Text);
            //相对时延
            settingLoad[input, output, 1, 1]= Convert.ToDouble(textBox1.Text);
            settingLoad[input, output, 2, 1]= Convert.ToDouble(textBox2.Text);
            settingLoad[input, output, 3, 1]= Convert.ToDouble(textBox3.Text);
            settingLoad[input, output, 4, 1]= Convert.ToDouble(textBox4.Text);
            //相对衰减
            settingLoad[input, output, 1, 2]= Convert.ToDouble(textBox5.Text);
            settingLoad[input, output, 2, 2]= Convert.ToDouble(textBox6.Text);
            settingLoad[input, output, 3, 2]= Convert.ToDouble(textBox7.Text);
            settingLoad[input, output, 4, 2]= Convert.ToDouble(textBox8.Text);
            //频移（扫频起点）
            settingLoad[input, output, 1, 3]= Convert.ToDouble(textBox9.Text);
            settingLoad[input, output, 2, 3]= Convert.ToDouble(textBox10.Text);
            settingLoad[input, output, 3, 3]= Convert.ToDouble(textBox11.Text);
            settingLoad[input, output, 4, 3]= Convert.ToDouble(textBox12.Text);
            //瑞利衰落使能
            settingLoad2[input, output, 1, 1] = checkBox1.Checked;
            settingLoad2[input, output, 2, 1] = checkBox2.Checked;
            settingLoad2[input, output, 3, 1] = checkBox3.Checked;
            settingLoad2[input, output, 4, 1] = checkBox4.Checked;
            //使能
            settingLoad2[input, output, 1, 2] = checkBox5.Checked;
            settingLoad2[input, output, 2, 2] = checkBox6.Checked;
            settingLoad2[input, output, 3, 2] = checkBox7.Checked;
            settingLoad2[input, output, 4, 2] = checkBox8.Checked;

            //if (dSkinComboBox1.Text != "" && dSkinComboBox2.Text != "")
            //{
            //    for (int i = 0; i < 8; i++)
            //    {
            //        for (int j = 0; j < 8; j++)
            //        {
            //            if (dSkinComboBox1.SelectedIndex == i && dSkinComboBox2.SelectedIndex == j)
            //            {
            //                if (checkBox5.Checked == true || checkBox6.Checked == true || checkBox7.Checked == true || checkBox8.Checked == true)
            //                    paintdelegate(1, i + 1, j + 1, true);
            //                else paintdelegate(1, i + 1, j + 1, false);
            //            }
            //        }
            //    }
            //}


            //main窗体画连接图
            if (dSkinComboBox1.Text != "" && dSkinComboBox2.Text != "")
            {
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        if (dSkinComboBox1.SelectedIndex == i && dSkinComboBox2.SelectedIndex == j)
                        {
                            if (checkBox5.Checked == true || checkBox6.Checked == true || checkBox7.Checked == true || checkBox8.Checked == true)
                                paintData[i, j] = true;
                            else
                                paintData[i, j] = false;

                        }
                    }
                }
                paintdelegate(1, paintData);
            }

        }

        public void Rayleigh_Array(double[,,,] RayleighArray,int Input_channel, int Output_channel, int Multipath_flag)
        {
            for(int i = 1;i<10;i++)
            {
                if (Input_channel == i)
                { 
                    for (int j = 1;j<10;j++)
                    {
                        if(Output_channel==j)
                        {
                            for(int k = 0;k<4;k++)
                            {
                                if(Multipath_flag==k)
                                {
                                    for(int l = 1;l<4;l++)
                                    rayleighLoad[i,j,k,l]= RayleighArray[i,j,k,l];  
                                }
                            }
                        }
                    }
                }
            }
        }
        public void Sweep_Array(double[,,,] SweepArray,int Input_channel, int Output_channel, int Multipath_flag1)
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
                                if (Multipath_flag1 == k)
                                {
                                    for (int l = 1; l < 5; l++)
                                        sweepload[i, j, k, l] = SweepArray[i, j, k, l];
                                }
                            }
                        }
                    }
                }
            }
        }
        private void dSkinButton1_Click(object sender, EventArgs e)
        {
            RayleighDeclined rayleighdeclined = new RayleighDeclined();
            if (dSkinComboBox1.Text != "")
                rayleighdeclined.Input_channel = int.Parse(dSkinComboBox1.Text);
            else
            { 
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                rayleighdeclined.Output_channel = int.Parse(dSkinComboBox2.Text);
            else
            {
                MessageBox.Show("请选择输出端");
                return;
            }
            rayleighdeclined.Multipath_flag = 0;
            rayleighdeclined.RayleighArray += Rayleigh_Array;
            rayleighdeclined.rayleigh = rayleighLoad;
            rayleighdeclined.Show();
        }


        private void dSkinButton2_Click(object sender, EventArgs e)
        {
            RayleighDeclined rayleighdeclined = new RayleighDeclined();
            if (dSkinComboBox1.Text != "")
                rayleighdeclined.Input_channel = int.Parse(dSkinComboBox1.Text);
            else 
            {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                rayleighdeclined.Output_channel = int.Parse(dSkinComboBox2.Text);
            else
            {
                MessageBox.Show("请选择输出端");
                return;
            }
            rayleighdeclined.Multipath_flag = 1;
            rayleighdeclined.RayleighArray += Rayleigh_Array;
            rayleighdeclined.rayleigh = rayleighLoad;
            rayleighdeclined.Show();
        }

        private void dSkinButton3_Click(object sender, EventArgs e)
        {
            RayleighDeclined rayleighdeclined = new RayleighDeclined();
            if (dSkinComboBox1.Text != "")
                rayleighdeclined.Input_channel = int.Parse(dSkinComboBox1.Text);
            else {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                rayleighdeclined.Output_channel = int.Parse(dSkinComboBox2.Text);
            else {
                MessageBox.Show("请选择输出端");
                return;
            }
            rayleighdeclined.Multipath_flag = 2;
            rayleighdeclined.RayleighArray += Rayleigh_Array;
            rayleighdeclined.rayleigh = rayleighLoad;
            rayleighdeclined.Show();
        }

        private void dSkinButton4_Click(object sender, EventArgs e)
        {
            RayleighDeclined rayleighdeclined = new RayleighDeclined();
            if (dSkinComboBox1.Text != "")
                rayleighdeclined.Input_channel = int.Parse(dSkinComboBox1.Text);
            else {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                rayleighdeclined.Output_channel = int.Parse(dSkinComboBox2.Text);
            else {
                MessageBox.Show("请选择输出端");
                return;
            }
            rayleighdeclined.Multipath_flag = 3;
            rayleighdeclined.RayleighArray += Rayleigh_Array;
            rayleighdeclined.rayleigh = rayleighLoad;
            rayleighdeclined.Show();
        }


        private void dSkinButton6_Click(object sender, EventArgs e)
        {
            SweepSettings sweepsettings = new SweepSettings();
            if (dSkinComboBox1.Text != "")
                sweepsettings.Input_channel = int.Parse(dSkinComboBox1.Text);
            else {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                sweepsettings.Output_channel = int.Parse(dSkinComboBox2.Text);
            else{
                MessageBox.Show("请选择输出端");
                return;
            }
            //if(textBox9.Text!="")
            //sweepsettings.SweepStartpoint = double.Parse(textBox9.Text);
            //else {
            //    MessageBox.Show("请输入扫频起点");
            //    return;
            //}
            sweepsettings.Multipath_flag1 = 0;
            sweepsettings.SweepArray += Sweep_Array;
            sweepsettings.sweep = sweepload;
            sweepsettings.Show();
        }

        private void dSkinButton7_Click(object sender, EventArgs e)
        {
            SweepSettings sweepsettings = new SweepSettings();
            if (dSkinComboBox1.Text != "")
                sweepsettings.Input_channel = int.Parse(dSkinComboBox1.Text);
            else {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                sweepsettings.Output_channel = int.Parse(dSkinComboBox2.Text);
            else {
                MessageBox.Show("请选择输出端");
                return;
            }
            //if (textBox9.Text != "")
            //    sweepsettings.SweepStartpoint = double.Parse(textBox10.Text);
            //else {
            //    MessageBox.Show("请输入扫频起点");
            //    return;
            //}
            sweepsettings.Multipath_flag1 = 1;
            sweepsettings.SweepArray += Sweep_Array;
            sweepsettings.sweep = sweepload;
            sweepsettings.Show();
        }

        private void dSkinButton8_Click(object sender, EventArgs e)
        {
            SweepSettings sweepsettings = new SweepSettings();
            if (dSkinComboBox1.Text != "")
                sweepsettings.Input_channel = int.Parse(dSkinComboBox1.Text);
            else {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                sweepsettings.Output_channel = int.Parse(dSkinComboBox2.Text);
            else {
                MessageBox.Show("请选择输出端");
                return;
            }
            //if (textBox9.Text != "")
            //    sweepsettings.SweepStartpoint = double.Parse(textBox11.Text);
            //else {
            //    MessageBox.Show("请输入扫频起点");
            //    return;
            //}
            sweepsettings.Multipath_flag1 = 2;
            sweepsettings.SweepArray += Sweep_Array;
            sweepsettings.sweep = sweepload;
            sweepsettings.Show();
        }

        private void dSkinButton9_Click(object sender, EventArgs e)
        {
            SweepSettings sweepsettings = new SweepSettings();
            if (dSkinComboBox1.Text != "")
                sweepsettings.Input_channel = int.Parse(dSkinComboBox1.Text);
            else {
                MessageBox.Show("请选择输入端");
                return;
            }
            if (dSkinComboBox2.Text != "")
                sweepsettings.Output_channel = int.Parse(dSkinComboBox2.Text);
            else {
                MessageBox.Show("请选择输出端");
                return;
            }
            //if (textBox9.Text != "")
            //    sweepsettings.SweepStartpoint = double.Parse(textBox12.Text);
            //else {
            //    MessageBox.Show("请输入扫频起点");
            //    return;
            //}
            sweepsettings.Multipath_flag1 = 3;
            sweepsettings.SweepArray += Sweep_Array;
            sweepsettings.sweep = sweepload;
            sweepsettings.Show();
        }

        private void settingload(int i,int j)
        {
            //settingLoad[i, j, 1, 1]//[输入端，输出端，多径号，列]
            //信道时延
            textBox25.Text = Convert.ToString(settingLoad[i, j, 0, 1]) ;
            //相对时延
            textBox1.Text = Convert.ToString(settingLoad[i, j, 1, 1]);
            textBox2.Text = Convert.ToString(settingLoad[i, j, 2, 1]);
            textBox3.Text = Convert.ToString(settingLoad[i, j, 3, 1]);
            textBox4.Text = Convert.ToString(settingLoad[i, j, 4, 1]);
            //相对衰减
            textBox5.Text = Convert.ToString(settingLoad[i, j, 1, 2]);
            textBox6.Text = Convert.ToString(settingLoad[i, j, 2, 2]);
            textBox7.Text = Convert.ToString(settingLoad[i, j, 3, 2]);
            textBox8.Text = Convert.ToString(settingLoad[i, j, 4, 2]);
            //频移（扫频起点）
            textBox9.Text = Convert.ToString(settingLoad[i, j, 1, 3]);
            textBox10.Text = Convert.ToString(settingLoad[i, j, 2, 3]);
            textBox11.Text = Convert.ToString(settingLoad[i, j, 3, 3]);
            textBox12.Text = Convert.ToString(settingLoad[i, j, 4, 3]);
            //瑞利衰落使能
            checkBox1.Checked = settingLoad2[i, j, 1, 1];
            checkBox2.Checked = settingLoad2[i, j, 2, 1];
            checkBox3.Checked = settingLoad2[i, j, 3, 1];
            checkBox4.Checked = settingLoad2[i, j, 4, 1];
            //使能
            checkBox5.Checked = settingLoad2[i, j, 1, 2];
            checkBox6.Checked = settingLoad2[i, j, 2, 2];
            checkBox7.Checked = settingLoad2[i, j, 3, 2];
            checkBox8.Checked = settingLoad2[i, j, 4, 2];
        }

        //setting界面数据加载
        private void dSkinComboBox1_TextChanged(object sender, EventArgs e)
        {
            for(int i = 1;i<=8;i++)
            {
                if (dSkinComboBox1.Text == Convert.ToString(i))
                { 
                for(int j = 1;j<=8;j++)
                    {
                        if (dSkinComboBox2.Text == Convert.ToString(j))
                            settingload(i,j);
                    }
                }
            }
        }



        public bool [] channel = new bool[17];
        public bool[] channel1 = new bool[17];
        public bool channelcheck;
        private void dSkinButton10_Click(object sender, EventArgs e)
        {
            if (checkBox9.Checked) channel[0] = true; else channel[0] = false;
            if (checkBox10.Checked ) channel[1] = true; else channel[1]= false;
            if (checkBox11.Checked ) channel[2] = true; else channel[2]= false;
            if (checkBox12.Checked ) channel[3] = true; else channel[3]= false;
            if (checkBox13.Checked ) channel[4] = true; else channel[4]= false;
            if (checkBox14.Checked ) channel[5] = true; else channel[5]= false; 
            if (checkBox15.Checked ) channel[6] = true; else channel[6]= false;
            if (checkBox24.Checked ) channel[7] = true; else channel[7]= false;
            if (checkBox25.Checked ) channel[8] = true; else channel[8]= false;
            if (checkBox26.Checked ) channel[9] = true; else channel[9]= false;
            if (checkBox27.Checked) channel[10] = true; else channel[10] = false;
            if (checkBox28.Checked) channel[11] = true; else channel[11] = false;
            if (checkBox29.Checked) channel[12] = true; else channel[12] = false;
            if (checkBox30.Checked) channel[13] = true; else channel[13] = false;
            if (checkBox31.Checked) channel[14] = true; else channel[14] = false;
            if (checkBox32.Checked) channel[15] = true; else channel[15]= false;

            for (int i = 0; i < 8; i++)
            {
                for(int j=8;j<16;j++)
                {
                    if (channel[i] && channel[j] && i + 8 != j)
                    {
                        if (checkBox20.Checked || checkBox21.Checked || checkBox22.Checked || checkBox23.Checked)
                            paintData[i, j - 8] = true;
                        else paintData[i, j - 8] = false;
                    }
                    else paintData[i, j - 8] = false;
                }
            }
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] && channel[j] && i+8!=j)
                    {
                        //存setting数据
                        input = i+1;
                        output = j-7;
                        //信道时延
                        settingLoad[input, output, 0, 1] = Convert.ToDouble(textBox26.Text);
                        //相对时延
                        settingLoad[input, output, 1, 1] = Convert.ToDouble(textBox15.Text);
                        settingLoad[input, output, 2, 1] = Convert.ToDouble(textBox16.Text);
                        settingLoad[input, output, 3, 1] = Convert.ToDouble(textBox17.Text);
                        settingLoad[input, output, 4, 1] = Convert.ToDouble(textBox18.Text);
                        //相对衰减
                        settingLoad[input, output, 1, 2] = Convert.ToDouble(textBox14.Text);
                        settingLoad[input, output, 2, 2] = Convert.ToDouble(textBox19.Text);
                        settingLoad[input, output, 3, 2] = Convert.ToDouble(textBox20.Text);
                        settingLoad[input, output, 4, 2] = Convert.ToDouble(textBox21.Text);
                        //频移（扫频起点）
                        settingLoad[input, output, 1, 3] = Convert.ToDouble(textBox13.Text);
                        settingLoad[input, output, 2, 3] = Convert.ToDouble(textBox22.Text);
                        settingLoad[input, output, 3, 3] = Convert.ToDouble(textBox23.Text);
                        settingLoad[input, output, 4, 3] = Convert.ToDouble(textBox24.Text);
                        //瑞利衰落使能
                        settingLoad2[input, output, 1, 1] = checkBox16.Checked;
                        settingLoad2[input, output, 2, 1] = checkBox17.Checked;
                        settingLoad2[input, output, 3, 1] = checkBox18.Checked;
                        settingLoad2[input, output, 4, 1] = checkBox19.Checked;
                        //使能
                        settingLoad2[input, output, 1, 2] = checkBox20.Checked;
                        settingLoad2[input, output, 2, 2] = checkBox21.Checked;
                        settingLoad2[input, output, 3, 2] = checkBox22.Checked;
                        settingLoad2[input, output, 4, 2] = checkBox23.Checked;
                    }
                   // else if(channel[i] && channel[j] && i + 8 == j)
                    else
                    {
                        //存setting数据
                        input = i + 1;
                        output = j - 7;
                        //使能
                        settingLoad2[input, output, 1, 2] = false;
                        settingLoad2[input, output, 2, 2] = false;
                        settingLoad2[input, output, 3, 2] = false;
                        settingLoad2[input, output, 4, 2] = false;
                    }
                }
            }

            if (checkBox20.Checked || checkBox21.Checked || checkBox22.Checked || checkBox23.Checked)
                channelcheck = true; else channelcheck=false;
            if (checkBox9.Checked && channelcheck) channel1[0] = true; else channel1[0] = false;
            if (checkBox10.Checked && channelcheck) channel1[1] = true; else channel1[1] = false;
            if (checkBox11.Checked && channelcheck) channel1[2] = true; else channel1[2] = false;
            if (checkBox12.Checked && channelcheck) channel1[3] = true; else channel1[3] = false;
            if (checkBox13.Checked && channelcheck) channel1[4] = true; else channel1[4] = false;
            if (checkBox14.Checked && channelcheck) channel1[5] = true; else channel1[5] = false;
            if (checkBox15.Checked && channelcheck) channel1[6] = true; else channel1[6] = false;
            if (checkBox24.Checked && channelcheck) channel1[7] = true; else channel1[7] = false;
            if (checkBox25.Checked && channelcheck) channel1[8] = true; else channel1[8] = false;
            if (checkBox26.Checked && channelcheck) channel1[9] = true; else channel1[9] = false;
            if (checkBox27.Checked && channelcheck) channel1[10] = true; else channel1[10] = false;
            if (checkBox28.Checked && channelcheck) channel1[11] = true; else channel1[11] = false;
            if (checkBox29.Checked && channelcheck) channel1[12] = true; else channel1[12] = false;
            if (checkBox30.Checked && channelcheck) channel1[13] = true; else channel1[13] = false;
            if (checkBox31.Checked && channelcheck) channel1[14] = true; else channel1[14] = false;
            if (checkBox32.Checked && channelcheck) channel1[15] = true; else channel1[15] = false;
            //main窗体绘制连接关系
            paintdelegate1(1, channel1);



            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;
            //多径信道使能（参数ID=2）
            //多径1
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                        if (channel[i]==true && channel[j] == true )
                        {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x0;
                        if (checkBox20.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox20.Checked|| i + 8 == j)
                            setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                        }
                        else
                        {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x0;
                        setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                        }
                }
            }

            //多径2
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true )
                    {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x1;
                        if (checkBox21.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox21.Checked|| i + 8 == j)
                            setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                    }
                    else
                    {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x1;
                        setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                    }
                }
            }

            //多径3
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true)
                    {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x2;
                        if (checkBox22.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox22.Checked || i + 8 == j)
                            setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                    }
                    else
                    {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x2;
                        setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                    }
                }
            }


            //多径4
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true)
                    {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x3;
                        if (checkBox23.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox23.Checked || i + 8 == j)
                            setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                    }
                    else
                    {
                        setting_send[setting_len] = 2;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x3;
                        setting_send[setting_len + 4] = 0;
                        setting_len = setting_len + 5;
                    }
                }
            }

            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;

            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len + 8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            Delay(waittime);

            //多径相对时延（参数ID=3）
            if (checkBox20.Checked && textBox15.Text != "")
            {
                if (Convert.ToDouble(textBox15.Text) >= 0 && Convert.ToDouble(textBox15.Text) <= 6400)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 3;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x0;
                                //多径时延范围0-1000，小端，低位在前 textbox的值0-8333.3333
                                Multipath_delay = Convert.ToDouble(textBox15.Text);
                                Multipath_delay = Multipath_delay / 50 * 3;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                                //setting_send[setting_len + 4] = Convert.ToByte(Multipath_delay);
                                //setting_send[setting_len + 5] = 0x0;
                                setting_len = setting_len + 6;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }
            if (checkBox21.Checked && textBox16.Text != "")
            {
                if (Convert.ToDouble(textBox16.Text) >= 0 && Convert.ToDouble(textBox16.Text) <= 6400)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 3;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x1;
                                Multipath_delay = Convert.ToDouble(textBox16.Text);
                                Multipath_delay = Multipath_delay / 50 * 3;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                                setting_len = setting_len + 6;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }
            if (checkBox22.Checked && textBox17.Text != "")
            {
                if (Convert.ToDouble(textBox17.Text) >= 0 && Convert.ToDouble(textBox17.Text) <= 6400)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 3;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x2;
                                Multipath_delay = Convert.ToDouble(textBox17.Text);
                                Multipath_delay = Multipath_delay / 50 * 3;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                                setting_len = setting_len + 6;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }
            if (checkBox23.Checked && textBox18.Text != "")
            {
                if (Convert.ToDouble(textBox18.Text) >= 0 && Convert.ToDouble(textBox18.Text) <= 6400)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 3;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x3;
                                Multipath_delay = Convert.ToDouble(textBox18.Text);
                                Multipath_delay = Multipath_delay / 50 * 3;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);
                                setting_len = setting_len + 6;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入时延超限，输入值0～6400");
            }


            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;

            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len + 8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            Delay(waittime);


            //多径频移（参数ID=4）
            if (checkBox20.Checked && textBox13.Text != "")
            {
                if (Convert.ToDouble(textBox13.Text) >= -1.8e6 && Convert.ToDouble(textBox13.Text) <= 1.8e6)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 4;
                                setting_send[setting_len + 1] = 4;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x0;
                                Multipath_frequency = Convert.ToDouble(textBox13.Text);
                                Multipath_frequency = Multipath_frequency * 71.58278827;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                                setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                                setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                                setting_len = setting_len + 8;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }
            if (checkBox21.Checked && textBox22.Text != "")
            {
                if (Convert.ToDouble(textBox22.Text) >= -1.8e6 && Convert.ToDouble(textBox22.Text) <= 1.8e6)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 4;
                                setting_send[setting_len + 1] = 4;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x1;
                                //-2^27-2^27
                                Multipath_frequency = Convert.ToDouble(textBox22.Text);
                                Multipath_frequency = Multipath_frequency * 71.58278827;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                                setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                                setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                                setting_len = setting_len + 8;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }
            if (checkBox22.Checked && textBox23.Text != "")
            {
                if (Convert.ToDouble(textBox23.Text) >= -1.8e6 && Convert.ToDouble(textBox23.Text) <= 1.8e6)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 4;
                                setting_send[setting_len + 1] = 4;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x2;
                                Multipath_frequency = Convert.ToDouble(textBox23.Text);
                                Multipath_frequency = Multipath_frequency * 71.58278827;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                                setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                                setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                                setting_len = setting_len + 8;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }
            if (checkBox23.Checked && textBox24.Text != "")
            {
                if (Convert.ToDouble(textBox24.Text) >= -1.8e6 && Convert.ToDouble(textBox24.Text) <= 1.8e6)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 8; j < 16; j++)
                        {
                            if (channel[i] == true && channel[j] == true && i + 8 != j)
                            {
                                setting_send[setting_len] = 4;
                                setting_send[setting_len + 1] = 4;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x3;
                                Multipath_frequency = Convert.ToDouble(textBox24.Text);
                                Multipath_frequency = Multipath_frequency * 71.58278827;
                                setting_send[setting_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                                setting_send[setting_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                                setting_send[setting_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                                setting_len = setting_len + 8;
                            }
                        }
                    }
                }
                else MessageBox.Show("输入频移超限，输入值-1.8M～1.8M");
            }



            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;

            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len + 8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            Delay(waittime);



            //多径瑞利衰落使能（ID=5）
            //多径1瑞利衰落使能
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        setting_send[setting_len] = 5;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x0;
                        if (checkBox16.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox16.Checked)
                            setting_send[setting_len + 4] = 0;
                        setting_len += 5;
                    }
                }
            }

            //多径2瑞利衰落使能
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        setting_send[setting_len] = 5;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x1;
                        if (checkBox17.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox17.Checked)
                            setting_send[setting_len + 4] = 0;
                        setting_len += 5;
                    }
                }
            }

            //多径3瑞利衰落使能
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        setting_send[setting_len] = 5;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x2;
                        if (checkBox18.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox18.Checked)
                            setting_send[setting_len + 4] = 0;
                        setting_len += 5;
                    }
                }
            }

            //多径4瑞利衰落使能
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        setting_send[setting_len] = 5;
                        setting_send[setting_len + 1] = 1;
                        int channel = i * 16 + (j - 8);
                        setting_send[setting_len + 2] = Convert.ToByte(channel);
                        setting_send[setting_len + 3] = 0x3;
                        if (checkBox19.Checked)
                            setting_send[setting_len + 4] = 1;
                        if (!checkBox19.Checked)
                            setting_send[setting_len + 4] = 0;
                        setting_len += 5;
                    }
                }
            }



            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;

            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len + 8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            Delay(waittime);


            //幅值衰减（ID=7）
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        if (checkBox20.Checked && textBox14.Text != "")
                        {
                            if (Convert.ToDouble(textBox14.Text) >=-6)
                            {
                                setting_send[setting_len] = 7;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x0;
                                Amplitude_decay = Convert.ToDouble(textBox14.Text);
                                Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                                Amplitude_decay = 1 / Amplitude_decay;
                                Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                                Amplitude_decay *= 32768;
                                setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                                setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                                setting_len += 6;
                            }
                            else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
                        }
                    }
                }
            }


            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        if (checkBox21.Checked && textBox19.Text != "")
                        {
                            if (Convert.ToDouble(textBox19.Text) >=-6)
                            {
                                setting_send[setting_len] = 7;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x1;
                                Amplitude_decay = Convert.ToDouble(textBox19.Text);
                                Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                                Amplitude_decay = 1 / Amplitude_decay;
                                Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                                Amplitude_decay *= 32768;
                                setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                                setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                                setting_len += 6;
                            }
                            else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
                        }
                    }
                }
            }

            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        if (checkBox22.Checked && textBox20.Text != "")
                        {
                            if (Convert.ToDouble(textBox20.Text) >=-6)
                            {
                                setting_send[setting_len] = 7;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x2;
                                Amplitude_decay = Convert.ToDouble(textBox20.Text);
                                Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                                Amplitude_decay = 1 / Amplitude_decay;
                                Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                                Amplitude_decay *= 32768;
                                setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                                setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                                setting_len += 6;
                            }
                            else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
                        }
                    }
                }
            }


            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        if (checkBox23.Checked && textBox21.Text != "")
                        {
                            if (Convert.ToDouble(textBox21.Text) >=-6)
                            {
                                setting_send[setting_len] = 7;
                                setting_send[setting_len + 1] = 2;
                                //int channel = (i - 1) * 16 + (j - 1);
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x3;
                                Amplitude_decay = Convert.ToDouble(textBox21.Text);
                                Amplitude_decay = (double)Math.Pow(10, Amplitude_decay / 10);
                                Amplitude_decay = 1 / Amplitude_decay;
                                Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                                Amplitude_decay *= 32768;
                                setting_send[setting_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                                setting_send[setting_len + 5] = (byte)((int)Amplitude_decay >> 8 & 0xFF);
                                setting_len += 6;
                            }
                            else MessageBox.Show("输入衰减超限，输入值[-6,∞)");
                        }
                    }
                }
            }

            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;

            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len + 8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            Delay(waittime);

            //信道时延(ID=31)
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (channel[i] == true && channel[j] == true && i + 8 != j)
                    {
                        if (textBox26.Text != "")
                        {
                            if (Convert.ToDouble(textBox26.Text) >= 0 && Convert.ToDouble(textBox26.Text) <= 1e5)
                            {
                                setting_send[setting_len] = 31;
                                setting_send[setting_len + 1] = 2;
                                int channel = i * 16 + (j - 8);
                                setting_send[setting_len + 2] = Convert.ToByte(channel);
                                setting_send[setting_len + 3] = 0x0;
                                ChannelDelay = Convert.ToDouble(textBox26.Text);
                                ChannelDelay = ChannelDelay / 50 * 3;
                                setting_send[setting_len + 4] = (byte)((int)ChannelDelay & 0xFF);
                                setting_send[setting_len + 5] = (byte)(((int)ChannelDelay >> 8) & 0xFF);
                                setting_len += 6;
                            }
                            else MessageBox.Show("信道时延超限，输入值[0,100000]");
                        }
                    }
                }
            }


            //组帧发送
            SettingArrary[0] = 0xfd;
            SettingArrary[1] = 0xb1;
            SettingArrary[2] = 0x85;
            SettingArrary[3] = 0x40;

            SettingArrary[4] = (byte)(setting_len & 0xFF);
            SettingArrary[5] = (byte)(setting_len >> 8 & 0xFF);

            Array.Copy(setting_send, 0, SettingArrary, 6, setting_len);

            SettingArrary[setting_len + 6] = 0xae;
            SettingArrary[setting_len + 7] = 0x86;

            UpSend(SettingArrary, setting_len + 8, 0);
            //ChangeArray(setting_send, setting_len);

            //清空setting_send数组          
            Array.Clear(setting_send, 0, setting_len);
            setting_len = 0;

            Delay(waittime);
        }

        private void dSkinButton11_Click(object sender, EventArgs e)
        {
            if (dSkinButton11.Text == "全选")
            {
                dSkinButton11.Text = "取消";
                checkBox9.Checked = true; checkBox10.Checked = true; checkBox11.Checked = true; checkBox12.Checked = true;
                checkBox13.Checked = true; checkBox14.Checked = true; checkBox15.Checked = true; checkBox24.Checked = true;
                checkBox25.Checked = true; checkBox26.Checked = true; checkBox27.Checked = true; checkBox28.Checked = true;
                checkBox29.Checked = true; checkBox30.Checked = true; checkBox31.Checked = true; checkBox32.Checked = true;
            }
            else
            {
                dSkinButton11.Text = "全选";
                checkBox9.Checked = false; checkBox10.Checked = false; checkBox11.Checked = false; checkBox12.Checked = false;
                checkBox13.Checked = false; checkBox14.Checked = false; checkBox15.Checked = false; checkBox24.Checked = false;
                checkBox25.Checked = false; checkBox26.Checked = false; checkBox27.Checked = false; checkBox28.Checked = false;
                checkBox29.Checked = false; checkBox30.Checked = false; checkBox31.Checked = false; checkBox32.Checked = false;
            }
        }

        // 清零数组的方法
        public void ClearPaintArray()
        {
            for (int i = 0; i < 17; i++)
            {
                channel1[i] = false ;
            }
            for (int i = 0; i < 8; i++)
            {
                for(int j = 0; j < 8; j++)
                {
                    paintData[i,j] = false ;
                }
            }
        }

        //非独占性延时函数,延时过时中界面仍可响应消息
        public static void Delay(int milliSecond)
        {
            int start = Environment.TickCount;
            while (Math.Abs(Environment.TickCount - start) < milliSecond)
            {
                Application.DoEvents();
            }
        }


    }
}
