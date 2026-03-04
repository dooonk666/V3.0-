// pch.cpp: 与预编译标头对应的源文件

#include "pch.h"

// 当使用预编译的头时，需要使用此源文件，编译才能成功。
#include <mmsystem.h>
#include <WinSock2.h>
#include <WS2tcpip.h>
#include <vector>
#include <process.h>
#include <math.h>
#include <string>
#include <iostream>
#include "DataQueue.h"
#include <fstream>
#include <stdlib.h>
#include <time.h>
#include<iostream>
#include<ctime>
#include<sstream>

using namespace std;
#pragma comment(lib, "ws2_32.lib")

#define MAX_DATA_LENGTH 65536        // 最大数据包长度
#define COMPLETE_DATA_LENGTH 500000  // 完整数据（拼接后的数据）的最大长度
#define QUEUE_SIZE 30                // 队列长度

UINT connectThreadID[CONNECT_COUNT];    // 通信线程的线程ID的数组
UINT takeDataThreadID[CONNECT_COUNT];   // 队列取数的线程ID的数组

SockInfo sockInfos[CONNECT_COUNT];       // 套接字结构体数组

SOCKET sock[CONNECT_COUNT];              // 套接字数组 每个客户端对应一个套接字
sockaddr_in sockAddrIn[CONNECT_COUNT];   // 网络通信结构体
int port[CONNECT_COUNT] = { 0 };         // 端口数组

char destinationIP[CONNECT_COUNT][128] = {};   // 目标IP地址
bool endFlag[CONNECT_COUNT] = { false };       // 是否退出

HANDLE connectThread[CONNECT_COUNT] = { NULL };   // 通信的线程数组
HANDLE takeDataThread[CONNECT_COUNT] = { NULL };  // 队列取数的线程数组
HANDLE takeDataEvent[CONNECT_COUNT] = { NULL };   // 取数据的事件

DataQueue* queue[CONNECT_COUNT] = { NULL };       // 队列

// 方法
unsigned __stdcall establishConnectThread(void* parameter);
unsigned __stdcall getDataThread(void* parameter);

// Socket初始化
int StartSocket(int index, int clientPort)
{
	// 初始化winsock2.DLL
	WSADATA wsaData;
	WORD wVersionRequested = MAKEWORD(2, 2);
	if (WSAStartup(wVersionRequested, &wsaData) != 0)
	{
		cout << "加载winsock.dll失败！" << endl;
		return -1;
	}
	if (LOBYTE(wsaData.wVersion) != 2 || HIBYTE(wsaData.wVersion) != 2)
	{
		WSACleanup();
		return -1;
	}
	// 创建套接字
	if ((sock[index] = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP)) == SOCKET_ERROR)
	{
		cout << "创建套接字失败！错误代码：" << WSAGetLastError() << endl;
		WSACleanup();
		return -1;
	}
	cout << "clientPort = " << clientPort << endl;
	// 客户端本地IP地址和端口
	sockaddr_in addrClient;
	memset(&addrClient, 0, sizeof(addrClient));
	addrClient.sin_family = AF_INET;

	// 客户端IP地址
	//addrClient.sin_addr.S_un.S_addr = inet_addr("127.0.0.1");

	//inet_pton(AF_INET,"127.0.0.1",&addrClient.sin_addr);
	// 客户端本地端口
	// 改动：自动分配端口
	//addrClient.sin_port = htons(clientPort);
	// 客户端绑定
	int flag = bind(sock[index], (SOCKADDR*)&addrClient, sizeof(sockaddr_in));
	if (flag != 0)
	{
		closesocket(sock[index]);
		cout << "客户端绑定失败! 错误代码" << WSAGetLastError() << endl;
		return -2;
	}
	// 连接服务器
	sockAddrIn[index].sin_family = AF_INET;
	sockAddrIn[index].sin_port = htons(port[index]);
		/*sin_family：传输地址的地址系列。 此成员应始终设置为AF_INET。
		sin_port：传输协议端口号。
		sin_addr：包含 IPv4 传输地址的 IN_ADDR 结构。*/
	inet_pton(AF_INET, destinationIP[index], &sockAddrIn[index].sin_addr);
	/*inet_pton:
	将 IPv4 或 IPv6 Internet 网络地址转换为其数字二进制形式
	[in]	pszAddrString：	指向 以 NULL 结尾的字符串的指针，其中包含要转换为数字二进制形式的 IP 地址的文本表示形式。
	[out]	pAddrBuf:	指向用于存储 IP 地址的数字二进制表示形式的缓冲区的指针。 IP 地址按网络字节顺序返回。*/
	return 0;
}

// C#调用入口函数  GetData是结构体  ip：IP地址   serverPort：服务端 端口号  clientPort：客户端 端口号
extern "C" __declspec(dllexport) int __stdcall StartResolve(GetData gData, char* ip, int serverPort, int clientPort) {
	// 服务端端口号商定为：10  客户端端口号商定为：10000,10001,10002,10003,10004,10005,10006,10007  现在通过 clientPort - serverPort 获得第几个通道 下标是从0开始
	//int index = clientPort - serverPort - 9990;
	int index = 0;  //写死为0固定的,需改动区域1
	// ip格式：127.0.0.1   同1个IP 8个端口

	endFlag[index] = false;
	getData[index] = gData;
	// 设置IP和端口
	memset(destinationIP[index], 0, sizeof(destinationIP[index]));
	memcpy(destinationIP[index], ip, strlen(ip));
	port[index] = serverPort; //服务器端口
	// 创建套接字Sock
	if (StartSocket(index, clientPort) != 0)
	{
		cout << "创建套接字失败！错误代码：" << WSAGetLastError() << endl;
		WSACleanup();
		return -3;
	}

	bool connected = false;
	int len = sizeof(sockaddr_in);
	// connect(sock_client, (SOCKADDR*)&addr, len)   若成功返回值为0   返回值为-1 则连接失败  
	int val = connect(sock[index], (SOCKADDR*)&sockAddrIn[index], len);
	if (val < 0)
	{
		cout << "建立连接失败！错误代码：" << WSAGetLastError() << endl;
		return -2;
	}

	// 初始化队列
	queue[index] = new DataQueue(QUEUE_SIZE, MAX_DATA_LENGTH);
	queue[index]->InitQuene();
	// 初始化事件：自动  初始状态为无信号
	if (takeDataEvent[index] == NULL) {
		takeDataEvent[index] = CreateEvent(NULL, FALSE, FALSE, NULL);
		/*
		CreateEvent(W)如果尝试使用同一类型的对象使用的名称创建对象，函数会成功，返回现有对象的句柄
		[in, optional] lpEventAttributes：指向 SECURITY_ATTRIBUTES 结构的指针。 如果此参数为 NULL，则子进程无法继承句柄。结构的 lpSecurityDescriptor 成员为新事件指定 
			安全描述符 。 如果 lpEventAttributes 为 NULL，则该事件将获取默认的安全描述符。 事件的默认安全描述符中的 ACL 来自创建者的主要或模拟令牌。
		[in] bManualReset：如果此参数为 TRUE，该函数将创建一个手动重置事件对象，该对象需要使用 ResetEvent 函数将事件状态设置为非对齐状态。 如果此参数为 FALSE，该函数
			将创建自动重置事件对象，系统会在释放单个等待线程后自动将事件状态重置为非对齐状态。
		[in] bInitialState：如果此参数为 TRUE，则会发出事件对象的初始状态; 否则，它未对齐。
		[in, optional] lpName：事件对象的名称。 名称限制为 MAX_PATH 个字符。 名称比较区分大小写。

		如果 lpName 与现有命名事件对象的名称匹配，此函数将请求 EVENT_ALL_ACCESS 访问权限。 在这种情况下， bManualReset 和 bInitialState 参数将被忽略，因为它们已被创建
		过程设置。 如果 lpEventAttributes 参数不为 NULL，则确定是否可以继承句柄，但忽略其安全描述符成员。
		如果 lpName 为 NULL，则创建事件对象时没有名称。
		如果 lpName 与同一命名空间中另一种对象的名称匹配， (例如现有的信号灯、互斥体、可等待计时器、作业或文件映射对象) ，则函数将失败， GetLastError 函数返回 
		ERROR_INVALID_HANDLE。 发生这种情况是因为这些对象共享相同的命名空间。
		*/
		if (takeDataEvent[index] == NULL) {
			return -1;
		}
	}

	sockInfos[index].sock = sock[index];
	// 传递数组下标
	sockInfos[index].index = index;

	connectThread[index] = (HANDLE)_beginthreadex(NULL, 0, establishConnectThread, &sockInfos[index], 0, &connectThreadID[index]);
	/*
	* 用于创建线程，成功返回句柄，失败返回0
	* void *security：		安全属性， 为NULL时表示默认安全性
	* unsigned stack_size：	线程的堆栈大小， 一般默认为0
	* unsigned(_stdcall *start_address)(void *)：	所要启动的线程函数
	* void *argilist：		线程函数的参数， 是一个void*类型， 传递多个参数时用结构体
	* unsigned initflag：	新线程的初始状态，0表示立即执行
	* CREATE_SUSPENDED：	表示创建之后挂起
	* unsigned *threaddr：  用来接收线程ID
	*/
	cout << "第 " << index << " 个通信线程 " << "通信线程ID ThreadID = " << &connectThreadID[index] << endl;

	takeDataThread[index] = (HANDLE)_beginthreadex(NULL, 0, getDataThread, &sockInfos[index], 0, &takeDataThreadID[index]);
	cout << "第 " << index << " 个队列取数线程 " << "队列取数线程ID ThreadID = " << &takeDataThreadID[index] << endl;
	return 0;
}

//10进制转16
string DecIntToHexStr(int num)
{
	string str;
	int Temp = num / 16;
	int left = num % 16;
	if (Temp > 0)
		str += DecIntToHexStr(Temp);
	if (left < 10)
		str += (left + '0');
	else
		str += ('A' + left - 10);
	return str;
}


//FILE* fpc = fopen("D:\\A.265", "wb");
// 线程通讯部分  
unsigned __stdcall establishConnectThread(void* parameter)
{
	SockInfo* pinfo = (SockInfo*)parameter;
	int index = pinfo->index;
	// 接收客户端数据
	BYTE* recvData = new BYTE[MAX_DATA_LENGTH];
	int msg = 0;
	cout << "成功和" << sock << "建立连接！" << endl;
	while (!endFlag[index])
	{
		cout << "进来while循环" << endl;

		// 接收设备的数据
		int ret = recv(sock[index], (char*)recvData, MAX_DATA_LENGTH, 0);

		//存recvData
		//ofstream outfile("C:\\Users\\lenovo\\Desktop\\recv.txt", ios::in | ios::out|ios::binary);
		//if (!outfile.is_open())
		//{
		//	cout << " the file open fail" << endl;exit(1);
		//}
		//
		//for (int i = 0;i < ret;i++)
		//{
		//	outfile << DecIntToHexStr((int)recvData[i]) << " ";
		//	//outfile << (int)recvData[i] << " ";
		//}
		//outfile.close();
		
		/*fwrite(recvData, 1, ret, fpc);
		fflush(fpc);*/
		msg = WSAGetLastError();
		cout << "接收数据的长度 ret = " << ret << endl;
		cout << "错误代码 msg = " << msg << endl;
		if (ret > 0) {
			// 放入数据队列  
			queue[index]->EnQueue(recvData, ret);
			// 激活事件 通知线程去队列中取数据   SetEvent(Event);
			SetEvent(takeDataEvent[index]);
		}

		if (ret == SOCKET_ERROR) {
			//尝试10次重新连接
			for (int i = 0; i < 10; i++) {
				if (!endFlag[index]) {
					if (sock[index] != NULL) {
						closesocket(sock[index]);
						sock[index] = NULL;
					}
					// 重新建立连接
					sock[index] = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
					/*
					* socket函数接受3个参数.第一个参数(af)指定地址族,对于TCP/IP协议的套接字,它只能是AF_INET(也可以写成PF_INET);
					第二个参数(type)指定Socket类型,对于1.1版本的Socket,他只支持两种类型的套接字,SOCKE_STREAM指定产生流式套接字,SOCK_DGRAM产生数据报套接字;
					第三个参数(protocol)是与特定的地址家族相关的协议,如果指定为0,那么系统就会根据地址格式和套接类别,自动选择一个合适的协议.
					如果socket函数调用成功,他就会返回一个新的socket数据类型的套接字描述符;如果调用失败,这个函数返回一个INVALID_SOCKET值,
					错误信息可以通过WSAGetLastError函数返回.
					*/
					if (connect(sock[index], (SOCKADDR*)&sockAddrIn[index], sizeof(sockaddr_in)) == 0) {
						break;
					}
					else {
						Sleep(1000);
					}
				}
				else {
					break;
				}
			}
		}
		//if (ret == SOCKET_ERROR || ret == 0)
		//{
		//	cout << sock << "断开了连接！" << endl;
		//	break;
		//}
	}
	// 释放BYTE数组空间
	delete[] recvData;
	recvData = NULL;
	return 0;
}

// 从队列获取数据
unsigned __stdcall getDataThread(void* parameter) {
	SockInfo* pinfo = (SockInfo*)parameter;
	SOCKET sock = pinfo->sock;
	int index = pinfo->index;
	// 用于出队列接收数据
	BYTE* outData = new BYTE[MAX_DATA_LENGTH];
	// 处理和拼接之后的数据
	BYTE* result = new BYTE[COMPLETE_DATA_LENGTH];
	BYTE* resultAD = new BYTE[COMPLETE_DATA_LENGTH];
	int dataLength = 0;
	// 是否拼接标记位  flag = 1 表示需要拼接
	int flag = 0; 
	int flagAD = 0;
	// 需要拼接的数组下标位置
	int mergePos = 0; 
	int mergePosAD = 0;
	// 字节长度
	int byteSize = 0;
	int byteSizeAD = 0;

	////新建txt文档加时间戳
	//time_t currentTime = time(NULL);
	//char chCurrentTime[256];
	//strftime(chCurrentTime, sizeof(chCurrentTime), "%Y%m%d %H%M%S", localtime(&currentTime));
	//string stCurrentTime = chCurrentTime;
	//string filename = "data" + stCurrentTime + ".txt";

	ostringstream number;
	const time_t t = time(NULL);
	struct tm systemtime;
	localtime_s(&systemtime, &t);
	//年
	number << 1900 + systemtime.tm_year;


	//月
	if (systemtime.tm_mon < 10)
	{
		number << 0;
	}
	number << systemtime.tm_mon + 1;
	//日
	if (systemtime.tm_mday < 10)
	{
		number << 0;
	}
	number << systemtime.tm_mday;
	//时
	if (systemtime.tm_hour < 10)
	{
		number << 0;
	}
	number << systemtime.tm_hour;
	//分
	if (systemtime.tm_min < 10)
	{
		number << 0;
	}
	number << systemtime.tm_min;
	//秒
	if (systemtime.tm_sec < 10)
	{
		number << 0;
	}
	number << systemtime.tm_sec;
	string stCurrentTime = number.str();
	string filename = "data" + stCurrentTime + ".txt";


	while (!endFlag[index]) {

		// 阻塞等待激活
		WaitForSingleObject(takeDataEvent[index], INFINITE);
		
		cout << "取数据的线程被激活" << endl;
		cout << "队列的长度为：" << queue[index]->GetLength() << endl;
		//OutputDebugString(L"在调试窗口输出调试信息\n");
		if (queue[index]->GetLength() > 0) {
			while (queue[index]->GetLength() != 0) {
				queue[index]->DeQueue(outData, dataLength);
				outData[0];
				cout << "队头的数据长度 dataLength = " << dataLength << endl;

				// 判断数据帧
				if (outData[0] == 0xfd&& outData[1] == 0xb1&&outData[2] == 0x85&& outData[3] == 0x41
					&& outData[4] == 0x83 && outData[5] == 0x00 && outData[137] == 0xae && outData[138] == 0x86)
				{
					memcpy(result, &outData[6], 131);
					result[3] = '\0';
					getData[index](result, 131, index + 1);
				}
			}
		}
	}
	// 释放BYTE数组空间
	delete[] outData;
	outData = NULL;
	delete[] result;
	result = NULL;
	return 0;
}

// 接收C#端发送的指令 转发给设备  C#发送的index范围:0-7   C++的实际下标范围:0-7   
extern "C" __declspec(dllexport) int __stdcall UpDataSend(char* command, int index)
{
	//BYTE* data = new BYTE[1000];
	if (sock[index] == NULL)
	{
		cout << "套接字为空 无法发送" << endl;
		return -1;
	}
	else {
		int len = strlen(command);
		//BYTE* data = new BYTE[1000];
		char* data = new char[1000];
		// 字符串转成字节
		for (int i = 0; i < len; i++) {
			memcpy(&data[i], &command[i], 4);
		}
		data[len] = '\0';

		// 给设备发送C#的指令

		//int size = send(sock[index - 1], (char*)data, len, 0);
		int size = send(sock[index], (char*)data, len, 0);
		//警告0：BYTE指针强制类型转换为char*
		if (size == SOCKET_ERROR || size == 0)
		{
			cout << "发送信息失败！错误代码：" << WSAGetLastError() << endl;
			delete[] data;
			return -2;
		}
		else {
			cout << "信息发送成功！" << endl;
			delete[] data;
			return 0;
		}
		/*delete[] data;*/
	}

}

extern "C" __declspec(dllexport) int __stdcall UpSend(BYTE * mdata,int len, int index)
{
	if (sock[index] == NULL)
	{
		cout << "套接字为空 无法发送" << endl;
		return -1;
	}
	else {
		// 给设备发送C#的指令
		int size = send(sock[index], (const char*)mdata, len, 0);
		if (size == SOCKET_ERROR || size == 0)
		{
			cout << "发送信息失败！错误代码：" << WSAGetLastError() << endl;
			/*delete[] data;*/
			return -2;
		}
		else {
			cout << "信息发送成功！" << endl;
			/*delete[] data;*/
			return 0;
		}
	}
}



void CloseSocket(int index)
{
	if (sock[index] != NULL)
	{
		closesocket(sock[index]);
		sock[index] = NULL;
	}
	WSACleanup();
	cout << "sock[" << index << "]" << "套接字 关闭成功" << endl;
}



void CleanQuene(int index)
{
	// 验证下标是否合法
	if (index >= 0 && index < CONNECT_COUNT && queue[index] != NULL) {
		// 能调用到队列的析构函数吗
		delete queue[index];
		queue[index] = NULL;
		cout << "queue[" << index << "]" << "队列 清理成功" << endl;
	}
}

void CleanSockInfo(int index) {
	delete[]sockInfos[index].command;
	sockInfos[index].command = NULL;
}

void CleanThread(int index) {
	DWORD exitCode = 0;
	// 关闭通信线程
	GetExitCodeThread(connectThread[index], &exitCode);
	if (exitCode == STILL_ACTIVE)
	{
		TerminateThread(connectThread[index], 0);
		CloseHandle(connectThread[index]);
		connectThread[index] = NULL;
	}
	exitCode = 0;
	// 关闭队列取数线程
	GetExitCodeThread(takeDataThread[index], &exitCode);
	if (exitCode == STILL_ACTIVE)
	{
		TerminateThread(takeDataThread[index], 0);
		CloseHandle(takeDataThread[index]);
		takeDataThread[index] = NULL;
	}
}

// 清理内存
extern "C" __declspec(dllexport) int __stdcall CleanMemory(int index) {
	//int* i = (int*)index; //传值0-7
	//char* i = index;
	//是否退出的标志位
	/*endFlag[*i] = true;
	CloseSocket(*i);
	CleanQuene(*i);
	CleanThread(*i);
	CleanSockInfo(*i);*/
	int i = index;
	endFlag[i] = true;
	CloseSocket(i);
	CleanQuene(i);
	CleanThread(i);
	CleanSockInfo(i);
	return 0;
}



//
//
//
//
//
//
//瑞利衰落

void kifft(int n, int k, double pr[], double pi[], double fr[], double fi[])
{
	int it, m, is, i, j, nv, l0;
	double p, q, s, vr, vi, poddr, poddi;

	for (i = 0; i < n; i++)	// 取共轭
	{
		pi[i] = -pi[i];
	}

	for (it = 0; it <= n - 1; it++)  //将pr[0]和pi[0]循环赋值给fr[]和fi[]
	{
		m = it;
		is = 0;
		for (i = 0; i <= k - 1; i++)
		{
			j = m / 2;
			is = 2 * is + (m - 2 * j);
			m = j;
		}
		fr[it] = pr[is];
		fi[it] = pi[is];
	}
	pr[0] = 1.0;
	pi[0] = 0.0;
	p = 6.283185306 / (1.0 * n);
	pr[1] = cos(p); //将w=e^-j2pi/n用欧拉公式表示
	pi[1] = -sin(p);

	for (i = 2; i <= n - 1; i++)  //计算pr[]
	{
		p = pr[i - 1] * pr[1];
		q = pi[i - 1] * pi[1];
		s = (pr[i - 1] + pi[i - 1]) * (pr[1] + pi[1]);
		pr[i] = p - q; pi[i] = s - p - q;
	}
	for (it = 0; it <= n - 2; it = it + 2)
	{
		vr = fr[it];
		vi = fi[it];
		fr[it] = vr + fr[it + 1];
		fi[it] = vi + fi[it + 1];
		fr[it + 1] = vr - fr[it + 1];
		fi[it + 1] = vi - fi[it + 1];
	}
	m = n / 2;
	nv = 2;
	for (l0 = k - 2; l0 >= 0; l0--) //蝴蝶操作
	{
		m = m / 2;
		nv = 2 * nv;
		for (it = 0; it <= (m - 1) * nv; it = it + nv)
			for (j = 0; j <= (nv / 2) - 1; j++)
			{
				p = pr[m * j] * fr[it + j + nv / 2];
				q = pi[m * j] * fi[it + j + nv / 2];
				s = pr[m * j] + pi[m * j];
				s = s * (fr[it + j + nv / 2] + fi[it + j + nv / 2]);
				poddr = p - q;
				poddi = s - p - q;
				fr[it + j + nv / 2] = fr[it + j] - poddr;
				fi[it + j + nv / 2] = fi[it + j] - poddi;
				fr[it + j] = fr[it + j] + poddr;
				fi[it + j] = fi[it + j] + poddi;
			}
	}

	for (i = 0; i < n; i++)	// 取共轭
	{
		fr[i] = fr[i] / n;
		fi[i] = -fi[i] / n;
	}

	for (i = 0; i <= n - 1; i++)
	{
		pr[i] = sqrt(fr[i] * fr[i] + fi[i] * fi[i]);  //幅值计算
	}
	return;
}

void kfft(int n, int k, double pr[], double pi[], double fr[], double fi[])

{
	int it, m, is, i, j, nv, l0;
	double p, q, s, vr, vi, poddr, poddi;
	for (it = 0; it <= n - 1; it++)  //将pr[0]和pi[0]循环赋值给fr[]和fi[]
	{
		m = it;
		is = 0;
		for (i = 0; i <= k - 1; i++)
		{
			j = m / 2;
			is = 2 * is + (m - 2 * j);
			m = j;
		}
		fr[it] = pr[is];
		fi[it] = pi[is];
	}
	pr[0] = 1.0;
	pi[0] = 0.0;
	p = 6.283185306 / (1.0 * n);
	pr[1] = cos(p); //将w=e^-j2pi/n用欧拉公式表示
	pi[1] = -sin(p);

	for (i = 2; i <= n - 1; i++)  //计算pr[]
	{
		p = pr[i - 1] * pr[1];
		q = pi[i - 1] * pi[1];
		s = (pr[i - 1] + pi[i - 1]) * (pr[1] + pi[1]);
		pr[i] = p - q; pi[i] = s - p - q;
	}
	for (it = 0; it <= n - 2; it = it + 2)
	{
		vr = fr[it];
		vi = fi[it];
		fr[it] = vr + fr[it + 1];
		fi[it] = vi + fi[it + 1];
		fr[it + 1] = vr - fr[it + 1];
		fi[it + 1] = vi - fi[it + 1];
	}
	m = n / 2;
	nv = 2;
	for (l0 = k - 2; l0 >= 0; l0--) //蝴蝶操作
	{
		m = m / 2;
		nv = 2 * nv;
		for (it = 0; it <= (m - 1) * nv; it = it + nv)
			for (j = 0; j <= (nv / 2) - 1; j++)
			{
				p = pr[m * j] * fr[it + j + nv / 2];
				q = pi[m * j] * fi[it + j + nv / 2];
				s = pr[m * j] + pi[m * j];
				s = s * (fr[it + j + nv / 2] + fi[it + j + nv / 2]);
				poddr = p - q;
				poddi = s - p - q;
				fr[it + j + nv / 2] = fr[it + j] - poddr;
				fi[it + j + nv / 2] = fi[it + j] - poddi;
				fr[it + j] = fr[it + j] + poddr;
				fi[it + j] = fi[it + j] + poddi;
			}
	}
	for (i = 0; i <= n - 1; i++)
	{
		pr[i] = sqrt(fr[i] * fr[i] + fi[i] * fi[i]);  //幅值计算
	}
	return;
}






//功能：生成指定类型和通带大小的多普勒谱
//type：谱型
//fm：通带比例，小于1
//gauss_sigma：高斯谱的sigma/fd，决定高斯谱的胖瘦
// 
// 
//ftn[]：结果 长度1024
void Doppler_PSD_function(int type, float fm, float gauss_sigma, float ftn[])
{

	int Nfft = 1024;
	float f_axis[1024];
	float ftn0[1024];

	for (int i = 0; i < Nfft; i++) {
		ftn0[i] = 1;
	}

	//生成f_axis为 -1 ~ 1
	float tmp = -1;
	f_axis[0] = tmp;
	for (int i = 1; i < Nfft; i++) {
		tmp = tmp + 2 / (float)(Nfft - 1);
		f_axis[i] = tmp;
	}


	int tmp2 = 0;
	//float gauss_sigma = 0.5;    /////////////////////////////////////////////////////////////////////////////////////高斯谱的sigma

	switch (type) {
	case 0:
		break;
	case 1:  //SUI谱
		for (int i = 0; i < Nfft; i++) {
			//0.785*f^4-1.72*f^2+1;
			ftn0[i] = 0.785 * f_axis[i] * f_axis[i] * f_axis[i] * f_axis[i] - 1.72 * f_axis[i] * f_axis[i] + 1;
		}
		break;
	case 2: //经典谱
		for (int i = 0; i < Nfft; i++) {
			//S(f) = 1 / (sqrt(1 - f0. ^ 2)), | f0 | < 1
			ftn0[i] = 1 / sqrt(1 + 0.000001 - f_axis[i] * f_axis[i]);
		}
		break;

	case 3://三角谱


		for (int i = 0; i < Nfft / 2; i++) {
			ftn0[i] = tmp2;
			tmp2 = tmp2 == 511 ? 511 : tmp2 + 1;
		}
		for (int i = Nfft / 2; i < Nfft - 1; i++) {
			ftn0[i] = tmp2;
			tmp2 = tmp2 - 1;
		}
		break;

	case 4:  //高斯谱
		for (int i = 0; i < Nfft; i++) {


			ftn0[i] = exp(-f_axis[i] * f_axis[i] / (2 * gauss_sigma * gauss_sigma));



		}
		break;


	}

	//按通带大小将ftn0下采样
	int fm_reci;
	fm_reci = int(1 / fm);
	int N_passband;
	N_passband = int(1024 * fm) + 1;  //通带有几个点

	float ftn1[1024];  //前（N_passband+1）个数
	int index;
	for (int i = 0; i < N_passband; i++) {
		index = i * fm_reci;
		ftn1[i] = ftn0[index];
	}

	int N_left_half, N_right_half;
	N_left_half = N_passband / 2;//向下取整  //左半边(放到高频)
	N_right_half = N_passband - N_left_half; //右半边(放到低频)

	//数组先全赋0
	for (int i = 0; i < 1024; i++) {
		ftn[i] = 0;
	}

	// 
	for (int i = 0; i < N_left_half; i++) {
		ftn[1024 - N_left_half + i] = ftn1[i];  //左半边赋给尾部
	}
	for (int i = 0; i < N_right_half; i++) {
		ftn[i] = ftn1[N_left_half + i];      //赋给前部
	}


}



//功能：窗函数法生成FIR系数，长度512  （从1024点的ifft截）
//type：谱
//bandwidth：通带比例，小于1
//gauss_sigma：高斯谱的sigma/fd，决定高斯谱的胖瘦
// 
//my_win_FIR_coe[]：结果，512点FIR系数
void gen_window_FIR(int type, float bandwidth, float gauss_sigma, float my_win_FIR_coe[]) {

	float fx[1024];
	//得到指定的理想谱
	Doppler_PSD_function(type, bandwidth, gauss_sigma, fx);

	//PSD 开方
	for (int i = 0; i < 1024; i++) {
		fx[i] = sqrt(fx[i]);       ////////////////////////////////////////////
	}

	//准备ifft
	double pr[1024], pi[1024];
	double fr[1024], fi[1024];   //ifft结果
	for (int i = 0; i < 1024; i++) {
		pr[i] = fx[i];
		pi[i] = 0;
	}

	//ifft
	kifft(1024, 10, pr, pi, fr, fi);

	float fx_time_I[1024], fx_time_Q[1024];
	//ifftshift
	for (int i = 0; i < 512; i++) {
		fx_time_I[512 + i] = fr[i];
		//fx_time_Q[512 + i] = fi[i];

		fx_time_I[i] = fr[512 + i];
		//fx_time_Q[i] = fi[512+i];

	}

	//截取中间512点
	float fx_time_I2[512], fx_time_Q2[512];
	for (int i = 0; i < 512; i++) {
		fx_time_I2[i] = fx_time_I[256 + i];
		//fx_time_Q2[i] = fx_time_Q[256 + i];
	}

	//制作汉明窗
	float a0 = 0.53836;
	float hamming_window[1024];
	for (int i = 0; i < 512; i++) {
		hamming_window[i] = a0 - (1 - a0) * cos(2 * 3.1415926536 * i / 512);
	}

	//乘汉明窗  //只取实部作为滤波器系数（本来共轭对称的序列做ifft也没虚部）
	for (int i = 0; i < 512; i++) {
		my_win_FIR_coe[i] = fx_time_I2[i] * hamming_window[i];
	}

	//对能量归一化
	float sum_squares = 0;
	float sqrt_sum_squares;
	for (int i = 0; i < 512; i++) {
		sum_squares = sum_squares + my_win_FIR_coe[i] * my_win_FIR_coe[i];

	}
	sqrt_sum_squares = sqrt(sum_squares);

	for (int i = 0; i < 512; i++) {
		my_win_FIR_coe[i] = my_win_FIR_coe[i] / sqrt_sum_squares;
	}



}


//变量说明：
//type：谱型 0-flat 1-SUI谱 2-Jakes经典 3-三角 4-高斯
//bandwidth：通带比例，小于1
//gauss_sigma：高斯谱的sigma/fd，决定高斯谱的胖瘦
// 
// 
//filter_coe_fixed[] 返回结果，I0,Q0,I1,Q1,....I255,Q255  signed 10位定点

//void gen_freq_domin_filter(int type, float bandwidth, float gauss_sigma, int filter_coe_fixed[]) {
extern "C" __declspec(dllexport) int __stdcall gen_freq_domin_filter(int type, float bandwidth, float gauss_sigma, int* filter_coe_fixed) {
	float win_FIR_coe[512];
	gen_window_FIR(type, bandwidth, gauss_sigma, win_FIR_coe);

	//准备fft
	double pr[1024], pi[1024];
	double fr[1024], fi[1024];   //fft结果
	for (int i = 0; i < 512; i++) {
		pr[i] = win_FIR_coe[i];
		pi[i] = 0;
	}
	for (int i = 512; i < 1024; i++) {
		pr[i] = 0;     //补0
		pi[i] = 0;
	}


	//fft
	kfft(1024, 10, pr, pi, fr, fi);

	//定点化
	int PSD_part_I[256], PSD_part_Q[256];

	//只取首尾共256个，其它默认0
	for (int i = 0; i < 128; i++) {    //0~127
		PSD_part_I[i] = round(fr[i] * 1024);    //10位定点
		PSD_part_Q[i] = round(fi[i] * 1024);
		/*
		//负数转为补码
		if (PSD_part_I[i] < 0) {
			PSD_part_I[i] = 65536 + PSD_part_I[i];
		}
		if (PSD_part_Q[i] < 0) {
			PSD_part_Q[i] = 65536 + PSD_part_Q[i];
		}
		*/

	}
	for (int i = 0; i < 128; i++) {    //128~255
		PSD_part_I[i + 128] = round(fr[i + 896] * 1024);    //10位定点
		PSD_part_Q[i + 128] = round(fi[i + 896] * 1024);
		/*
		//负数转为补码
		if (PSD_part_I[i + 128] < 0) {
			PSD_part_I[i + 128] = 65536 + PSD_part_I[i + 128];
		}
		if (PSD_part_Q[i + 128] < 0) {
			PSD_part_Q[i + 128] = 65536 + PSD_part_Q[i + 128];
		}
		*/
	}

	//转为I0,Q0,I1,Q1,....I255,Q255
	for (int i = 0; i < 256; i++) {
		filter_coe_fixed[2 * i] = PSD_part_I[i];
		filter_coe_fixed[2 * i + 1] = PSD_part_Q[i];
	}

	return 0;
}



























