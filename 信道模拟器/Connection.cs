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
    public partial class Connection : Skin_VS_Dark
    {
        public delegate void TransfDelegate(string ip, string serverPort, string clientPort);
        public delegate void CloseSever(int index);  //断开客户端的连接
        public event TransfDelegate TransfEvent;
        public event CloseSever CloseEvent;

        public byte[] send = new byte[150];
        [DllImport("MainDll.dll", CharSet = CharSet.Ansi)]
        private static extern int UpSend(byte[] data, int len, int index);

        public Connection()
        {
            InitializeComponent();
        }

        //public int waittime = 300;
        //非独占性延时函数,延时过时中界面仍可响应消息
        public static void Delay(int milliSecond)
        {
            int start = Environment.TickCount;
            while (Math.Abs(Environment.TickCount - start) < milliSecond)
            {
                Application.DoEvents();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "断开")
            {
                button1.Text = "连接";
                int nclientport = 0; //关闭第几个客户端
                CloseEvent(nclientport);
                MessageBox.Show("断开连接");
                this.Close(); //点之后该界面关闭
            }
            else
            {
                button1.Text = "断开";
                TransfEvent(textBox_ip.Text, textBox_serverport.Text, textBox_clientport.Text);


                //参数复位
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0x5;
                //send[5] = 0x0;
                //send[6] = 13;
                //send[7] = 1;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 1;
                //send[11] = 0xae;
                //send[12] = 0x86;
                //UpSend(send, 13, 0);
                //Array.Clear(send, 0, 13);

                Array.Clear(send, 0, 13);
                send[0] = 0xfd;
                send[1] = 0xb1;
                send[2] = 0x85;
                send[3] = 0x40;
                send[4] = 0x5;
                send[5] = 0x0;
                send[6] = 14;
                send[7] = 1;
                send[8] = 0;
                send[9] = 0;
                send[10] = 0x01;
                send[11] = 0xae;
                send[12] = 0x86;
                UpSend(send, 13, 0);
                Array.Clear(send, 0, 13);

                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0x60;
                //send[5] = 0x0;

                //for (int i = 0; i < 8; i++)
                //{
                //    send[6 + i * 12] = 30;
                //    send[7 + i * 12] = 8;
                //    send[8 + i * 12] = 0;
                //    send[9 + i * 12] = 0;
                //    send[10 + i * 12] = 0x7B;
                //    send[11 + i * 12] = 0x3F;
                //    send[12 + i * 12] = (byte)(48 + i);
                //    send[13 + i * 12] = 0x31;
                //    send[14 + i * 12] = 0x30;
                //    send[15 + i * 12] = 0x36;
                //    send[16 + i * 12] = 0x30;
                //    send[17 + i * 12] = 0x7D;
                //}

                //send[102] = 0xae;
                //send[103] = 0x86;
                //UpSend(send, 104, 0);
                //Array.Clear(send, 0, 104);

                //Loading loading = new Loading();
                //loading.Show();

                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x30;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x31;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x32;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x33;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x34;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x35;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x36;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //Delay(waittime);
                //send[0] = 0xfd;
                //send[1] = 0xb1;
                //send[2] = 0x85;
                //send[3] = 0x40;
                //send[4] = 0xC;
                //send[5] = 0x0;
                //send[6] = 30;
                //send[7] = 8;
                //send[8] = 0;
                //send[9] = 0;
                //send[10] = 0x7B;
                //send[11] = 0x3F;
                //send[12] = 0x37;
                //send[13] = 0x31;
                //send[14] = 0x31;
                //send[15] = 0x32;
                //send[16] = 0x36;
                //send[17] = 0x7D;
                //send[18] = 0xae;
                //send[19] = 0x86;

                //UpSend(send, 20, 0);
                //Array.Clear(send, 0, 20);

                //loading.Close();
            }
        }
    }
}
