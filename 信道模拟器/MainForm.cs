using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace 信道模拟器
{
   
    public partial class MainForm : Form
    {
        private Setting setting;
        //板卡传信息到上位机委托
        private delegate void GetData(IntPtr buf, uint len, int nReciever);
        private GetData getData = null;

        //控制信号
        public  byte[] send = new byte[5000];
        public int sendLen = 0;

        //public byte[] settingSend = new byte[5000];
        //public int settingLen ;

        public double k;

        //接收无噪声输出功率
        public double[] outputpowernonoise = new double[8];

        //接收数据
        private byte[] byDst = null;

        //射频发送间隔
        public int waittime = 300;

        public string rootPath;
        public string path3000M;
        public string path300M;
        public float[] RF_1_A_in = new float[128];
        public float[] RF_1_A_out_sim = new float[128];
        public float[] RF_2_A_in = new float[128];
        public float[] RF_2_A_out_sim = new float[128];
        public float[] RF_3_A_in = new float[128];
        public float[] RF_3_A_out_sim = new float[128];
        public float[] RF_4_A_in = new float[128];
        public float[] RF_4_A_out_sim = new float[128];
        public float[] RF_5_A_in = new float[128];
        public float[] RF_5_A_out_sim = new float[128];
        public float[] RF_6_A_in = new float[128];
        public float[] RF_6_A_out_sim = new float[128];
        public float[] RF_7_A_in = new float[128];
        public float[] RF_7_A_out_sim = new float[128];
        public float[] RF_8_A_in = new float[128];
        public float[] RF_8_A_out_sim = new float[128];
        public float[] RF_1_A_in_2 = new float[128];
        public float[] RF_1_A_out_sim_2 = new float[128];
        public float[] RF_2_A_in_2 = new float[128];
        public float[] RF_2_A_out_sim_2 = new float[128];
        public float[] RF_3_A_in_2 = new float[128];
        public float[] RF_3_A_out_sim_2 = new float[128];
        public float[] RF_4_A_in_2 = new float[128];
        public float[] RF_4_A_out_sim_2 = new float[128];
        public float[] RF_5_A_in_2 = new float[128];
        public float[] RF_5_A_out_sim_2 = new float[128];
        public float[] RF_6_A_in_2 = new float[128];
        public float[] RF_6_A_out_sim_2 = new float[128];
        public float[] RF_7_A_in_2 = new float[128];
        public float[] RF_7_A_out_sim_2 = new float[128];
        public float[] RF_8_A_in_2 = new float[128];
        public float[] RF_8_A_out_sim_2 = new float[128];

        //拓扑链接画布
        Bitmap a;
        Bitmap b;
        Bitmap c;
        Bitmap d;

        public MainForm()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
            getData = new GetData(updateFeed);  //传参数过来


            a = new Bitmap(pictureBox3.Width, pictureBox3.Height);//新建图像画布
            c = new Bitmap(pictureBox2.Width, pictureBox2.Height);//新建图像画布


            //this.DoubleBuffered = true;//设置本窗体
            //SetStyle(ControlStyles.UserPaint, true);
            //SetStyle(ControlStyles.AllPaintingInWmPaint, true); // 禁止擦除背景.
            //SetStyle(ControlStyles.DoubleBuffer, true); // 双缓冲
        }


    /// <summary>
    /// 引用DLL
    /// </summary>
    /// <param name="gCommand"></param>
    /// <param name="gCommandIQ"></param>
    /// <param name="strIP"></param>
    /// <param name="nPort"></param>
    /// <returns></returns>
        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int StartResolve(GetData gCommand, string strIP, int serverPort, int clientPort);
        
        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int CleanMemory(int index);

        //[DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        //private static extern int UpDataSend(string command, int index);

        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len,int index);


        ///网络连接
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        public void Trans(string ip, string serverPort, string clientPort)
        {
            int nRet;
            nRet = StartResolve(getData,ip, int.Parse(serverPort), int.Parse(clientPort));
            Console.WriteLine("nRet = " + nRet.ToString());
            if (nRet == 0)
            {
                MessageBox.Show(DateTime.Now.ToLongTimeString().ToString() + "  网络连接完成");
                ///ShowLog("网络连接完成");
                Console.WriteLine("---------------------网络连接完成-----------------------");
            }
            else if (nRet == -1)
            {
                MessageBox.Show(DateTime.Now.ToLongTimeString().ToString() + "  初始化失败");
                ///ShowLog("初始化失败！");
                Console.WriteLine("---------------------初始化失败-----------------------");
            }
            else
            {
                MessageBox.Show(DateTime.Now.ToLongTimeString().ToString() + "  连接失败");
                ///ShowLog("连接失败！");
                Console.WriteLine("---------------------连接失败-----------------------");
            }
        }

        void CloseServer(int index)   //断开端口连接
        {
            CleanMemory(index);
        }



        //Bitmap a = new Bitmap(pictureBox3.Width, pictureBox3.Height);//新建图像画布
        //画线//画线//画线//画线

        private void DrawNarrowArrowsLine3(float penWidth, int a1, int a2, int a3, int a4)//pictureBox3左上角为坐标原点
        {
            Pen pen_white = new Pen(Brushes.White, penWidth);
            //Pen pen_white = new Pen(Color.FromArgb(0,0,0), penWidth);
            //Brush brush_black = new SolidBrush(Color.FromArgb(45,45,45));
            Point n1 = new Point(a1, a2);//.链路1
            Point n2 = new Point(a3, a4);
            AdjustableArrowCap arrow = new AdjustableArrowCap(3, 3);
            //pen_white.CustomStartCap = arrow;
            pen_white.CustomEndCap = arrow;
            pictureBox3.Image = a;//图像框的图像为上述绘图生成的图像
            Graphics g1 = Graphics.FromImage(a);//图像画布添加绘图
            g1.DrawLine(pen_white, n1, n2);
            g1.Dispose();
        }


        private void DrawNarrowArrowsLine1(float penWidth, int a)//pictureBox1左上角为坐标原点
        {
            b = new Bitmap(pictureBox1.Width, pictureBox1.Height);//新建图像画布
            Pen pen_white = new Pen(Brushes.White, penWidth);
            //Pen pen_red = new Pen(Color.FromArgb(45,45,48), penWidth);
            //Brush brush_black = new SolidBrush(Color.White);
            AdjustableArrowCap arrow = new AdjustableArrowCap(3, 3);
            //pen_white.CustomStartCap = arrow;
            pen_white.CustomEndCap = arrow;
            pictureBox1.Image = b;//图像框的图像为上述绘图生成的图像
            Graphics g1 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g2 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g3 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g4 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g5 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g6 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g7 = Graphics.FromImage(b);//图像画布添加绘图
            Graphics g8 = Graphics.FromImage(b);//图像画布添加绘图
            if (a == 0)
            {
                Point n1_1 = new Point(30, 6);//.链路1
                Point n1_2 = new Point(100,6);
                g1.DrawLine(pen_white, n1_1, n1_2);
                g1.Dispose();
                Point n2_1 = new Point(30, 36);//.链路2
                Point n2_2 = new Point(100, 36);
                g2.DrawLine(pen_white, n2_1, n2_2);
                g2.Dispose();
                Point n3_1 = new Point(30, 66);//.链路3
                Point n3_2 = new Point(100, 66);
                g3.DrawLine(pen_white, n3_1, n3_2);
                g3.Dispose();
                Point n4_1 = new Point(30, 96);//.链路4
                Point n4_2 = new Point(100, 96);
                g4.DrawLine(pen_white, n4_1, n4_2);
                g4.Dispose();
                Point n5_1 = new Point(30, 126);//.链路5
                Point n5_2 = new Point(100, 126);
                g5.DrawLine(pen_white, n5_1, n5_2);
                g5.Dispose();
                Point n6_1 = new Point(30, 156);//.链路6
                Point n6_2 = new Point(100, 156);
                g6.DrawLine(pen_white, n6_1, n6_2);
                g6.Dispose();
                Point n7_1 = new Point(30, 186);//.链路7
                Point n7_2 = new Point(100, 186);
                g7.DrawLine(pen_white, n7_1, n7_2);
                g7.Dispose();
                Point n8_1 = new Point(30, 216);//.链路8
                Point n8_2 = new Point(100, 216);
                g8.DrawLine(pen_white, n8_1, n8_2);
                g8.Dispose();
            }
            else if(a == 1)
            {
                Point n1_1 = new Point(30, 6);//.链路1
                Point n1_2 = new Point(100, 6);
                g1.DrawLine(pen_white, n1_1, n1_2);
                g1.Dispose();
                Point n2_1 = new Point(30, 6);//.链路1
                Point n2_2 = new Point(100, 36);
                g2.DrawLine(pen_white, n2_1, n2_2);
                g2.Dispose();
                Point n3_1 = new Point(30, 66);//.链路1
                Point n3_2 = new Point(100, 66);
                g3.DrawLine(pen_white, n3_1, n3_2);
                g3.Dispose();
                Point n4_1 = new Point(30, 66);//.链路1
                Point n4_2 = new Point(100, 96);
                g4.DrawLine(pen_white, n4_1, n4_2);
                g4.Dispose();
                Point n5_1 = new Point(30, 126);//.链路1
                Point n5_2 = new Point(100, 126);
                g5.DrawLine(pen_white, n5_1, n5_2);
                g5.Dispose();
                Point n6_1 = new Point(30, 126);//.链路1
                Point n6_2 = new Point(100, 156);
                g6.DrawLine(pen_white, n6_1, n6_2);
                g6.Dispose();
                Point n7_1 = new Point(30, 186);//.链路1
                Point n7_2 = new Point(100, 186);
                g7.DrawLine(pen_white, n7_1, n7_2);
                g7.Dispose();
                Point n8_1 = new Point(30, 186);//.链路1
                Point n8_2 = new Point(100, 216);
                g8.DrawLine(pen_white, n8_1, n8_2);
                g8.Dispose();
            }
            else if (a == 2)
            {
                Point n1_1 = new Point(30, 6);//.链路1
                Point n1_2 = new Point(100, 6);
                g1.DrawLine(pen_white, n1_1, n1_2);
                g1.Dispose();
                Point n2_1 = new Point(30, 6);//.链路1
                Point n2_2 = new Point(100, 36);
                g2.DrawLine(pen_white, n2_1, n2_2);
                g2.Dispose();
                Point n3_1 = new Point(30, 6);//.链路1
                Point n3_2 = new Point(100, 66);
                g3.DrawLine(pen_white, n3_1, n3_2);
                g3.Dispose();
                Point n4_1 = new Point(30, 6);//.链路1
                Point n4_2 = new Point(100, 96);
                g4.DrawLine(pen_white, n4_1, n4_2);
                g4.Dispose();
                Point n5_1 = new Point(30, 126);//.链路1
                Point n5_2 = new Point(100, 126);
                g5.DrawLine(pen_white, n5_1, n5_2);
                g5.Dispose();
                Point n6_1 = new Point(30, 126);//.链路1
                Point n6_2 = new Point(100, 156);
                g6.DrawLine(pen_white, n6_1, n6_2);
                g6.Dispose();
                Point n7_1 = new Point(30, 126);//.链路1
                Point n7_2 = new Point(100, 186);
                g7.DrawLine(pen_white, n7_1, n7_2);
                g7.Dispose();
                Point n8_1 = new Point(30, 126);//.链路1
                Point n8_2 = new Point(100, 216);
                g8.DrawLine(pen_white, n8_1, n8_2);
                g8.Dispose();
            }
            else if (a == 3)
            {
                Point n1_1 = new Point(30, 6);//.链路1
                Point n1_2 = new Point(100, 6);
                g1.DrawLine(pen_white, n1_1, n1_2);
                g1.Dispose();
                Point n2_1 = new Point(30, 6);//.链路1
                Point n2_2 = new Point(100, 36);
                g2.DrawLine(pen_white, n2_1, n2_2);
                g2.Dispose();
                Point n3_1 = new Point(30, 6);//.链路1
                Point n3_2 = new Point(100, 66);
                g3.DrawLine(pen_white, n3_1, n3_2);
                g3.Dispose();
                Point n4_1 = new Point(30, 6);//.链路1
                Point n4_2 = new Point(100, 96);
                g4.DrawLine(pen_white, n4_1, n4_2);
                g4.Dispose();
                Point n5_1 = new Point(30, 6);//.链路1
                Point n5_2 = new Point(100, 126);
                g5.DrawLine(pen_white, n5_1, n5_2);
                g5.Dispose();
                Point n6_1 = new Point(30, 6);//.链路1
                Point n6_2 = new Point(100, 156);
                g6.DrawLine(pen_white, n6_1, n6_2);
                g6.Dispose();
                Point n7_1 = new Point(30, 6);//.链路1
                Point n7_2 = new Point(100, 186);
                g7.DrawLine(pen_white, n7_1, n7_2);
                g7.Dispose();
                Point n8_1 = new Point(30, 6);//.链路1
                Point n8_2 = new Point(100, 216);
                g8.DrawLine(pen_white, n8_1, n8_2);
                g8.Dispose();
            }
        }

        //旧版
        //private void DrawNarrowArrowsLine2(float penWidth, int a1, int a2, bool b)//pictureBox2左上角为坐标原点
        //{
        //    Pen pen_white = new Pen(Brushes.Black, penWidth);
        //    Pen pen_black = new Pen(Brushes.White, penWidth);
        //    //AdjustableArrowCap arrow = new AdjustableArrowCap(3, 3);
        //    //pen_white.CustomEndCap = arrow;
        //    //pen_black.CustomEndCap = arrow;
        //    pictureBox2.Image = c;//图像框的图像为上述绘图生成的图像
        //    Graphics g1 = Graphics.FromImage(c);//图像画布添加绘图
        //    for (int i = 1; i <= 8; i++)
        //    {
        //        for (int j = 1; j <= 8; j++)
        //        {
        //            if (i == a1 && j == a2)
        //            {
        //                Point n1 = new Point(20,6+30*(a1-1));//.链路
        //                Point n2 = new Point(120,6+30*(a2-1));
        //                if(b==true)
        //                   g1.DrawLine(pen_white, n1, n2);
        //                if(b==false)
        //                   g1.DrawLine(pen_black, n1, n2);
        //                g1.Dispose();
        //            }
        //        }
        //    }
        //}

        private void DrawNarrowArrowsLine2(float penWidth, bool[,] a)//pictureBox2左上角为坐标原点
        {
            c = new Bitmap(pictureBox2.Width, pictureBox2.Height);//新建图像画布
            Pen pen_white = new Pen(Brushes.White, penWidth);
            //Pen pen_black = new Pen(Brushes.Black, penWidth);
            //Pen pen_black = new Pen(Color.FromArgb(45, 45, 48), penWidth);
            //箭头
            AdjustableArrowCap arrow = new AdjustableArrowCap(3, 3);
            pen_white.CustomEndCap = arrow;
            //pen_black.CustomEndCap = arrow;
            //虚线
            //pen_white.DashPattern = new float[] { 5f, 15f };
            pictureBox2.Image = c;//图像框的图像为上述绘图生成的图像
            Graphics g1 = Graphics.FromImage(c);//图像画布添加绘图
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (a[i, j])
                    {
                        Point n1 = new Point(20, 6 + 30 * i);//.链路
                        Point n2 = new Point(120, 6 + 30 * j);
                        g1.DrawLine(pen_white, n1, n2);
                        //g1.Dispose();
                    }
                }
            }
        }

        private void DrawNarrowArrowsLine4(float penWidth, bool[] a)//pictureBox2左上角为坐标原点
        {
            d = new Bitmap(pictureBox2.Width, pictureBox2.Height);//新建图像画布
            Pen pen_white = new Pen(Brushes.White, penWidth);
            //箭头
            AdjustableArrowCap arrow = new AdjustableArrowCap(3, 3);
            pen_white.CustomEndCap = arrow;
            pictureBox2.Image = d;//图像框的图像为上述绘图生成的图像
            Graphics g1 = Graphics.FromImage(d);//图像画布添加绘图
            for (int i = 0; i < 8; i++)
            {
                for (int j = 8; j < 16; j++)
                {
                    if (a[i] && a[j] && i != (j-8))
                    {
                        Point n1 = new Point(20, 6 + 30 * i);//.链路
                        Point n2 = new Point(120, 6 + 30 * (j - 8));
                        g1.DrawLine(pen_white, n1, n2);
                        //g1.Dispose();
                    }
                }
            }
        }




        //加载combobox下拉栏
        private void MainForm_Load(object sender, EventArgs e)
        {
            tableLayoutPanel8.Visible = false;
            tableLayoutPanel9.Visible = false;
            dSkinButton12.Visible = false;
            //LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox2, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox3, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox4, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox5, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox6, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox7, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox8, ListSource1());
            //textBox1.Text = "0"; textBox2.Text = "0"; textBox3.Text = "0"; textBox4.Text = "0";
            //textBox5.Text = "0"; textBox6.Text = "0"; textBox7.Text = "0"; textBox8.Text = "0";
            DrawNarrowArrowsLine3(1,0,8,105,8); 
            DrawNarrowArrowsLine3(1, 0, 38, 105, 38);
            DrawNarrowArrowsLine3(1, 0, 68, 105, 68);
            DrawNarrowArrowsLine3(1, 0, 98, 105, 98);
            DrawNarrowArrowsLine3(1, 0, 128, 105, 128);
            DrawNarrowArrowsLine3(1, 0, 158, 105, 158);
            DrawNarrowArrowsLine3(1, 0, 188, 105, 188);
            DrawNarrowArrowsLine3(1, 0, 218, 105, 218);

            DrawNarrowArrowsLine1(1, 0);

            rootPath = Directory.GetCurrentDirectory();
            path3000M = rootPath + "\\射频衰减标定3000M.txt";
            path300M = rootPath + "\\射频衰减标定300M.txt";
            try
            {
                string[] strArray = File.ReadAllLines(path3000M);
                string[] parts1 = strArray[1].Split(' ');
                string[] parts2 = strArray[3].Split(' ');
                string[] parts3 = strArray[5].Split(' ');
                string[] parts4 = strArray[7].Split(' ');
                string[] parts5 = strArray[9].Split(' ');
                string[] parts6 = strArray[11].Split(' ');
                string[] parts7 = strArray[13].Split(' ');
                string[] parts8 = strArray[15].Split(' ');
                string[] parts9 = strArray[17].Split(' ');
                string[] parts10 = strArray[19].Split(' ');
                string[] parts11 = strArray[21].Split(' ');
                string[] parts12 = strArray[23].Split(' ');
                string[] parts13 = strArray[25].Split(' ');
                string[] parts14 = strArray[27].Split(' ');
                string[] parts15 = strArray[29].Split(' ');
                string[] parts16 = strArray[31].Split(' ');

                RF_1_A_in = ConvertStringArrayToFloatArray(parts1);
                RF_1_A_out_sim= ConvertStringArrayToFloatArray(parts2);
                RF_2_A_in = ConvertStringArrayToFloatArray(parts3);
                RF_2_A_out_sim = ConvertStringArrayToFloatArray(parts4);
                RF_3_A_in = ConvertStringArrayToFloatArray(parts5);
                RF_3_A_out_sim = ConvertStringArrayToFloatArray(parts6);
                RF_4_A_in = ConvertStringArrayToFloatArray(parts7);
                RF_4_A_out_sim = ConvertStringArrayToFloatArray(parts8);
                RF_5_A_in = ConvertStringArrayToFloatArray(parts9);
                RF_5_A_out_sim = ConvertStringArrayToFloatArray(parts10);
                RF_6_A_in = ConvertStringArrayToFloatArray(parts11);
                RF_6_A_out_sim = ConvertStringArrayToFloatArray(parts12);
                RF_7_A_in = ConvertStringArrayToFloatArray(parts13);
                RF_7_A_out_sim = ConvertStringArrayToFloatArray(parts14);
                RF_8_A_in = ConvertStringArrayToFloatArray(parts15);
                RF_8_A_out_sim = ConvertStringArrayToFloatArray(parts16);

                string[] strArray_2 = File.ReadAllLines(path300M);
                string[] parts1_2 = strArray_2[1].Split(' ');
                string[] parts2_2 = strArray_2[3].Split(' ');
                string[] parts3_2 = strArray_2[5].Split(' ');
                string[] parts4_2 = strArray_2[7].Split(' ');
                string[] parts5_2 = strArray_2[9].Split(' ');
                string[] parts6_2 = strArray_2[11].Split(' ');
                string[] parts7_2 = strArray_2[13].Split(' ');
                string[] parts8_2 = strArray_2[15].Split(' ');
                string[] parts9_2 = strArray_2[17].Split(' ');
                string[] parts10_2 = strArray_2[19].Split(' ');
                string[] parts11_2 = strArray_2[21].Split(' ');
                string[] parts12_2 = strArray_2[23].Split(' ');
                string[] parts13_2 = strArray_2[25].Split(' ');
                string[] parts14_2 = strArray_2[27].Split(' ');
                string[] parts15_2 = strArray_2[29].Split(' ');
                string[] parts16_2 = strArray_2[31].Split(' ');

                RF_1_A_in_2 = ConvertStringArrayToFloatArray(parts1_2);
                RF_1_A_out_sim_2 = ConvertStringArrayToFloatArray(parts2_2);
                RF_2_A_in_2 = ConvertStringArrayToFloatArray(parts3_2);
                RF_2_A_out_sim_2 = ConvertStringArrayToFloatArray(parts4_2);
                RF_3_A_in_2 = ConvertStringArrayToFloatArray(parts5_2);
                RF_3_A_out_sim_2 = ConvertStringArrayToFloatArray(parts6_2);
                RF_4_A_in_2 = ConvertStringArrayToFloatArray(parts7_2);
                RF_4_A_out_sim_2 = ConvertStringArrayToFloatArray(parts8_2);
                RF_5_A_in_2 = ConvertStringArrayToFloatArray(parts9_2);
                RF_5_A_out_sim_2 = ConvertStringArrayToFloatArray(parts10_2);
                RF_6_A_in_2 = ConvertStringArrayToFloatArray(parts11_2);
                RF_6_A_out_sim_2 = ConvertStringArrayToFloatArray(parts12_2);
                RF_7_A_in_2 = ConvertStringArrayToFloatArray(parts13_2);
                RF_7_A_out_sim_2 = ConvertStringArrayToFloatArray(parts14_2);
                RF_8_A_in_2 = ConvertStringArrayToFloatArray(parts15_2);
                RF_8_A_out_sim_2 = ConvertStringArrayToFloatArray(parts16_2);
            }
            catch { }
        }

        public static float[] ConvertStringArrayToFloatArray(string[] stringArray)
        {
            // 创建与字符串数组相同长度的浮点数组
            float[] floatArray = new float[stringArray.Length];

            for (int i = 0; i < stringArray.Length; i++)
            {
                try
                {
                    // 将字符串转换为浮点数
                    floatArray[i] = float.Parse(stringArray[i]);
                }
                catch (FormatException)
                {
                    // 如果转换失败，则将浮点数设置为 NaN（Not a Number）
                    floatArray[i] = float.NaN;
                    Console.WriteLine($"Unable to convert '{stringArray[i]}' to float. Setting value to NaN.");
                }
            }

            return floatArray;
        }

        private List<String> ListSource1()
        {
            List<String> list = new List<String>();
            for (int i = 0; i <= 5; i++)
            {
                int j = i * 6;
                list.Add(j.ToString());
            }
            return list;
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



        /// <summary>
        /// 加载DskinComboBox的数据源
        /// </summary>
        /// <param name="comboBox"></param>
        /// <param name="list"></param>
        private void LoadComboBox(System.Windows.Forms.ComboBox comboBox, List<String> list)
        {
            comboBox.DataSource = list;
            comboBox.SelectedIndex = 0;
        }

        //表边框，单元格边框
        private void tableLayoutPanel1_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {

        }
        private void tableLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }


        private void dSkinButton1_Click(object sender, EventArgs e)
        {
            Connection connection = new Connection();
            connection.TransfEvent += Trans;
            connection.CloseEvent += CloseServer;
            connection.Show();
        }

        private void dSkinButton2_Click(object sender, EventArgs e)
        {
            //setting窗体只能打开一个
            //Form test = Application.OpenForms["Setting"];  //查找是否打开过about窗体 
            //if ((test == null) || (test.IsDisposed)) //如果没有打开过
            //{
            //    Setting setting = new Setting();
            //    setting.paintdelegate = DrawNarrowArrowsLine2;
            //    setting.paintdelegate1 = DrawNarrowArrowsLine4;
            //    setting.Show();  //打开子窗体出来
            //}
            //else
            //{
            //    test.Activate(); //如果已经打开过就让其获得焦点  
            //    test.WindowState = FormWindowState.Normal;//使Form恢复正常窗体大小
            //}

            if(setting==null||setting.IsDisposed)
            {
                setting = new Setting();
                setting.paintdelegate = DrawNarrowArrowsLine2;
                setting.paintdelegate1 = DrawNarrowArrowsLine4;
                setting.Show();  //打开子窗体出来
            }
            else
            {
                setting.Activate(); //如果已经打开过就让其获得焦点  
                setting.WindowState = FormWindowState.Normal;//使Form恢复正常窗体大小
            }
            //Setting setting = new Setting();
            //setting.paintdelegate = DrawNarrowArrowsLine2;
            //setting.paintdelegate1 = DrawNarrowArrowsLine4;
            ////setting.ChangeArray += Change_Array;
            //setting.Show();
            ////Array.Copy(settingSend, 0, send, sendLen+6, settingLen);
            ////sendLen += settingLen;
        }

        //setting中数组传入主窗体
        //public void Change_Array(byte[] setting_send, int setting_len)
        //{
        //    settingSend = setting_send;
        //    settingLen = setting_len;
        //}


        //处理接收的板卡数据
        public void updateFeed(IntPtr Backbuf, uint len, int nReceiver)
        {
            try
            {
                byDst = new byte[len];
                Marshal.Copy(Backbuf, byDst, 0, (int)len); //把完整一帧的全部数据copy到byDst里
                Console.WriteLine(len);
                //ADC超限

                //输入电平
                double[] inputlevel = new double[8];
                for (int i = 1; i <16 ; i+=2) 
                {
                inputlevel[(i-1)/2] = byDst[i] + byDst[i+1] * 16 * 16;
                }
                inputlevel[0] = inputlevel[0] /2048;
                Input_level1.Text = inputlevel[0].ToString("P0");
                inputlevel[1] = inputlevel[1] / 2048;
                Input_level2.Text = inputlevel[1].ToString("P0");
                inputlevel[2] = inputlevel[2] / 2048;
                Input_level3.Text = inputlevel[2].ToString("P0");
                inputlevel[3] = inputlevel[3] / 2048;
                Input_level4.Text = inputlevel[3].ToString("P0");
                inputlevel[4] = inputlevel[4] / 2048;
                Input_level5.Text = inputlevel[4].ToString("P0");
                inputlevel[5] = inputlevel[5] / 2048;
                Input_level6.Text = inputlevel[5].ToString("P0");
                inputlevel[6] = inputlevel[6] / 2048;
                Input_level7.Text = inputlevel[6].ToString("P0");
                inputlevel[7] = inputlevel[7] / 2048;
                Input_level8.Text = inputlevel[7].ToString("P0");

                //输入功率
                double[] inputpower = new double[8];
                for (int i = 17; i < 46; i += 4)
                {
                    inputpower[(i - 17) / 4] = byDst[i] + byDst[i + 1] * 256 + byDst[i + 2] * 256 * 256 + byDst[i + 3] * 256 * 256 * 256;
                }
                inputpower[0] = 10 * Math.Log10(inputpower[0] / 8388608);
                Input_power1.Text = inputpower[0].ToString("f2");
                inputpower[1] = 10 * Math.Log10(inputpower[1] / 8388608);
                Input_power2.Text = inputpower[1].ToString("f2");
                inputpower[2] = 10 * Math.Log10(inputpower[2] / 8388608);
                Input_power3.Text = inputpower[2].ToString("f2");
                inputpower[3] = 10 * Math.Log10(inputpower[3] / 8388608);
                Input_power4.Text = inputpower[3].ToString("f2");
                inputpower[4] = + 10 * Math.Log10(inputpower[4] / 8388608);
                Input_power5.Text = inputpower[4].ToString("f2");
                inputpower[5] = + 10 * Math.Log10(inputpower[5] / 8388608);
                Input_power6.Text = inputpower[5].ToString("f2");
                inputpower[6] = + 10 * Math.Log10(inputpower[6] / 8388608);
                Input_power7.Text = inputpower[6].ToString("f2");
                inputpower[7] = + 10 * Math.Log10(inputpower[7] / 8388608);
                Input_power8.Text = inputpower[7].ToString("f2");

                //合路溢出

                //AWGN溢出

                //输出功率（无噪声）
                for (int i = 51; i < 80; i += 4)
                {
                    outputpowernonoise[(i-51)/4] = byDst[i] + byDst[i + 1] * 256 + byDst[i + 2] * 256 * 256
                        + byDst[i + 3] * 256 * 256 * 256;
                }
                outputpowernonoise[0] = 10 * Math.Log10(outputpowernonoise[0] / 2147483648);
                label77.Text = outputpowernonoise[0].ToString("f2");
                outputpowernonoise[1] = 10 * Math.Log10(outputpowernonoise[1] / 2147483648);
                label78.Text = outputpowernonoise[1].ToString("f2");
                outputpowernonoise[2] = 10 * Math.Log10(outputpowernonoise[2] / 2147483648);
                label79.Text = outputpowernonoise[2].ToString("f2");
                outputpowernonoise[3] = 10 * Math.Log10(outputpowernonoise[3] / 2147483648);
                label80.Text = outputpowernonoise[3].ToString("f2");
                outputpowernonoise[4] = 10 * Math.Log10(outputpowernonoise[4] / 2147483648);
                label81.Text = outputpowernonoise[4].ToString("f2");
                outputpowernonoise[5] = 10 * Math.Log10(outputpowernonoise[5] / 2147483648);
                label82.Text = outputpowernonoise[5].ToString("f2");
                outputpowernonoise[6] = 10 * Math.Log10(outputpowernonoise[6] / 2147483648);
                label83.Text = outputpowernonoise[6].ToString("f2");
                outputpowernonoise[7] = 10 * Math.Log10(outputpowernonoise[7] / 2147483648);
                label84.Text = outputpowernonoise[7].ToString("f2");



                //输出功率（有噪声）
                double[] outputpower = new double[8];
                for(int i = 83; i < 112; i += 4)
                {
                    outputpower[(i-83)/4]= byDst[i] + byDst[i + 1] * 256+byDst[i + 2] *256* 256
                        +byDst[i+3]*256*256*256;
                }
                outputpower[0] = 10 * Math.Log10(outputpower[0] / 2147483648);
                //outputpower[0] = -16.7 + 10 * Math.Log10(outputpower[0] / 77400000);
                outputpower1.Text = outputpower[0].ToString("f2");
                outputpower[1] = 10 * Math.Log10(outputpower[1] / 2147483648);
                //outputpower[1] = -16.7 + 10 * Math.Log10(outputpower[1] / 77400000);
                outputpower2.Text = outputpower[1].ToString("f2");
                outputpower[2] = 10 * Math.Log10(outputpower[2] / 2147483648);
                //outputpower[2] = -16.7 + 10 * Math.Log10(outputpower[2] / 77400000);
                outputpower3.Text = outputpower[2].ToString("f2");
                outputpower[3] = 10 * Math.Log10(outputpower[3] / 2147483648);
                //outputpower[3] = -16.7 + 10 * Math.Log10(outputpower[3] / 77400000);
                outputpower4.Text = outputpower[3].ToString("f2");
                outputpower[4] = 10 * Math.Log10(outputpower[4] / 2147483648);
                //outputpower[4] = -16.7 + 10 * Math.Log10(outputpower[4] / 77400000);
                outputpower5.Text = outputpower[4].ToString("f2");
                outputpower[5] = 10 * Math.Log10(outputpower[5] / 2147483648);
                //outputpower[5] = -16.7 + 10 * Math.Log10(outputpower[5] / 77400000);
                outputpower6.Text = outputpower[5].ToString("f2");
                outputpower[6] = 10 * Math.Log10(outputpower[6] / 2147483648);
                //outputpower[6] = -16.7 + 10 * Math.Log10(outputpower[6] / 77400000);
                outputpower7.Text = outputpower[6].ToString("f2");
                outputpower[7] = 10 * Math.Log10(outputpower[7] / 2147483648);
                //outputpower[7] = -16.7 + 10 * Math.Log10(outputpower[7] / 77400000);
                outputpower8.Text = outputpower[7].ToString("f2");


                //输出电平
                double[] outputlevel = new double[8];
                for (int i = 115; i < 130; i += 2)
                {
                    outputlevel[(i - 115) / 2] = byDst[i] + byDst[i + 1] * 256 ;
                }
                outputlevel[0] = outputlevel[0] / 32768;
                outputlevel1.Text = outputlevel[0].ToString("P0");
                outputlevel[1] = outputlevel[1] / 32768;
                outputlevel2.Text = outputlevel[1].ToString("P0");
                outputlevel[2] = outputlevel[2] / 32768;
                outputlevel3.Text = outputlevel[2].ToString("P0");
                outputlevel[3] = outputlevel[3] / 32768;
                outputlevel4.Text = outputlevel[3].ToString("P0");
                outputlevel[4] = outputlevel[4] / 32768;
                outputlevel5.Text = outputlevel[4].ToString("P0");
                outputlevel[5] = outputlevel[5] / 32768;
                outputlevel6.Text = outputlevel[5].ToString("P0");
                outputlevel[6] = outputlevel[6] / 32768;
                outputlevel7.Text = outputlevel[6].ToString("P0");
                outputlevel[7] = outputlevel[7] / 32768;
                outputlevel8.Text = outputlevel[7].ToString("P0");

            }
            catch
            {

            }
        }


        //拼接帧
        private void dSkinButton4_Click(object sender, EventArgs e)
        {
            //帧头
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            sendLen += 4;

            //帧长度
            sendLen += 2;

            ////setting参数
            //Array.Copy(settingSend, 0, send, sendLen, settingLen);
            //sendLen += settingLen;


            //AWGN使能(ID=8)
            if (checkBox1.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x0;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox1.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x0;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox2.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x1;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox2.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x1;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox3.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x2;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox3.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x2;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox4.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x3;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox4.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x3;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox5.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x4;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox5.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x4;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox6.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x5;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox6.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x5;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox7.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x6;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox7.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x6;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox8.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x7;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox8.Checked)
            {
                send[sendLen] = 8;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x7;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            //AWGN功率(ID=9)
            if (checkBox1.Checked &&textBox1.Text!="")
            {
                //if (Convert.ToDouble(textBox1.Text) < -99)
                if (Convert.ToDouble(textBox1.Text) < -99)
                {
                    send[sendLen] = 9;
                    send[sendLen + 1] = 2;
                    send[sendLen + 2] = 0x0;
                    send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox1.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;

                    k = Convert.ToDouble(textBox1.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k =k* 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;

                    send[sendLen + 4] = (byte)((int)k & 0xFF);
                    send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                    sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox2.Checked && textBox2.Text != "")
            {
                if (Convert.ToDouble(textBox2.Text) < -99)
                {
                send[sendLen] = 9;
                send[sendLen + 1] = 2;
                send[sendLen + 2] = 0x1;
                send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox2.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;

                    k = Convert.ToDouble(textBox2.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;

                send[sendLen + 4] = (byte)((int)k & 0xFF);
                send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox3.Checked && textBox3.Text != "")
            {
                if (Convert.ToDouble(textBox3.Text) < -99)
                {
                send[sendLen] = 9;
                send[sendLen + 1] = 2;
                send[sendLen + 2] = 0x2;
                send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox3.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;

                    k = Convert.ToDouble(textBox3.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;


                send[sendLen + 4] = (byte)((int)k & 0xFF);
                send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox4.Checked && textBox4.Text != "")
            {
                if (Convert.ToDouble(textBox4.Text) < -99)
                {
                send[sendLen] = 9;
                send[sendLen + 1] = 2;
                send[sendLen + 2] = 0x3;
                send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox4.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;

                    k = Convert.ToDouble(textBox4.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;



                    
                send[sendLen + 4] = (byte)((int)k & 0xFF);
                send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox5.Checked && textBox5.Text != "")
            {
                if (Convert.ToDouble(textBox5.Text) < -99)
                {
                    send[sendLen] = 9;
                    send[sendLen + 1] = 2;
                    send[sendLen + 2] = 0x4;
                    send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox5.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;

                    k = Convert.ToDouble(textBox5.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;


                    send[sendLen + 4] = (byte)((int)k & 0xFF);
                    send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                    sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox6.Checked && textBox6.Text != "")
            {
                if (Convert.ToDouble(textBox6.Text) < -99)
                {
                send[sendLen] = 9;
                send[sendLen + 1] = 2;
                send[sendLen + 2] = 0x5;
                send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox6.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;


                    k = Convert.ToDouble(textBox6.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;


                send[sendLen + 4] = (byte)((int)k & 0xFF);
                send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox7.Checked && textBox7.Text != "")
            {
                if (Convert.ToDouble(textBox7.Text) < -99)
                {
                send[sendLen] = 9;
                send[sendLen + 1] = 2;
                send[sendLen + 2] = 0x6;
                send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox7.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;


                    k = Convert.ToDouble(textBox7.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;

                send[sendLen + 4] = (byte)((int)k & 0xFF);
                send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }
            if (checkBox8.Checked && textBox8.Text != "")
            {
                if (Convert.ToDouble(textBox8.Text) < -99)
                {
                send[sendLen] = 9;
                send[sendLen + 1] = 2;
                send[sendLen + 2] = 0x7;
                send[sendLen + 3] = 0;
                    //k = Convert.ToDouble(textBox8.Text);
                    //k = (double)(k + 107.51) / 20;
                    //k = (double)Math.Pow(10, k);
                    //k *= 30000;


                    k = Convert.ToDouble(textBox8.Text);
                    k = (double)(k + 77.7815) / 10;
                    k = (double)Math.Pow(10, k);
                    k = k * 2147483648 / 132000;
                    k = Math.Sqrt(k);
                    k *= 4096;




                send[sendLen + 4] = (byte)((int)k & 0xFF);
                send[sendLen + 5] = (byte)((int)k >> 8 & 0xFF);
                sendLen += 6;
                }
                else MessageBox.Show("功率密度设置超限，输入值应小于-99");
            }


            //输出端使能(ID = 10)
            if (checkBox9.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x0;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox9.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x0;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox10.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x1;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox10.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x1;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox11.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x2;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox11.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x2;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox12.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x3;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox12.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x3;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox13.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x4;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox13.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x4;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox14.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x5;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox14.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x5;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox15.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x6;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox15.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x6;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }
            if (checkBox16.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x7;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 1;
                sendLen += 5;
            }
            if (!checkBox16.Checked)
            {
                send[sendLen] = 10;
                send[sendLen + 1] = 1;
                send[sendLen + 2] = 0x7;
                send[sendLen + 3] = 0;
                send[sendLen + 4] = 0;
                sendLen += 5;
            }

            ////输出端衰减(ID=11)
            ////if (checkBox9.Checked && dSkinComboBox1.Text!="")
            //if (dSkinComboBox1.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen+1] = 1;
            //    send[sendLen + 2] = 0x0;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox1.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox1.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox1.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox1.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox1.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox1.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox10.Checked && dSkinComboBox2.Text != "")
            //if (dSkinComboBox2.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x1;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox2.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox2.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox2.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox2.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox2.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox2.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox11.Checked && dSkinComboBox3.Text != "")
            //if (dSkinComboBox3.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x2;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox3.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox3.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox3.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox3.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox3.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox3.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox12.Checked && dSkinComboBox4.Text != "")
            //if (dSkinComboBox4.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x3;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox4.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox4.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox4.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox4.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox4.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox4.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox13.Checked && dSkinComboBox5.Text != "")
            //if (dSkinComboBox5.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x4;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox5.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox5.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox5.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox5.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox5.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox5.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox14.Checked && dSkinComboBox6.Text != "")
            //if (dSkinComboBox6.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x5;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox6.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox6.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox6.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox6.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox6.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox6.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox15.Checked && dSkinComboBox7.Text != "")
            //if (dSkinComboBox7.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x6;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox7.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox7.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox7.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox7.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox7.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox7.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}
            ////if (checkBox16.Checked && dSkinComboBox8.Text != "")
            //if (dSkinComboBox8.Text != "")
            //{
            //    send[sendLen] = 11;
            //    send[sendLen + 1] = 1;
            //    send[sendLen + 2] = 0x7;
            //    send[sendLen + 3] = 0;
            //    if (dSkinComboBox8.Text == "0") send[sendLen + 4] = 0x0;
            //    if (dSkinComboBox8.Text == "6") send[sendLen + 4] = 0x1;
            //    if (dSkinComboBox8.Text == "12") send[sendLen + 4] = 0x2;
            //    if (dSkinComboBox8.Text == "18") send[sendLen + 4] = 0x3;
            //    if (dSkinComboBox8.Text == "24") send[sendLen + 4] = 0x4;
            //    if (dSkinComboBox8.Text == "30") send[sendLen + 4] = 0x5;
            //    sendLen += 5;
            //}


            ////射频输入使能（ID=30）接收
            //if(checkBox17.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x37;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox17.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x37;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox18.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x36;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox18.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x36;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox19.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x35;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox19.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x35;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox20.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x34;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox20.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x34;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox21.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x33;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox21.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x33;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox22.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x32;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox22.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x32;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox23.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x31;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox23.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x31;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox24.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x30;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox24.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x30;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}



            ////射频输入衰减（ID=30）
            //if (textBox18.Text != "")
            //{
            //    int i = 0;int j = 0;int k = 0;
            //    i = (int)(float.Parse(textBox18.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox18.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox18.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x30;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox19.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox19.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox19.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox19.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x31;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox20.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox20.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox20.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox20.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x32;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox21.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox21.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox21.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox21.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x33;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox22.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox22.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox22.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox22.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x34;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox23.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox23.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox23.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox23.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x35;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox24.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox24.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox24.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox24.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x36;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox25.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox25.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox25.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox25.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x37;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}




            ////
            ////射频输出使能（ID=30）发送
            //if (checkBox25.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3F;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox25.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3F;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox26.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3E;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox26.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3E;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox27.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3D;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox27.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3D;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox28.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3C;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox28.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3C;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox29.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3B;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox29.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3B;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox30.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3A;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox30.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x3A;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox31.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x39;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox31.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x39;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (checkBox32.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x38;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}
            //if (!checkBox32.Checked)
            //{
            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 5;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x31;
            //    send[sendLen + 6] = 0x38;
            //    send[sendLen + 7] = 0x30;
            //    send[sendLen + 8] = 0x7D;
            //    sendLen += 9;
            //}



            ////射频输出（ID=30）发射
            //if (textBox26.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox26.Text)*2 / 100 % 10);
            //    j = (int)(float.Parse(textBox26.Text)*2 / 10 % 10);
            //    k = (int)(float.Parse(textBox26.Text)*2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x38;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox27.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox27.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox27.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox27.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x39;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox28.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox28.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox28.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox28.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x3A;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox29.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox29.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox29.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox29.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x3B;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox30.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox30.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox30.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox30.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x3C;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox31.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox31.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox31.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox31.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x3D;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox32.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox32.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox32.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox32.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x3E;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}
            //if (textBox33.Text != "")
            //{
            //    int i = 0; int j = 0; int k = 0;
            //    i = (int)(float.Parse(textBox33.Text) * 2 / 100 % 10);
            //    j = (int)(float.Parse(textBox33.Text) * 2 / 10 % 10);
            //    k = (int)(float.Parse(textBox33.Text) * 2 % 10);

            //    send[sendLen] = 30;
            //    send[sendLen + 1] = 8;
            //    send[sendLen + 2] = 0;
            //    send[sendLen + 3] = 0;
            //    send[sendLen + 4] = 0x7B;
            //    send[sendLen + 5] = 0x3F;
            //    send[sendLen + 6] = 0x3F;
            //    send[sendLen + 7] = 0x31;
            //    send[sendLen + 8] = (byte)(48 + i);
            //    send[sendLen + 9] = (byte)(48 + j);
            //    send[sendLen + 10] = (byte)(48 + k);
            //    send[sendLen + 11] = 0x7D;
            //    sendLen += 12;
            //}


            //帧尾
            send[sendLen] = 0xae;
            send[sendLen + 1] = 0x86;
            sendLen += 2;

            //帧长度
            send[4] = (byte)(sendLen - 8 & 0xFF);
            send[5] = (byte)((sendLen - 8) >> 8 & 0xFF);

            //发送指令
            UpSend(send, sendLen, 0);

            //清空send数组
            Array.Clear(send, 0, sendLen);
            sendLen = 0;
        }

        /// <summary>
        /// （参数复位 ID=13）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dSkinButton3_Click(object sender, EventArgs e)
        {
            Array.Clear(send, 0, sendLen);
            sendLen = 0;
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x5;
            send[5] = 0x0;
            send[6] = 13;
            send[7] = 1;
            send[8] = 0;
            send[9] = 0;
            send[10] = 1;
            send[11] = 0xae;
            send[12] = 0x86;
            UpSend(send, 13, 0);
            Array.Clear(send, 0, 13);
            //this.Controls.Clear();
            //this.InitializeComponent();
            //LoadDSkinComboBox(this.dSkinComboBox1, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox2, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox3, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox4, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox5, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox6, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox7, ListSource1());
            //LoadDSkinComboBox(this.dSkinComboBox8, ListSource1());


            //dSkinComboBox1.SelectedIndex = 0; dSkinComboBox2.SelectedIndex = 0;
            //dSkinComboBox3.SelectedIndex = 0; dSkinComboBox4.SelectedIndex = 0;
            //dSkinComboBox5.SelectedIndex = 0; dSkinComboBox6.SelectedIndex = 0;
            //dSkinComboBox7.SelectedIndex = 0; dSkinComboBox8.SelectedIndex = 0;
            checkBox1.Checked = false; checkBox2.Checked = false; checkBox3.Checked = false; checkBox4.Checked = false;
            checkBox5.Checked = false; checkBox6.Checked = false; checkBox7.Checked = false; checkBox8.Checked = false;
            checkBox9.Checked = false; checkBox10.Checked = false; checkBox11.Checked = false; checkBox12.Checked = false;
            checkBox13.Checked = false; checkBox14.Checked = false; checkBox15.Checked = false; checkBox16.Checked = false;
            textBox1.Text = "-110"; textBox2.Text = "-110"; textBox3.Text = "-110"; textBox4.Text = "-110";
            textBox5.Text = "-110"; textBox6.Text = "-110"; textBox7.Text = "-110"; textBox8.Text = "-110";
            Input_level1.Text = "0"; Input_level2.Text = "0"; Input_level3.Text = "0"; Input_level4.Text = "0";
            Input_level5.Text = "0"; Input_level6.Text = "0"; Input_level7.Text = "0"; Input_level8.Text = "0";
            //Input_power1.Text = "0"; Input_power2.Text = "0"; Input_power3.Text = "0"; Input_power4.Text = "0";
            //Input_power5.Text = "0"; Input_power6.Text = "0"; Input_power7.Text = "0"; Input_power8.Text = "0";
            outputlevel1.Text = "0"; outputlevel2.Text = "0"; outputlevel3.Text = "0"; outputlevel4.Text = "0";
            outputlevel5.Text = "0"; outputlevel6.Text = "0"; outputlevel7.Text = "0"; outputlevel8.Text = "0";
            outputpower1.Text = "0"; outputpower2.Text = "0"; outputpower3.Text = "0"; outputpower4.Text = "0";
            outputpower5.Text = "0"; outputpower6.Text = "0"; outputpower7.Text = "0"; outputpower8.Text = "0";
            //textBox10.Text = ""; textBox11.Text = ""; textBox12.Text = ""; textBox13.Text = "";
            //textBox14.Text = ""; textBox15.Text = ""; textBox16.Text = ""; textBox17.Text = "";
            label77.Text = "0"; label78.Text = "0"; label79.Text = "0"; label80.Text = "0";
            label81.Text = "0"; label82.Text = "0"; label83.Text = "0"; label84.Text = "0";


            //a = new Bitmap(pictureBox3.Width, pictureBox3.Height);
            //pictureBox3.Image = a;//图像框的图像为上述绘图生成的图像
            //b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            //pictureBox1.Image = b;//图像框的图像为上述绘图生成的图像
            c = new Bitmap(pictureBox2.Width, pictureBox2.Height);
            pictureBox2.Image = c;//图像框的图像为上述绘图生成的图像

            if (setting != null && !setting.IsDisposed)
            {
                setting.ClearPaintArray();
            }

        }

        private void dSkinButton5_Click(object sender, EventArgs e)
        {
            Pathdelay  pathdelay= new Pathdelay();
            pathdelay.Show();
        }


        //public delegate void paintDelegate(float penWidth, int a1, int a2, int a3, int a4);
        private void dSkinButton6_Click(object sender, EventArgs e)
        {
            EnterTopology enterTopology = new EnterTopology();
            enterTopology.paintdelegate = DrawNarrowArrowsLine1;
            enterTopology.Show();
        }

        private void dSkinButton7_Click(object sender, EventArgs e)
        {
            DynamicParameters dynamicparameters = new DynamicParameters();
            dynamicparameters.Show();
        }


        //工作频率
        private void dSkinButton8_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox9.Text) >= 300 && Convert.ToDouble(textBox9.Text) <= 6000)
            {
                Loading loading = new Loading();
                loading.Show();

                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, sendLen);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x30;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x31;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x32;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x33;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x34;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x35;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x36;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x37;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x38;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x39;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3A;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3B;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3C;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3D;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3E;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);


                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3F;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                // Delay(waittime);

                loading.Close();
            }
            else MessageBox.Show("工作频率超限，输入值[300，6000]");
        }


        private void dSkinButton17_Click(object sender, EventArgs e)
        {
            Loading loading = new Loading();
            loading.Show();

            //checkbox17

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox17.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x37;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox17.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x37;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox18
            if (textBox18.Text != ""&&checkBox17.Checked)
            {
                if (Convert.ToDouble(textBox18.Text) <= 63 && Convert.ToDouble(textBox18.Text) >= 0)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = (int)(float.Parse(textBox18.Text) * 2 / 100 % 10);
                    second = (int)(float.Parse(textBox18.Text) * 2 / 10 % 10);
                    third = (int)(float.Parse(textBox18.Text) * 2 % 10);

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x30;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("1超限，输入值[0,63]");
            }

            if(checkBox17.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x30;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }

            //checkbox18

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox18.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x36;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox18.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x36;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox19
            if (textBox19.Text != "" && checkBox18.Checked)
            {
                if (Convert.ToDouble(textBox19.Text) <= 63 && Convert.ToDouble(textBox19.Text) >= 0)
                {
                int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox19.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox19.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox19.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x31;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("2超限，输入值[0,63]");
            }

            if (checkBox18.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x31;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }


            //checkbox19

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox19.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x35;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox19.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x35;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox20
            if (textBox20.Text != "" && checkBox19.Checked)
            {
                if (Convert.ToDouble(textBox20.Text) <= 63 && Convert.ToDouble(textBox20.Text) >= 0)
                {
                int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox20.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox20.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox20.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x32;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("3超限，输入值[0,63]");
            }

            if (checkBox19.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x32;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }



            //checkbox20

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox20.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x34;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox20.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x34;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox21
            if (textBox21.Text != "" && checkBox20.Checked)
            {
                if (Convert.ToDouble(textBox21.Text) <= 63 && Convert.ToDouble(textBox21.Text) >= 0)
                {
                    int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox21.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox21.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox21.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x33;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("4超限，输入值[0,63]");
            }

            if (checkBox20.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x33;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }


            //checkbox21

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox21.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x33;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox21.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x33;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);


            //textbox22
            if (textBox22.Text != "" && checkBox21.Checked)
            {
                if (Convert.ToDouble(textBox22.Text) <= 63 && Convert.ToDouble(textBox22.Text) >= 0)
                {
                    int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox22.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox22.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox22.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x34;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("5超限，输入值[0,63]");
            }

            if (checkBox21.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x34;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }


            //checkbox22

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox22.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x32;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox22.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x32;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);


            //textbox23
            if (textBox23.Text != "" && checkBox22.Checked)
            {
                if (Convert.ToDouble(textBox23.Text) <= 63 && Convert.ToDouble(textBox23.Text) >= 0)
                {
                    int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox23.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox23.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox23.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x35;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("6超限，输入值[0,63]");
            }

            if (checkBox22.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x35;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }



            //checkbox23

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox23.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x31;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox23.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x31;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox24
            if (textBox24.Text != "" && checkBox23.Checked)
            {
                if (Convert.ToDouble(textBox24.Text) <= 63 && Convert.ToDouble(textBox24.Text) >= 0)
                {
                    int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox24.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox24.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox24.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x36;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("7超限，输入值[0,63]");
            }

            if (checkBox23.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x36;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }


            //checkbox24

            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox24.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x30;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox24.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x30;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox25
            if (textBox25.Text != "" && checkBox24.Checked)
            {
                if (Convert.ToDouble(textBox25.Text) <= 63 && Convert.ToDouble(textBox25.Text) >= 0)
                {
                int first = 0; int second = 0; int third = 0;
                first = (int)(float.Parse(textBox25.Text) * 2 / 100 % 10);
                second = (int)(float.Parse(textBox25.Text) * 2 / 10 % 10);
                third = (int)(float.Parse(textBox25.Text) * 2 % 10);

                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x37;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                Delay(waittime);
                }
                else MessageBox.Show("8超限，输入值[0,63]");
            }


            if (checkBox24.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x37;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }

            loading.Close();
        }

        private void dSkinButton18_Click(object sender, EventArgs e)
        {
            Loading loading = new Loading();
            loading.Show();

            //checkbox25射频输出使能
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox25.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3F;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox25.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3F;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox26输出总衰减
            if (textBox26.Text != "" && checkBox25.Checked && textBox18.Text != "")
            {
                if (Convert.ToDouble(textBox26.Text) <= 100 && Convert.ToDouble(textBox26.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox26.Text);
                    double A_in0= Convert.ToDouble(textBox18.Text);
                    double A_in=0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi=0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_1_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_1_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_1_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox34.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox10.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox10.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_1_A_out_sim[0] && A_out < RF_1_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_1_A_out_sim[i] && A_out < RF_1_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox34.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox10.Text = "0";//dB
                        }
                        else if (A_out >= RF_1_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_1_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox34.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox10.Text = Convert.ToString(A_out_digi);
                            textBox10.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if(Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_1_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_1_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_1_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox34.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox10.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox10.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_1_A_out_sim_2[0] && A_out < RF_1_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_1_A_out_sim_2[i] && A_out < RF_1_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox34.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox10.Text = "0";//dB
                        }
                        else if (A_out >= RF_1_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_1_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox34.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox10.Text = Convert.ToString(A_out_digi);
                            textBox10.Text = A_out_digi.ToString("f3");
                        }
                    }

                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x38;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    //数字衰减
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x0;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int )k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0x86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("输出总衰减1超限，输入值[0,100]");
            }

            //工作频率
            if (checkBox25.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x38;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }


            //checkbox26
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox26.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3E;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox26.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3E;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox27输出总衰减
            if (textBox27.Text != "" && checkBox26.Checked&& textBox19.Text != "")
            { 
                if (Convert.ToDouble(textBox27.Text) <= 100 && Convert.ToDouble(textBox27.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox27.Text);
                    double A_in0 = Convert.ToDouble(textBox19.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_2_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_2_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_2_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox35.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox11.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox11.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_2_A_out_sim[0] && A_out < RF_2_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_2_A_out_sim[i] && A_out < RF_2_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox35.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox11.Text = "0";//dB
                        }
                        else if (A_out >= RF_2_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_2_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox35.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox10.Text = Convert.ToString(A_out_digi);
                            textBox11.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if (Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_2_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_2_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_2_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox35.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox11.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox11.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_2_A_out_sim_2[0] && A_out < RF_2_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_2_A_out_sim_2[i] && A_out < RF_2_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox35.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox11.Text = "0";//dB
                        }
                        else if (A_out >= RF_2_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_2_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox35.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox10.Text = Convert.ToString(A_out_digi);
                            textBox11.Text = A_out_digi.ToString("f3");
                        }
                    }

                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x39;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    //数字衰减
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x1;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0x86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("输出总衰减2超限，输入值[0,100]");
            }

            //工作频率
            if (checkBox26.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x39;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }



            //checkbox27
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox27.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3D;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox27.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3D;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox28输出总衰减
            if (textBox28.Text != "" && checkBox27.Checked && textBox20.Text!="")
            {
                if (Convert.ToDouble(textBox28.Text) <= 100 && Convert.ToDouble(textBox28.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox28.Text);
                    double A_in0 = Convert.ToDouble(textBox20.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_3_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_3_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_3_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox36.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox12.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox12.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_3_A_out_sim[0] && A_out < RF_3_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_3_A_out_sim[i] && A_out < RF_3_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox36.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox12.Text = "0";//dB
                        }
                        else if (A_out >= RF_3_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_3_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox36.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox12.Text = Convert.ToString(A_out_digi);
                            textBox12.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if (Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_3_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_3_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_3_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox36.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox12.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox12.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_3_A_out_sim_2[0] && A_out < RF_3_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_3_A_out_sim_2[i] && A_out < RF_3_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox36.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox12.Text = "0";//dB
                        }
                        else if (A_out >= RF_3_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_3_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox36.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox12.Text = Convert.ToString(A_out_digi);
                            textBox12.Text = A_out_digi.ToString("f3");
                        }
                    }

                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3A;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                //数字衰减
                Array.Clear(send, 0, 20);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x2;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0X86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("输出总衰减3超限，输入值[0,100]");
            }

            if (checkBox27.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3A;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }



            //checkbox28
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox28.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3C;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox28.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3C;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox29
            if (textBox29.Text != "" && checkBox28.Checked && textBox21.Text != "")
            {
                if (Convert.ToDouble(textBox29.Text) <= 100 && Convert.ToDouble(textBox29.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox29.Text);
                    double A_in0 = Convert.ToDouble(textBox21.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_4_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_4_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_4_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox37.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox13.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox13.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_4_A_out_sim[0] && A_out < RF_4_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_4_A_out_sim[i] && A_out < RF_4_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox37.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox13.Text = "0";//dB
                        }
                        else if (A_out >= RF_4_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_4_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox37.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox13.Text = Convert.ToString(A_out_digi);
                            textBox13.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if(Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_4_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_4_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_4_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox37.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox13.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox13.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_4_A_out_sim_2[0] && A_out < RF_4_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_4_A_out_sim_2[i] && A_out < RF_4_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox37.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox13.Text = "0";//dB
                        }
                        else if (A_out >= RF_4_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_4_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox37.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox13.Text = Convert.ToString(A_out_digi);
                            textBox13.Text = A_out_digi.ToString("f3");
                        }
                    }

                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3B;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    //数字衰减
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x3;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0X86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                    //Delay(waittime);
                }
                else MessageBox.Show("输出总衰减4超限，输入值[0,100]");
            }

            if (checkBox28.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3B;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }




            //checkbox29
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox29.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3B;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox29.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3B;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox30
            if (textBox30.Text != "" && checkBox29.Checked && textBox22.Text != "")
            {
                if (Convert.ToDouble(textBox30.Text) <= 100 && Convert.ToDouble(textBox30.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox30.Text);
                    double A_in0 = Convert.ToDouble(textBox22.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_5_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_5_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_5_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox38.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox13.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox14.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_5_A_out_sim[0] && A_out < RF_5_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_5_A_out_sim[i] && A_out < RF_5_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox38.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox14.Text = "0";//dB
                        }
                        else if (A_out >= RF_5_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_5_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox38.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox13.Text = Convert.ToString(A_out_digi);
                            textBox14.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if (Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_5_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_5_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_5_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox38.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox13.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox14.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_5_A_out_sim_2[0] && A_out < RF_5_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_5_A_out_sim_2[i] && A_out < RF_5_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox38.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox14.Text = "0";//dB
                        }
                        else if (A_out >= RF_5_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_5_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox38.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox13.Text = Convert.ToString(A_out_digi);
                            textBox14.Text = A_out_digi.ToString("f3");
                        }
                    }


                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3C;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x4;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0X86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("输出总衰减5超限，输入值[0,100]");
            }

            if (checkBox29.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3C;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }

            //checkbox30
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox30.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3A;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox30.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x3A;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox31
            if (textBox31.Text != "" && checkBox30.Checked && textBox23.Text != "")
            {
                if (Convert.ToDouble(textBox31.Text) <= 100 && Convert.ToDouble(textBox31.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox31.Text);
                    double A_in0 = Convert.ToDouble(textBox23.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_6_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_6_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_6_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox39.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox15.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox15.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_6_A_out_sim[0] && A_out < RF_6_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_6_A_out_sim[i] && A_out < RF_6_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox39.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox15.Text = "0";//dB
                        }
                        else if (A_out >= RF_6_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_6_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox39.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox15.Text = Convert.ToString(A_out_digi);
                            textBox15.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if (Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_6_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_6_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_6_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox39.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox15.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox15.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_6_A_out_sim_2[0] && A_out < RF_6_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_6_A_out_sim_2[i] && A_out < RF_6_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox39.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox15.Text = "0";//dB
                        }
                        else if (A_out >= RF_6_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_6_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox39.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox15.Text = Convert.ToString(A_out_digi);
                            textBox15.Text = A_out_digi.ToString("f3");
                        }
                    }



                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3D;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x5;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0X86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("输出总衰减6超限，输入值[0,100]");
            }

            if (checkBox30.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3D;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }


            //checkbox31
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox31.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x39;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox31.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x39;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox32
            if (textBox32.Text != "" && checkBox31.Checked && textBox24.Text != "")
            {
                if (Convert.ToDouble(textBox32.Text) <= 100 && Convert.ToDouble(textBox32.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox32.Text);
                    double A_in0 = Convert.ToDouble(textBox24.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_7_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_7_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_7_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox40.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox16.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox16.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_7_A_out_sim[0] && A_out < RF_7_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_7_A_out_sim[i] && A_out < RF_7_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox40.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox16.Text = "0";//dB
                        }
                        else if (A_out >= RF_7_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_7_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox40.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox16.Text = Convert.ToString(A_out_digi);
                            textBox16.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if (Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_7_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_7_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_7_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox40.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox16.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox16.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_7_A_out_sim_2[0] && A_out < RF_7_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_7_A_out_sim_2[i] && A_out < RF_7_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox40.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox16.Text = "0";//dB
                        }
                        else if (A_out >= RF_7_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_7_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox40.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox16.Text = Convert.ToString(A_out_digi);
                            textBox16.Text = A_out_digi.ToString("f3");
                        }
                    }



                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3E;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x6;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0X86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    Delay(waittime);
                }
                else MessageBox.Show("输出总衰减7超限，输入值[0,100]");
            }

            if (checkBox31.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3E;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }



            //checkbox32
            send[0] = 0xfd;
            send[1] = 0xb1;
            send[2] = 0x85;
            send[3] = 0x40;
            send[4] = 0x9;
            send[5] = 0x0;
            if (checkBox32.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x38;
                send[13] = 0x31;
                send[14] = 0x7D;
            }
            if (!checkBox32.Checked)
            {
                send[6] = 30;
                send[7] = 5;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x31;
                send[12] = 0x38;
                send[13] = 0x30;
                send[14] = 0x7D;
            }
            send[15] = 0xae;
            send[16] = 0x86;
            UpSend(send, 17, 0);
            Array.Clear(send, 0, 17);
            Delay(waittime);

            //textbox33
            if (textBox33.Text != "" && checkBox32.Checked && textBox25.Text != "")
            {
                if (Convert.ToDouble(textBox33.Text) <= 100 && Convert.ToDouble(textBox33.Text) >= 0)
                {
                    double A_total = Convert.ToDouble(textBox33.Text);
                    double A_in0 = Convert.ToDouble(textBox25.Text);
                    double A_in = 0;
                    double A_out_digi;
                    double A_out_sim0 = 0;
                    double k_digi = 0;
                    if (Convert.ToInt16(textBox9.Text) >= 1500 && Convert.ToInt16(textBox9.Text) <= 6000)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_8_A_in[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_8_A_out_sim[0])
                        {
                            A_out_digi = A_out - RF_8_A_out_sim[0];
                            A_out_sim0 = 0;
                            textBox41.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox17.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox17.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_8_A_out_sim[0] && A_out < RF_8_A_out_sim[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_8_A_out_sim[i] && A_out < RF_8_A_out_sim[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox41.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox17.Text = "0";//dB
                        }
                        else if (A_out >= RF_8_A_out_sim[126])
                        {
                            A_out_digi = A_out - RF_8_A_out_sim[126];
                            A_out_sim0 = 63;
                            textBox41.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox17.Text = Convert.ToString(A_out_digi);
                            textBox17.Text = A_out_digi.ToString("f3");
                        }
                    }
                    if (Convert.ToInt16(textBox9.Text) >= 300 && Convert.ToInt16(textBox9.Text) < 1500)
                    {
                        for (int i = 0; i < 127; i++)
                        {
                            if ((int)(A_in0 * 2) >= i && (int)(A_in0 * 2) < i + 1)
                                A_in = RF_8_A_in_2[i];
                        }
                        double A_out = A_total - A_in - 6;
                        if (A_out < RF_8_A_out_sim_2[0])
                        {
                            A_out_digi = A_out - RF_8_A_out_sim_2[0];
                            A_out_sim0 = 0;
                            textBox41.Text = "0";
                            k_digi = (Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            if (k_digi > 65535) k_digi = 65535;
                            //textBox17.Text=Convert.ToString(-20*Math.Log10(k_digi/16384));
                            textBox17.Text = (-20 * Math.Log10(k_digi / 16384)).ToString("f3");
                        }
                        if (A_out >= RF_8_A_out_sim_2[0] && A_out < RF_8_A_out_sim_2[126])
                        {
                            for (int i = 0; i < 127; i++)
                            {
                                if (A_out >= RF_8_A_out_sim_2[i] && A_out < RF_8_A_out_sim_2[i + 1])
                                    A_out_sim0 = (double)i / 2;
                            }
                            textBox41.Text = Convert.ToString(A_out_sim0);
                            k_digi = 16384;
                            textBox17.Text = "0";//dB
                        }
                        else if (A_out >= RF_8_A_out_sim_2[126])
                        {
                            A_out_digi = A_out - RF_8_A_out_sim_2[126];
                            A_out_sim0 = 63;
                            textBox41.Text = "63";
                            k_digi = (int)(Math.Pow(10, (-A_out_digi / 20)) * 16384);
                            //textBox17.Text = Convert.ToString(A_out_digi);
                            textBox17.Text = A_out_digi.ToString("f3");
                        }
                    }


                    int first = 0; int second = 0; int third = 0;
                    first = (int)(A_out_sim0 * 2 / 100 % 10);
                    second = (int)(A_out_sim0 * 2 / 10 % 10);
                    third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3F;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0x6;
                    send[5] = 0x0;
                    send[6] = 11;
                    send[7] = 2;
                    send[8] = 0x7;
                    send[9] = 0;
                    send[10] = (byte)((int)k_digi & 0xFF); ;
                    send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                    send[12] = 0xAE;
                    send[13] = 0X86;
                    UpSend(send, 14, 0);
                    Array.Clear(send, 14, 20);
                    //Delay(waittime);
                }
                else MessageBox.Show("输出总衰减8超限，输入值[0,100]");
            }

            if (checkBox32.Checked)
            {
                int first; int second; int third; int fourth;
                first = int.Parse(textBox9.Text) / 1000 % 10;
                second = int.Parse(textBox9.Text) / 100 % 10;
                third = int.Parse(textBox9.Text) / 10 % 10;
                fourth = int.Parse(textBox9.Text) % 10;

                Array.Clear(send, 0, 21);

                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xD;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 9;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3F;
                send[13] = 0x30;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = (byte)(48 + fourth);
                send[18] = 0x7D;
                send[19] = 0xae;
                send[20] = 0x86;
                UpSend(send, 21, 0);
                Array.Clear(send, 0, 21);
                Delay(waittime);
            }



            loading.Close();

        }

        private void dSkinButton9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("输入信号功率应小于20dBm。\r\n当连接到端口的输入信号功率为-40~20dBm时，建议设置的值为0~60");
        }

        private void dSkinButton10_Click(object sender, EventArgs e)
        {
            if(dSkinButton10.Text=="打开调试模式")
            {
                tableLayoutPanel8.Visible = true;
                tableLayoutPanel9.Visible = true;
                dSkinButton12.Visible = true;
                dSkinButton10.Text = "关闭调试模式";
            }
            else if(dSkinButton10.Text== "关闭调试模式")
            {
                tableLayoutPanel8.Visible = false;
                tableLayoutPanel9.Visible = false;
                dSkinButton12.Visible = false;
                dSkinButton10.Text = "打开调试模式";
            }
        }



        //控制输出数字衰减和输出模拟衰减
        private void dSkinButton12_Click(object sender, EventArgs e)
        {
            Loading loading = new Loading();
            loading.Show();
            if (textBox10.Text != "" && textBox24.Text != "") 
            {
                //checkbox25射频输出使能
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox25.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3F;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox25.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3F;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox10.Text) / (-20)) * 16384);
                

                double A_out_sim0=Convert.ToDouble(textBox34.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x38;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                //数字衰减
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x0;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0x86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if (textBox11.Text != "" && textBox25.Text != "")
            {
                //checkbox26
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox26.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3E;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox26.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3E;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox11.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox35.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x39;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                //数字衰减
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x1;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0x86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if (textBox12.Text != "" && textBox36.Text != "")
            {
                //checkbox27
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox27.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3D;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox27.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3D;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox12.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox36.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3A;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                //数字衰减
                Array.Clear(send, 0, 20);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x2;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0X86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if(textBox13.Text != "" && textBox37.Text != "")
            {
                //checkbox28
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox28.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3C;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox28.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3C;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox13.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox37.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);


                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3B;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                //数字衰减
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x3;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0X86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if(textBox14.Text != "" && textBox38.Text != "")
            {
                //checkbox29
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox29.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3B;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox29.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3B;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox14.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox38.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3C;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x4;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0X86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if (textBox15.Text != "" && textBox39.Text != "")
            {
                //checkbox30
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox30.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3A;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox30.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x3A;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox15.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox39.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3D;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x5;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0X86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if (textBox16.Text != "" && textBox40.Text != "")
            {
                //checkbox31
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox31.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x39;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox31.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x39;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox16.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox40.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);

                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3E;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x6;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0X86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                Delay(waittime);
            }
            if (textBox17.Text != "" && textBox41.Text != "")
            {
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x9;
                send[5] = 0x0;
                if (checkBox32.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x38;
                    send[13] = 0x31;
                    send[14] = 0x7D;
                }
                if (!checkBox32.Checked)
                {
                    send[6] = 30;
                    send[7] = 5;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x31;
                    send[12] = 0x38;
                    send[13] = 0x30;
                    send[14] = 0x7D;
                }
                send[15] = 0xae;
                send[16] = 0x86;
                UpSend(send, 17, 0);
                Array.Clear(send, 0, 17);
                Delay(waittime);

                int k_digi;
                k_digi = (int)(Math.Pow(10, Convert.ToDouble(textBox17.Text) / (-20)) * 16384);

                double A_out_sim0 = Convert.ToDouble(textBox41.Text);
                int first = 0; int second = 0; int third = 0;
                first = (int)(A_out_sim0 * 2 / 100 % 10);
                second = (int)(A_out_sim0 * 2 / 10 % 10);
                third = (int)(A_out_sim0 * 2 % 10);


                //模拟衰减
                Array.Clear(send, 0, 1000);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0xC;
                send[5] = 0x0;
                send[6] = 30;
                send[7] = 8;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x7B;
                send[11] = 0x3F;
                send[12] = 0x3F;
                send[13] = 0x31;
                send[14] = (byte)(48 + first);
                send[15] = (byte)(48 + second);
                send[16] = (byte)(48 + third);
                send[17] = 0x7D;
                send[18] = 0xae;
                send[19] = 0x86;
                UpSend(send, 20, 0);
                Array.Clear(send, 0, 20);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x6;
                send[5] = 0x0;
                send[6] = 11;
                send[7] = 2;
                send[8] = 0x7;
                send[9] = 0;
                send[10] = (byte)((int)k_digi & 0xFF); ;
                send[11] = (byte)(((int)k_digi >> 8) & 0xFF);
                send[12] = 0xAE;
                send[13] = 0X86;
                UpSend(send, 14, 0);
                Array.Clear(send, 14, 20);
                //Delay(waittime);
            }

            loading.Close();

        }

        private void dSkinButton11_Click(object sender, EventArgs e)
        {
            if (dSkinButton11.Text == "开启输入AGC")
            {
                dSkinButton11.Text = "关闭输入AGC";
                AGC1 = 50; AGC2 = 50; AGC3 = 50; AGC4 = 50;
                AGC5 = 50; AGC6 = 50; AGC7 = 50; AGC8 = 50;
                timer1.Enabled = true;
                timer1.Start();
                timer1.Interval = 3000;//3000ms
                checkBox17.Enabled = false;
                checkBox18.Enabled = false;
                checkBox19.Enabled = false;
                checkBox20.Enabled = false;
                checkBox21.Enabled = false;
                checkBox22.Enabled = false;
                checkBox23.Enabled = false;
                checkBox24.Enabled = false;
                dSkinButton17.Enabled = false;
                dSkinButton17.BackColor = Color.Gray;
            }
            else if (dSkinButton11.Text == "关闭输入AGC")
            {
                dSkinButton11.Text = "开启输入AGC";
                timer1.Enabled = false;
                timer1.Stop();
                checkBox17.Enabled = true;
                checkBox18.Enabled = true;
                checkBox19.Enabled = true;
                checkBox20.Enabled = true;
                checkBox21.Enabled = true;
                checkBox22.Enabled = true;
                checkBox23.Enabled = true;
                checkBox24.Enabled = true;
                dSkinButton17.Enabled = true;
                dSkinButton17.BackColor = Color.Transparent;
            }
        }

        public  int AGC1; public int AGC2; public int AGC3; public int AGC4;
        public int AGC5; public int AGC6; public int AGC7; public int AGC8;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (checkBox17.Checked)
            {
                string temp = Input_level1.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if(result<0.2|| result>0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC1 * 2 / 100 % 10;
                    second = AGC1 * 2 / 10 % 10;
                    third = AGC1 * 2 % 10;
                    textBox18.Text = Convert.ToString(AGC1);

                    if (result < 0.2)
                    {
                        if (AGC1 > 6)
                            AGC1 -= 6;
                        else
                            AGC1 = 0;
                    }
                    else if(result > 0.6)
                    {
                        if (AGC1 < 57)
                            AGC1 += 6;
                        else
                            AGC1 = 63;
                    }
                    
                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x30;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else AGC1 = 50;
            }

            if (checkBox18.Checked)
            {
                string temp = Input_level2.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level2.Text) < 0.2 || Convert.ToDouble(Input_level2.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC2 * 2 / 100 % 10;
                    second = AGC2 * 2 / 10 % 10;
                    third = AGC2 * 2 % 10;
                    textBox19.Text = Convert.ToString(AGC2);
                   
                    if (result < 0.2)
                    {
                        if (AGC2 > 6)
                            AGC2 -= 6;
                        else
                            AGC2 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC2 < 57)
                            AGC2 += 6;
                        else
                            AGC2 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x31;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else AGC2 = 63;
            }

            if (checkBox19.Checked)
            {
                string temp = Input_level3.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level3.Text) < 0.2 || Convert.ToDouble(Input_level3.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC3 * 2 / 100 % 10;
                    second = AGC3 * 2 / 10 % 10;
                    third = AGC3 * 2 % 10;
                    textBox20.Text = Convert.ToString(AGC3);
                   
                    if (result < 0.2)
                    {
                        if (AGC3 > 6)
                            AGC3 -= 6;
                        else
                            AGC3 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC3 < 57)
                            AGC3 += 6;
                        else
                            AGC3 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x32;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else AGC3 = 63;
            }

            if (checkBox20.Checked)
            {
                string temp = Input_level4.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level4.Text) < 0.2 || Convert.ToDouble(Input_level4.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC4 * 2 / 100 % 10;
                    second = AGC4 * 2 / 10 % 10;
                    third = AGC4 * 2 % 10;
                    textBox21.Text = Convert.ToString(AGC4);

                    if (result < 0.2)
                    {
                        if (AGC4 > 6)
                            AGC4 -= 6;
                        else
                            AGC4 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC4 < 57)
                            AGC4 += 6;
                        else
                            AGC4 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x33;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else AGC4 = 63;
            }

            if (checkBox21.Checked)
            {
                string temp = Input_level5.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level5.Text) < 0.2 || Convert.ToDouble(Input_level5.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC5 * 2 / 100 % 10;
                    second = AGC5 * 2 / 10 % 10;
                    third = AGC5 * 2 % 10;
                    textBox22.Text = Convert.ToString(AGC5);

                    if (result < 0.2)
                    {
                        if (AGC5 > 6)
                            AGC5 -= 6;
                        else
                            AGC5 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC5 < 57)
                            AGC5 += 6;
                        else
                            AGC5 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x34;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else AGC5 = 63;
            }

            if (checkBox22.Checked)
            {
                string temp = Input_level6.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level6.Text) < 0.2 || Convert.ToDouble(Input_level6.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC6 * 2 / 100 % 10;
                    second = AGC6 * 2 / 10 % 10;
                    third = AGC6 * 2 % 10;
                    textBox23.Text = Convert.ToString(AGC6);

                    if (result < 0.2)
                    {
                        if (AGC6 > 6)
                            AGC6 -= 6;
                        else
                            AGC6 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC6 < 57)
                            AGC6 += 6;
                        else
                            AGC6 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x35;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else AGC6 = 63;
            }
            if (checkBox23.Checked)
            {
                string temp = Input_level7.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level7.Text) < 0.2 || Convert.ToDouble(Input_level7.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC7 * 2 / 100 % 10;
                    second = AGC7 * 2 / 10 % 10;
                    third = AGC7 * 2 % 10;
                    textBox24.Text = Convert.ToString(AGC7);

                    if (result < 0.2)
                    {
                        if (AGC7 > 6)
                            AGC7 -= 6;
                        else
                            AGC7 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC7 < 57)
                            AGC7 += 6;
                        else
                            AGC7 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x36;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    Delay(waittime);
                }
                else  AGC7 = 63;
            }

            if (checkBox24.Checked)
            {
                string temp = Input_level8.Text.ToString().TrimEnd('%');
                double result = Convert.ToDouble(temp) / 100;
                if (result < 0.2 || result > 0.6)
                //if (Convert.ToDouble(Input_level8.Text) < 0.2 || Convert.ToDouble(Input_level8.Text) > 0.6)
                {
                    int first = 0; int second = 0; int third = 0;
                    first = AGC8 * 2 / 100 % 10;
                    second = AGC8 * 2 / 10 % 10;
                    third = AGC8 * 2 % 10;
                    textBox25.Text = Convert.ToString(AGC8);

                    if (result < 0.2)
                    {
                        if (AGC8 > 6)
                            AGC8 -= 6;
                        else
                            AGC8 = 0;
                    }
                    else if (result > 0.6)
                    {
                        if (AGC8 < 57)
                            AGC8 += 6;
                        else
                            AGC8 = 63;
                    }

                    Array.Clear(send, 0, 1000);
                    send[0] = 0xfd;
                    send[1] = 0xb1;
                    send[2] = 0x85;
                    send[3] = 0x40;
                    send[4] = 0xC;
                    send[5] = 0x0;
                    send[6] = 30;
                    send[7] = 8;
                    send[8] = 0;
                    send[9] = 0;
                    send[10] = 0x7B;
                    send[11] = 0x3F;
                    send[12] = 0x37;
                    send[13] = 0x31;
                    send[14] = (byte)(48 + first);
                    send[15] = (byte)(48 + second);
                    send[16] = (byte)(48 + third);
                    send[17] = 0x7D;
                    send[18] = 0xae;
                    send[19] = 0x86;
                    UpSend(send, 20, 0);
                    Array.Clear(send, 0, 20);
                    //Delay(waittime);
                }
                else AGC8 = 63;
            }

        }
    }
}
