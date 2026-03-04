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
    public partial class SweepSettings : Skin_VS_Dark
    {
        public int sweep_type;
        public byte [] SweepArrary = new byte[1000];
        public int SweepLen = 0;
        public int Multipath_flag1;
        public double SweepEndpoint;
        public double SweepStartpoint;
        public double SweepStartpoint1;
        public double SweepSpeed;
        public int Input_channel;
        public int Output_channel;
        //[输入端，输出端，多径号，数据种类（1下拉栏，2扫频终点，3扫频速度）]
        public double[,,,] sweepsetting = new double[9,9,5,5];
        public double[,,,]sweep = new double[9,9,5,5];

        public SweepSettings()
        {
            InitializeComponent();
        }

        public delegate void SweepArrayHandler(double[,,,] Sweep_send, int Input_channel, int Output_channel, int Multipath_flag);//定义委托
        public event SweepArrayHandler SweepArray;//定义事件


        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);

        private void sweepload(double[,,,] sweep)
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
                                    dSkinComboBox1.SelectedIndex = Convert.ToInt16(sweep[i, j, k, 1]);
                                    textBox1.Text = Convert.ToString(sweep[i, j, k, 2]);
                                    textBox2.Text = Convert.ToString(sweep[i, j, k, 3]);
                                    textBox3.Text = Convert.ToString(sweep[i, j, k, 4]);
                                }
                            }
                        }
                    }
                }
            }
        }




        private void SweepSettings_Load(object sender, EventArgs e)
        {
            LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
            sweepload(sweep);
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
            list.Add("关闭");
            list.Add("到终点停止");
            list.Add("到终点折返");
            return list;
        }


        private Timer timer;
        private TimeSpan targetTime;
        private DateTime startTime;
        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsedTime = DateTime.Now - startTime;
            timeLabel.Text = elapsedTime.ToString(@"hh\:mm\:ss\.fff");

            if (elapsedTime >= targetTime)
            {
                timer.Stop();
                //MessageBox.Show("Time's up!");
            }
        }



        //(起点子帧ID=23；终点子帧ID=17；速度子帧ID=18；扫频模式ID=19)
        private void dSkinButton5_Click(object sender, EventArgs e)
        {
            if (dSkinComboBox1.SelectedIndex == 1 || dSkinComboBox1.SelectedIndex == 2)
            {
                //计时
                timer = new Timer();
                timer.Interval = 1; // 1ms更新一次
                timer.Tick += Timer_Tick;

                startTime = DateTime.Now;
                timer.Start();

                // 设置目标时间为5秒（可以根据需要修改）
                targetTime = TimeSpan.FromSeconds((Convert.ToSingle(textBox1.Text) - Convert.ToSingle(textBox3.Text)) / Convert.ToSingle(textBox2.Text));
            }


            for (int i = 0; i < 3; i++)
            {
                if (dSkinComboBox1.SelectedIndex == i)
                    sweep_type = i;
            }

            SweepArrary[0] = 0xfd;
            SweepArrary[1] = 0xb1;
            SweepArrary[2] = 0x85;
            SweepArrary[3] = 0x40;
            SweepLen += 4;
            //帧长
            SweepLen += 2;

            if (sweep_type != 0)
            {
                if (Convert.ToDouble(textBox3.Text) >= -1.8e6 && Convert.ToDouble(textBox3.Text) <= 1.8e6)
                {
                    //////扫频起点ID=23）  //修改，频移和扫频起点分开了
                    SweepArrary[SweepLen] = 23;
                    SweepArrary[SweepLen + 1] = 4;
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
                                    SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    //多径号
                    SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                    SweepStartpoint = Convert.ToDouble(textBox3.Text);
                    SweepStartpoint1 = SweepStartpoint * 71.58278827;
                    SweepArrary[SweepLen + 4] = (byte)((int)SweepStartpoint1 & 0xFF);
                    SweepArrary[SweepLen + 5] = (byte)(((int)SweepStartpoint1 >> 8) & 0xFF);
                    SweepArrary[SweepLen + 6] = (byte)(((int)SweepStartpoint1 >> 16) & 0xFF);
                    SweepArrary[SweepLen + 7] = (byte)(((int)SweepStartpoint1 >> 24) & 0xFF);
                    SweepLen += 8;
                }
                else MessageBox.Show("扫频起点超限，输入值-1.8M～1.8M");

                //////(扫频终点ID=17)
                if (Convert.ToDouble(textBox1.Text) >= -1.8e6 && Convert.ToDouble(textBox1.Text) <= 1.8e6)
                {
                    SweepArrary[SweepLen] = 17;
                    SweepArrary[SweepLen + 1] = 4;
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
                                    SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);

                    SweepEndpoint = Convert.ToDouble(textBox1.Text);
                    SweepEndpoint *= 71.58278827;
                    SweepArrary[SweepLen + 4] = (byte)((int)SweepEndpoint & 0xFF);
                    SweepArrary[SweepLen + 5] = (byte)(((int)SweepEndpoint >> 8) & 0xFF);
                    SweepArrary[SweepLen + 6] = (byte)(((int)SweepEndpoint >> 16) & 0xFF);
                    SweepArrary[SweepLen + 7] = (byte)(((int)SweepEndpoint >> 24) & 0xFF);
                    SweepLen += 8;
                }
                else MessageBox.Show("扫频终点超限，输入值-1.8M～1.8M");

                ///////(扫频速度ID=18)
                if (Convert.ToDouble(textBox2.Text) >= -5e4 && Convert.ToDouble(textBox2.Text) <= 5e4)
                {
                    SweepArrary[SweepLen] = 18;
                    SweepArrary[SweepLen + 1] = 4;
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
                                    SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                                }
                            }
                        }
                    }
                    SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                    SweepSpeed = Convert.ToDouble(textBox2.Text);
                    SweepSpeed = SweepSpeed * 71.58278827 * Math.Pow(2, 15) / 1000000;
                    SweepArrary[SweepLen + 4] = (byte)((int)SweepSpeed & 0xFF);
                    SweepArrary[SweepLen + 5] = (byte)(((int)SweepSpeed >> 8) & 0xFF);
                    SweepArrary[SweepLen + 6] = (byte)(((int)SweepSpeed >> 16) & 0xFF);
                    SweepArrary[SweepLen + 7] = (byte)(((int)SweepSpeed >> 24) & 0xFF);
                    SweepLen += 8;
                }
                else MessageBox.Show("扫频速度超限，输入值-50K～50K");

                //////(扫频模式ID=19)
                SweepArrary[SweepLen] = 19;
                SweepArrary[SweepLen + 1] = 1;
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
                                SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                //多径号
                SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                if (sweep_type == 1)
                    SweepArrary[SweepLen + 4] = 0x01;
                if(sweep_type == 2)
                    SweepArrary[SweepLen + 4] = 0x02;
                SweepLen += 5;

                //////(重启子帧ID=20)
                SweepArrary[SweepLen] = 20;
                SweepArrary[SweepLen + 1] = 1;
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
                                SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                //多径号
                SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                SweepArrary[SweepLen + 4] = 1;
                SweepLen += 5;

                SweepArrary[4] = (byte)((SweepLen-6) & 0xFF);
                SweepArrary[5] = (byte)((SweepLen-6) >> 8 & 0xFF);
                SweepArrary[SweepLen] = 0xae;
                SweepArrary[SweepLen+1] = 0x86;
                SweepLen += 2;

                UpSend(SweepArrary, SweepLen, 0);
                //清空SweepArrary数组          
                Array.Clear(SweepArrary, 0, SweepLen);
                SweepLen = 0;

                //传扫频设置数据到setting
                for (int i = 0; i < 3; i++)
                {
                    if (dSkinComboBox1.SelectedIndex == i)
                        sweepsetting[Input_channel, Output_channel, Multipath_flag1, 1] = i;
                }
                sweepsetting[Input_channel, Output_channel, Multipath_flag1, 2] = Convert.ToDouble(textBox1.Text);
                sweepsetting[Input_channel, Output_channel, Multipath_flag1, 3] = Convert.ToDouble(textBox2.Text);
                sweepsetting[Input_channel, Output_channel, Multipath_flag1, 4] = Convert.ToDouble(textBox3.Text);
                SweepArray(sweepsetting, Input_channel, Output_channel, Multipath_flag1);

                //this.Close();
            }
            
            if(sweep_type == 0)
            {
                //////(扫频模式ID=19)
                SweepArrary[SweepLen] = 19;
                SweepArrary[SweepLen + 1] = 1;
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
                                SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                //多径号
                SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                if (sweep_type == 0)
                    SweepArrary[SweepLen + 4] = 0x00;
                SweepLen += 5;

                SweepArrary[4] = (byte)((SweepLen-6) & 0xFF);
                SweepArrary[5] = (byte)((SweepLen-6) >> 8 & 0xFF);
                SweepArrary[SweepLen] = 0xae;
                SweepArrary[SweepLen + 1] = 0x86;
                SweepLen += 2;

                UpSend(SweepArrary, SweepLen, 0);
                //清空SweepArrary数组          
                Array.Clear(SweepArrary, 0, SweepLen);
                SweepLen = 0;


                //传扫频设置数据到setting
                for (int i = 0; i < 3; i++)
                {
                    if (dSkinComboBox1.SelectedIndex == i)
                        sweepsetting[Input_channel, Output_channel, Multipath_flag1, 1] = i;
                }
                sweepsetting[Input_channel, Output_channel, Multipath_flag1, 2] = Convert.ToDouble(textBox1.Text);
                sweepsetting[Input_channel, Output_channel, Multipath_flag1, 3] = Convert.ToDouble(textBox2.Text);
                sweepsetting[Input_channel, Output_channel, Multipath_flag1, 4] = Convert.ToDouble(textBox3.Text);
                SweepArray(sweepsetting, Input_channel, Output_channel, Multipath_flag1);

                //this.Close();
            }

        }



        //多径扫频重启
        private void dSkinButton1_Click(object sender, EventArgs e)
        {
            if (dSkinComboBox1.SelectedIndex == 1 || dSkinComboBox1.SelectedIndex == 2)
            {
                //计时
                timer = new Timer();
                timer.Interval = 1; // 1ms更新一次
                timer.Tick += Timer_Tick;

                startTime = DateTime.Now;
                timer.Start();

                // 设置目标时间为5秒（可以根据需要修改）
                targetTime = TimeSpan.FromSeconds((Convert.ToSingle(textBox1.Text) - Convert.ToSingle(textBox3.Text)) / Convert.ToSingle(textBox2.Text));
            }


            for (int i = 0; i < 3; i++)
            {
                if (dSkinComboBox1.SelectedIndex == i)
                    sweep_type = i;
            }


            //帧头
            SweepArrary[SweepLen] = 0xfd;
            SweepArrary[SweepLen + 1] = 0xb1;
            SweepArrary[SweepLen + 2] = 0x85;
            SweepArrary[SweepLen + 3] = 0x40;
            SweepLen += 4;

            //帧长
            SweepLen += 2;

            if (sweep_type == 1 || sweep_type == 2)
            {
                ////////（频移子帧（扫频起点）ID=4）//修改频移子帧和扫频起点分开ID=23
                //if (Convert.ToDouble(textBox3.Text) >= -3e6 && Convert.ToDouble(textBox3.Text) <= 3e6)
                //{
                //    SweepArrary[SweepLen] = 23;
                //    SweepArrary[SweepLen + 1] = 4;
                //    //输入输出端
                //    for (int i = 1; i <= 8; i++)
                //    {
                //        if (Input_channel == i)
                //        {
                //            for (int j = 1; j <= 8; j++)
                //            {
                //                if (Output_channel == j)
                //                {
                //                    int channel = (i - 1) * 16 + (j - 1);
                //                    SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                //                }
                //            }
                //        }
                //    }
                //    //多径号
                //    SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                //    SweepStartpoint = Convert.ToDouble(textBox3.Text);
                //    SweepStartpoint1 = SweepStartpoint * 35.79139413;
                //    SweepArrary[SweepLen + 4] = (byte)((int)SweepStartpoint1 & 0xFF);
                //    SweepArrary[SweepLen + 5] = (byte)(((int)SweepStartpoint1 >> 8) & 0xFF);
                //    SweepArrary[SweepLen + 6] = (byte)(((int)SweepStartpoint1 >> 16) & 0xFF);
                //    SweepArrary[SweepLen + 7] = (byte)(((int)SweepStartpoint1 >> 24) & 0xFF);
                //    SweepLen += 8;
                //}
                //else MessageBox.Show("扫频起点超限，输入值-3M～3M");

                ////////(扫频终点ID=17)
                //if (Convert.ToDouble(textBox1.Text) >= -3e6 && Convert.ToDouble(textBox1.Text) <= 3e6)
                //{
                //    SweepArrary[SweepLen] = 17;
                //    SweepArrary[SweepLen + 1] = 4;
                //    //输入输出端
                //    for (int i = 1; i <= 8; i++)
                //    {
                //        if (Input_channel == i)
                //        {
                //            for (int j = 1; j <= 8; j++)
                //            {
                //                if (Output_channel == j)
                //                {
                //                    int channel = (i - 1) * 16 + (j - 1);
                //                    SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                //                }
                //            }
                //        }
                //    }
                //    SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);

                //    SweepEndpoint = Convert.ToDouble(textBox1.Text);
                //    SweepEndpoint *= 35.79139413;
                //    SweepArrary[SweepLen + 4] = (byte)((int)SweepEndpoint & 0xFF);
                //    SweepArrary[SweepLen + 5] = (byte)(((int)SweepEndpoint >> 8) & 0xFF);
                //    SweepArrary[SweepLen + 6] = (byte)(((int)SweepEndpoint >> 16) & 0xFF);
                //    SweepArrary[SweepLen + 7] = (byte)(((int)SweepEndpoint >> 24) & 0xFF);
                //    SweepLen += 8;
                //}
                //else MessageBox.Show("扫频重点超限，输入值-3M～3M");

                /////////(扫频速度ID=18)
                //if (Convert.ToDouble(textBox2.Text) >= -2.7e4 && Convert.ToDouble(textBox2.Text) <= 2.7e4)
                //{
                //    SweepArrary[SweepLen] = 18;
                //    SweepArrary[SweepLen + 1] = 2;
                //    //输入输出端
                //    for (int i = 1; i <= 8; i++)
                //    {
                //        if (Input_channel == i)
                //        {
                //            for (int j = 1; j <= 8; j++)
                //            {
                //                if (Output_channel == j)
                //                {
                //                    int channel = (i - 1) * 16 + (j - 1);
                //                    SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                //                }
                //            }
                //        }
                //    }
                //    SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                //    SweepSpeed = Convert.ToDouble(textBox2.Text);
                //    SweepSpeed = SweepSpeed * 35.79139413 * Math.Pow(2, 15) / 1000000;
                //    SweepArrary[SweepLen + 4] = (byte)((int)SweepSpeed & 0xFF);
                //    SweepArrary[SweepLen + 5] = (byte)(((int)SweepSpeed >> 8) & 0xFF);
                //    SweepLen += 6;
                //}
                //else MessageBox.Show("扫频速度超限，输入值-27K～27K");

                ////////(扫频模式ID=19)
                //SweepArrary[SweepLen] = 19;
                //SweepArrary[SweepLen + 1] = 1;
                ////输入输出端
                //for (int i = 1; i <= 8; i++)
                //{
                //    if (Input_channel == i)
                //    {
                //        for (int j = 1; j <= 8; j++)
                //        {
                //            if (Output_channel == j)
                //            {
                //                int channel = (i - 1) * 16 + (j - 1);
                //                SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                //            }
                //        }
                //    }
                //}
                ////多径号
                //SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                //if (sweep_type == 1)
                //    SweepArrary[SweepLen + 4] = 0x01;
                //if (sweep_type == 2)
                //    SweepArrary[SweepLen + 4] = 0x02;
                //SweepLen += 5;

                //////(重启子帧ID=20)
                SweepArrary[SweepLen] = 20;
                SweepArrary[SweepLen + 1] = 1;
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
                                SweepArrary[SweepLen + 2] = Convert.ToByte(channel);
                            }
                        }
                    }
                }
                //多径号
                SweepArrary[SweepLen + 3] = Convert.ToByte(Multipath_flag1);
                SweepArrary[SweepLen + 4] = 1;
                SweepLen += 5;



                SweepArrary[4] = (byte)((SweepLen-6) & 0xFF);
                SweepArrary[5] = (byte)((SweepLen-6) >> 8 & 0xFF);
                SweepArrary[SweepLen] = 0xae;
                SweepArrary[SweepLen + 1] = 0x86;
                SweepLen += 2;

                UpSend(SweepArrary, SweepLen, 0);
                //清空SweepArrary数组          
                Array.Clear(SweepArrary, 0, SweepLen);
                SweepLen = 0;

                ////传扫频设置数据到setting
                //for (int i = 0; i < 3; i++)
                //{
                //    if (dSkinComboBox1.SelectedIndex == i)
                //        sweepsetting[Input_channel, Output_channel, Multipath_flag1, 1] = i;
                //}
                //sweepsetting[Input_channel, Output_channel, Multipath_flag1, 2] = Convert.ToDouble(textBox1.Text);
                //sweepsetting[Input_channel, Output_channel, Multipath_flag1, 3] = Convert.ToDouble(textBox2.Text);
                //sweepsetting[Input_channel, Output_channel, Multipath_flag1, 4] = Convert.ToDouble(textBox3.Text);
                //SweepArray(sweepsetting, Input_channel, Output_channel, Multipath_flag1);

               // this.Close();
            }
        }
    }
}
