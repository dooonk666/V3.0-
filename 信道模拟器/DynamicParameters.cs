using DSkin.Controls;
using DSkin.Forms;
using System;
using System.IO;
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
    public partial class DynamicParameters : Skin_VS_Dark
    {
        private const double freq = 35.79139413;
        public string script;
        public double[] time = new double[1000];

        private double Time = 0;         // ms
        private List<Tuple<double, byte[], int>> frames = new List<Tuple<double, byte[], int>>();
        private int FrameIndex = 0;
        //控制信号
        //public byte[] Dynamic_send = new byte[10000];
        //public byte[] DynamicArrary = new byte[10000];
        //public int Dynamic_len = 0;

        public DynamicParameters()
        {
            InitializeComponent();
            timer1 = new Timer();
            timer1.Interval = 100;
            timer1.Tick += Timer1_Tick;
        }

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int gen_freq_domin_filter(int type, float bandwidth, float gauss_sigma, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] int[] filter_coe_fixed);


        private void dSkinButton2_Click(object sender, EventArgs e)
        {
            string path = System.Environment.CurrentDirectory;
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Multiselect = true;
            fileDialog.Title = "请选择文件";
            fileDialog.InitialDirectory = path;                 //默认打开软件根目录
            fileDialog.Filter = "文本文件(*.txt)|*.txt";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = fileDialog.FileName;
                richTextBox1.Text = file;
            }
            //string file1 = richTextBox1.Text;
            /*            
            if (file1 != "")
            {
                string[] strArray = File.ReadAllLines(file1);
                char[][] arr = new char[strArray.Length][];              
                int j = 0;                
                for (int i = 0; i < strArray.Length; i++)
                {
                    arr[i] = strArray[i].ToCharArray();
                    if (arr[i][0] == '#')
                    {                       
                        time[j] = 0;
                        for (int k = 1; k < arr[i].Length; k++)
                        {                            
                            time[j] += (arr[i][k]-'0') * (Math.Pow(10, (arr[i].Length - k - 1)));                            
                        }
                        j++;                        
                    }
                }
            }
            else { MessageBox.Show("请选择文件"); }*/
        }

        private void dSkinButton1_Click(object sender, EventArgs e)
        {
            if (dSkinButton1.Text == "开始")
            {
                dSkinButton1.Text = "停止";
                string file1 = richTextBox1.Text;
                if (file1 != "")
                {
                    string[] strArray = File.ReadAllLines(file1);
                    //char[][] arr = new char[strArray.Length][];
                    int j = 0;
                    List<Tuple<double, List<string>>> operations = new List<Tuple<double, List<string>>>();
                    List<string> opera = null;


                    foreach (string line in strArray)
                    {
                        //arr[i] = strArray[i].ToCharArray();
                        if (line.StartsWith("#"))
                        {
                            char[] arr = line.ToCharArray();
                            time[j] = 0;
                            for (int k = 1; k < arr.Length; k++)
                            {
                                time[j] += (arr[k] - '0') * (Math.Pow(10, (arr.Length - k - 1)));
                            }
                            // 
                            opera = new List<string>();
                            operations.Add(new Tuple<double, List<string>>(time[j], opera));

                            j++;
                        }
                        else
                        {
                            if (opera == null)
                            {continue;}
                            opera.Add(line);
                        }
                    }
                    // 生成帧
                    frames.Clear();
                    foreach (var op in operations)
                    {
                        var frameData = EnFrame(op.Item2.ToArray());
                        frames.Add(new Tuple<double, byte[], int>(op.Item1, frameData.Item1, frameData.Item2));
                    }
                    Time = 0;
                    FrameIndex = 0;
                    timer1.Start();
                }
                else { MessageBox.Show("请选择文件"); }
            }
            else if (dSkinButton1.Text == "停止")
            {
                dSkinButton1.Text = "开始";
                timer1.Stop();
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            // 检查是否需要发送帧
            if (FrameIndex < frames.Count && frames[FrameIndex].Item1 <= Time)
            {
                var frame = frames[FrameIndex];
                UpSend(frame.Item2, frame.Item3, 0); // 发送帧
                FrameIndex++;
            }

            Time += timer1.Interval;     // ms

            if (FrameIndex >= frames.Count)
            {
                timer1.Stop();
                dSkinButton1.Text = "开始";
            }
        }
        private Tuple<byte[], int> EnFrame(string[] operations)
        {
            byte[] frame = new byte[10000];
            int Dynamic_len = 0;
           
            foreach (string operation in operations)
            {
                string[] parts = operation.Split(' ');
                int[] param = new int[3];
                for (int k = 1; k < 4; k++)
                {
                    param[k - 1] = int.Parse(parts[k]);
                }

                if (parts[0] == "path_en")   //多径信道使能（参数ID=2）
                {
                    int value = int.Parse(parts[4]);
                    frame[Dynamic_len] = 2;
                    frame[Dynamic_len + 1] = 1;

                    int channel = (param[0]-1) * 16 + (param[1]-1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);

                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    //frame[Dynamic_len + 3] = (byte)(param[2] - 1);
                    frame[Dynamic_len + 4] = Convert.ToByte(value);
                    Dynamic_len += 5;
                }
                else if (parts[0] == "path_delay")//多径相对时延（参数ID=3）
                {
                    double value_us = double.Parse(parts[4]);
                    frame[Dynamic_len] = 3;
                    frame[Dynamic_len + 1] = 2;

                    int channel = (param[0]-1) * 16 + (param[1]-1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);

                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    //short parmID3 = (short)((1000 * value_us) / 25 * 3);                    
                    double Multipath_delay = (value_us * 1000) / 25 * 3;
                    frame[Dynamic_len + 4] = (byte)((int)Multipath_delay & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)Multipath_delay >> 8) & 0xFF);

                    Dynamic_len += 6;

                }
                else if (parts[0] == "path_atten")//多径幅值衰减（参数ID=7）
                {
                    double value_pa = double.Parse(parts[4]);
                    frame[Dynamic_len] = 7;
                    frame[Dynamic_len + 1] = 2;

                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);

                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    double Amplitude_decay = (double)Math.Pow(10, value_pa / 10);
                    Amplitude_decay = 1 / Amplitude_decay;
                    Amplitude_decay = (double)Math.Sqrt(Amplitude_decay);
                    Amplitude_decay *= 32768;
                    frame[Dynamic_len + 4] = (byte)((int)Amplitude_decay & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)Amplitude_decay >> 8) & 0xFF);
                    Dynamic_len += 6;
                }

                else if (parts[0] == "path_fs")//多径频移ID=4
                {
                    double value_fs = double.Parse(parts[4]);
                    frame[Dynamic_len] = 4;
                    frame[Dynamic_len + 1] = 4;

                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }

                    double Multipath_frequency = value_fs * freq;
                    frame[Dynamic_len + 4] = (byte)((int)Multipath_frequency & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)Multipath_frequency >> 8) & 0xFF);
                    frame[Dynamic_len + 6] = (byte)(((int)Multipath_frequency >> 16) & 0xFF);
                    frame[Dynamic_len + 7] = (byte)(((int)Multipath_frequency >> 24) & 0xFF);
                    Dynamic_len += 8;
                }

                else if (parts[0] == "path_fs_sweep_mode")//扫频模式ID=19
                {
                    double value_fsm = double.Parse(parts[4]);
                    frame[Dynamic_len] = 19;
                    frame[Dynamic_len + 1] = 1;

                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    frame[Dynamic_len + 4] = Convert.ToByte(value_fsm);

                    Dynamic_len += 5;
                }

                else if (parts[0] == "path_fs_sweep_start")//多径扫频起点ID=23
                {
                    double value_fss = double.Parse(parts[4]);
                    frame[Dynamic_len] = 23;
                    frame[Dynamic_len + 1] = 4;

                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }

                    double SweepArrary = value_fss * freq;
                    frame[Dynamic_len + 4] = (byte)((int)SweepArrary & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)SweepArrary >> 8) & 0xFF);
                    frame[Dynamic_len + 6] = (byte)(((int)SweepArrary >> 16) & 0xFF);
                    frame[Dynamic_len + 7] = (byte)(((int)SweepArrary >> 24) & 0xFF);
                    Dynamic_len += 8;
                }

                else if (parts[0] == "path_fs_sweep_end")//多径扫频终点ID=17
                {
                    double value_fse = double.Parse(parts[4]);
                    frame[Dynamic_len] = 17;
                    frame[Dynamic_len + 1] = 4;

                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    double SweepEndpoint = value_fse * freq;
                    frame[Dynamic_len + 4] = (byte)((int)SweepEndpoint & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)SweepEndpoint >> 8) & 0xFF);
                    frame[Dynamic_len + 6] = (byte)(((int)SweepEndpoint >> 16) & 0xFF);
                    frame[Dynamic_len + 7] = (byte)(((int)SweepEndpoint >> 24) & 0xFF);
                    Dynamic_len += 8;
                }

                else if (parts[0] == "path_fs_sweep_v")//多径扫频速度ID=18
                {
                    double value_fsv = double.Parse(parts[4]);
                    frame[Dynamic_len] = 18;
                    frame[Dynamic_len + 1] = 2;

                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    double SweepSpeed = value_fsv * freq * Math.Pow(2, 15) / 1000000;
                    frame[Dynamic_len + 4] = (byte)((int)SweepSpeed & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)SweepSpeed >> 8) & 0xFF);
                    Dynamic_len += 6;

                }

                else if (parts[0] == "path_fs_sweep_restart")//扫频重启ID=20
                {
                    double value_fsr = double.Parse(parts[4]);
                    frame[Dynamic_len] = 20;
                    frame[Dynamic_len + 1] = 1;
                    int channel = (param[0] - 1) * 16 + (param[1] - 1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    frame[Dynamic_len + 4] = Convert.ToByte(value_fsr);
                    Dynamic_len += 5;
                }

                else if (parts[0] == "awgn_en")//白噪声使能ID=8
                {
                    double value_ae = double.Parse(parts[4]);
                    frame[Dynamic_len] = 8;
                    frame[Dynamic_len + 1] = 1;
                    int channel = param[1] - 1;
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);//只有输出端
                    frame[Dynamic_len + 3] = 0x0;//无补充信息
                    frame[Dynamic_len + 4] = Convert.ToByte(value_ae);
                    Dynamic_len += 5;
                }

                else if(parts[0] == "awgn_psd")//噪声功率ID=9
                {
                    double value_ap = double.Parse(parts[4]);
                    frame[Dynamic_len] = 9;
                    frame[Dynamic_len + 1] = 2;
                    int channel = param[1]-1;
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);//只有输出端
                    frame[Dynamic_len + 3] = 0x0;//无补充信息
                    double NoisePower = (double)(value_ap + 80.7918) / 10;
                    NoisePower = (double)Math.Pow(10, NoisePower);
                    NoisePower = NoisePower*2147352578/132000;
                    NoisePower = Math.Sqrt(NoisePower);
                    NoisePower *= 4096;
                    frame[Dynamic_len + 4] = (byte)((int)NoisePower & 0xFF);
                    frame[Dynamic_len + 5] = (byte)((int)NoisePower >> 8 & 0xFF);
                    Dynamic_len += 6;
                }

                //else if (parts[0] == "port_out_en")//输出使能ID=10
                //{
                //    double value_poe = double.Parse(parts[4]);
                //    frame[Dynamic_len] = 10;
                //    frame[Dynamic_len + 1] = 1;
                //    int channel = param[1] - 1;
                //    frame[Dynamic_len + 2] = Convert.ToByte(channel);//只有输出端
                //    frame[Dynamic_len + 3] = 0x0;//无补充信息
                //    frame[Dynamic_len + 4] = Convert.ToByte(value_poe);
                //    Dynamic_len += 5;
                //}

                else if(parts[0] == "port_out_atten")//输出衰减ID=11
                {
                    double value_poa = double.Parse(parts[4]);
                    frame[Dynamic_len] = 11;
                    frame[Dynamic_len + 1] = 1;
                    int channel = param[1] - 1;
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);//只有输出端
                    frame[Dynamic_len + 3] = 0x0;//无补充信息
                    if (value_poa == 0) frame[Dynamic_len + 4] = 0x0;
                    else if (value_poa == 6) frame[Dynamic_len + 4] = 0x1;
                    else if (value_poa == 12) frame[Dynamic_len + 4] = 0x2;
                    else if (value_poa == 18) frame[Dynamic_len + 4] = 0x3;
                    else if (value_poa == 24) frame[Dynamic_len + 4] = 0x4;
                    else if (value_poa == 30) frame[Dynamic_len + 4] = 0x5;
                    Dynamic_len += 5;
                }

                else if (parts[0] == "input_delay")//输入时延ID=12
                {
                    double value_ind = double.Parse(parts[4]);
                    frame[Dynamic_len] = 12;
                    frame[Dynamic_len + 1] = 4;
                    int channel = (param[0] - 1)*16;
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);//只有输入端
                    frame[Dynamic_len + 3] = 0x0;//无补充信息
                    double pathdelay = value_ind * 120;
                    frame[Dynamic_len + 4] = (byte)((int)pathdelay & 0xFF);
                    frame[Dynamic_len + 5] = (byte)(((int)pathdelay >> 8) & 0xFF);
                    frame[Dynamic_len + 6] = (byte)(((int)pathdelay >> 16) & 0xFF);
                    frame[Dynamic_len + 7] = (byte)(((int)pathdelay >> 24) & 0xFF);
                    Dynamic_len += 8;
                }

                else if (parts[0] == "param_rst") //参数复位ID=13
                {
                    double value_pr = double.Parse(parts[4]);
                    frame[Dynamic_len] = 13;
                    frame[Dynamic_len + 1] = 1;
                    frame[Dynamic_len + 2] = 0X0;
                    frame[Dynamic_len + 3] = 0x0;
                    frame[Dynamic_len + 4] = Convert.ToByte(value_pr);
                    Dynamic_len += 5;
                }

                else if (parts[0] == "rayleigh_config")//瑞利衰落参数(ID=6)
                {
                    int value0 = int.Parse(parts[4]);
                    int value1 = int.Parse(parts[5]);
                    double value2 = double.Parse(parts[6]);
                    /*
                     //多径瑞利衰落使能（ID=5）
                    frame[Dynamic_len] = 5;
                    frame[Dynamic_len + 1] = 1;
                    int channel = param[0] * 16 + param[1];
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    frame[Dynamic_len + 4] = Convert.ToByte(value0);
                    Dynamic_len += 5;
                     
                     */
                    int type = value0 - 1;
                    float bandwidth;
                    float gauss_sigma;
                    int[] filter_coe_fixed = new int[512];
                    //int Multipath_flag;

                    bandwidth = value1 / (float)937.5;
                    gauss_sigma = (float)value2;

                    gen_freq_domin_filter(type, bandwidth, gauss_sigma, filter_coe_fixed);
                    //filter_coe_fixed[512] = Multipath_flag;

                    //多径瑞利衰落频域滤波系数（ID=6）
                    frame[Dynamic_len] = 6;
                    frame[Dynamic_len + 1] = 0;
                    int channel = (param[0]-1) * 16 + (param[1]-1);
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    //多径号
                    if (param[2] == 1)
                    {
                        frame[Dynamic_len + 3] = 0x0;
                    }
                    else if (param[2] == 2)
                    {
                        frame[Dynamic_len + 3] = 0x1;
                    }
                    else if (param[2] == 3)
                    {
                        frame[Dynamic_len + 3] = 0x2;
                    }
                    else if (param[2] == 4)
                    {
                        frame[Dynamic_len + 3] = 0x3;
                    }
                    //参数
                    for (int i = 0; i < 512; i++)
                    {
                        frame[Dynamic_len + 4 + 2 * i] = (byte)(filter_coe_fixed[i] & 0xFF);
                        frame[Dynamic_len + 4 + 2 * i + 1] = (byte)(filter_coe_fixed[i] >> 8 & 0xFF);
                    }
                    Dynamic_len += 1028;

                }
                else if (parts[0] == "port_out_en")//输出端使能(ID=10)
                {
                    int value = int.Parse(parts[4]);
                    frame[Dynamic_len] = 10;
                    frame[Dynamic_len + 1] = 1;
                    int channel =  param[1] - 1;
                    frame[Dynamic_len + 2] = Convert.ToByte(channel);
                    frame[Dynamic_len + 3] = 0;
                    frame[Dynamic_len + 4] = Convert.ToByte(value);
                    Dynamic_len += 5;
                }
            }
            //组帧
            byte[] DynamicArrary = new byte[Dynamic_len + 8];
            DynamicArrary[0] = 0xfd;
            DynamicArrary[1] = 0xb1;
            DynamicArrary[2] = 0x85;
            DynamicArrary[3] = 0x40;

            DynamicArrary[4] = (byte)(Dynamic_len & 0xFF);
            DynamicArrary[5] = (byte)(Dynamic_len >> 8 & 0xFF);

            Array.Copy(frame, 0, DynamicArrary, 6, Dynamic_len);

            DynamicArrary[Dynamic_len + 6] = 0xae;
            DynamicArrary[Dynamic_len + 7] = 0x86;

            int frameLength = Dynamic_len + 8;

            /*
                //组帧发送
                DynamicArrary[0] = 0xfd;
                DynamicArrary[1] = 0xb1;
                DynamicArrary[2] = 0x85;
                DynamicArrary[3] = 0x40;

                DynamicArrary[4] = (byte)(Dynamic_len & 0xFF);
                DynamicArrary[5] = (byte)(Dynamic_len >> 8 & 0xFF);

                Array.Copy(Dynamic_send, 0, DynamicArrary, 6, Dynamic_len);

                DynamicArrary[Dynamic_len + 6] = 0xae;
                DynamicArrary[Dynamic_len + 7] = 0x86;

                //UpSend(Dynamic_send, Dynamic_len, 0);

            */
            return new Tuple<byte[], int>(DynamicArrary, frameLength);
        }
    }

}