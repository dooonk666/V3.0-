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
using namespace std;
#pragma comment(lib, "ws2_32.lib")

#define MAX_DATA_LENGTH 65536        // 最大数据包长度
#define COMPLETE_DATA_LENGTH 200000  // 完整数据（拼接后的数据）的最大长度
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
unsigned __stdcall CleanMemory(void* index);

// Socket初始化
int StartSocket(int index)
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
	// 连接服务器
	sockAddrIn[index].sin_family = AF_INET;
	sockAddrIn[index].sin_port = htons(port[index]);
	inet_pton(AF_INET, "127.0.0.1", &sockAddrIn[index].sin_addr);
	return 0;
}

// C#调用入口函数  GetData是结构体  ip：IP地址   nPort：端口
extern "C" __declspec(dllexport) int __stdcall StartResolve(GetData gData, char* ip, int nPort) {
	// 传值index   商定如何传值index
	int index = 0;

	// ip格式：127.0.0.1   同1个IP 8个端口
	endFlag[index] = false;
	getData[index] = gData;
	// 设置IP和端口
	memset(destinationIP[index], 0, sizeof(destinationIP[index]));
	memcpy(destinationIP[index], ip, strlen(ip));
	port[index] = nPort;
	// 创建套接字Sock
	if (StartSocket(index) != 0)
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
		cout << "接收信息失败！错误代码：" << WSAGetLastError() << endl;
	}

	// 初始化队列
	queue[index] = new DataQueue(QUEUE_SIZE, MAX_DATA_LENGTH);
	queue[index]->InitQuene();
	// 初始化事件：自动  初始状态为无信号
	if (takeDataEvent[index] == NULL) {
		takeDataEvent[index] = CreateEvent(NULL, FALSE, FALSE, NULL);
		if (takeDataEvent[index] == NULL) {
			return -1;
		}
	}
	
	sockInfos[index].sock = sock[index];
	// 传递数组下标
	sockInfos[index].index = index;

	connectThread[index] = (HANDLE)_beginthreadex(NULL, 0, establishConnectThread, &sockInfos[index], 0, &connectThreadID[index]);
	cout << "第 " << index << " 个通信线程 " << "通信线程ID ThreadID = " << &connectThreadID[index] << endl;

	takeDataThread[index] = (HANDLE)_beginthreadex(NULL, 0, getDataThread, &sockInfos[index], 0, &takeDataThreadID[index]);
	cout << "第 " << index << " 个队列取数线程 " << "队列取数线程ID ThreadID = " << &takeDataThreadID[index] << endl;
	return 0;
}


// 线程通讯部分  
unsigned __stdcall establishConnectThread(void* parameter)
{
	SockInfo* pinfo = (SockInfo*)parameter;
	SOCKET sock = pinfo->sock;
	int index = pinfo->index;
	// 接收客户端数据
	BYTE* recvData = new BYTE[MAX_DATA_LENGTH];
	cout << "成功和" << sock << "建立连接！" << endl;
	while (1)
	{
		printf("向%d发送数据：\n", sock);
		if (pinfo->command != NULL) {
			// TODO 接收命令
		}
		char command[] = "FORM INT,32";
		pinfo->command = command;
		cout << "pinfo->command 的长度：" << strlen(pinfo->command) << endl;
		// 给设备发送一段信息
		int size = send(sock, command, sizeof(command), 0);

		// 主动结束连接
		if (strcmp(pinfo->command, "end\0") == 0)
		{
			cout << "关闭和" << sock << "的连接！" << endl;
			break;
		}
		if (size == SOCKET_ERROR || size == 0)
		{
			cout << "发送信息失败！错误代码：" << WSAGetLastError() << endl;
			break;
		}
		else {
			cout << "信息发送成功！" << endl;
		}
		// 接收设备的数据

		int ret = recv(sock, (char*)recvData, MAX_DATA_LENGTH, 0);
		cout << "接收数据的长度 ret = " << ret << endl;
		// 如果传过来的数据长度小于65536，  recvData仍然是65536个字节

		if (ret == SOCKET_ERROR || ret == 0)
		{
			cout << sock << "断开了连接！" << endl;
			break;
		}
		if (ret > 0) {
			// 放入数据队列  
			queue[index]->EnQueue(recvData, ret);
			// 激活事件 通知线程去队列中取数据   SetEvent(Event);
			SetEvent(takeDataEvent[index]);
		}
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
	int dataLength = 0;
	// 是否拼接标记位  flag = 1 表示需要拼接
	int flag = 0;
	// 需要拼接的数组下标位置
	int mergePos = 0;
	// 字节长度
	int byteSize = 0;

	while (1) {
		// 阻塞等待激活
		WaitForSingleObject(takeDataEvent[index], INFINITE);
		/*cout << "取数据的线程被激活" << endl;
		cout << "队列的长度为：" << queue[index]->GetLength() << endl;*/

		if (queue[index]->GetLength() > 0) {

			while (queue[index]->GetLength() != 0) {
				queue[index]->DeQueue(outData, dataLength);
				cout << "队头的数据长度 dataLength = " << dataLength << endl;
				// TODO 分析数据 拼接数据 把数据发送给函数
				// pos：data的下标位置
				int pos = 0;
				// len：数据位长度    temp：临时变量    copyLen：从outData中需要拷贝的长度
				int	len = 0, temp = 0, copyLen = 0;

				// 数据格式 23 06 00 00 00 00 02 04 09 00 00 00 02 00 00 00 02 00 00 00 05 00 00 00 04 00 00 00 11 00 00 00 0a 0d
				// 23 06 00 00 00 00 03 02 09 00 00 00 02 00 00 00 02 00 00 00 05 00 00 00 04 00 00 00 11 00 00 00 
				// 09 00 00 00 02 00 00 00 0a 0d
				
				// 上一个数据包不够  需要拼接
				if (flag == 1 && mergePos != 0)
				{
					// TODO 计算这个数据包的长度与上一个数据包长度:   byteSize与mergePos dataLength    mergePos + dataLength - 2 = 32
					// 当前数据包  去掉最后两个字节 0a 0d      数据的下标范围：(dataLength-1) - 2
					// 测试 0a 0d
					/*cout << (char)outData[dataLength - 2] << "  " << (char)outData[dataLength - 1] << endl;*/
					if (outData[dataLength - 2] == '0a' && outData[dataLength - 1] == '0d') {
						cout << "outData[dataLength - 2]是0a   outData[dataLength - 1]是0d成立" << endl;
					}
					memcpy(&result[mergePos], &outData[0], dataLength - 2);
					result[mergePos + dataLength - 1] = '\0';
					// TODO 发送数据给函数调用
					getData[index](result, mergePos + dataLength-2, index);
					cout << "套接字sock: " << sock << "发送来的数据解析之后得到：" << result << endl;
					for (int i = 0; i < mergePos + dataLength - 2; ) {
						int m;
						memcpy(&m, &result[i], 4);
						cout << m << " ";
						i = i + 4;
					}
					cout << endl;
					// 复位
					flag = 0;
					mergePos = 0;
					byteSize = 0;
				}
				// 不需要拼接数据包
				else {
					if ((char)outData[0] == '#') {

						pos++;
						// 计算出数据位长度
						len = (int)outData[1];
						cout << "数据位长度" << len << endl;
						pos++;
						temp = pow(10, len - 1);

						for (int i = 0; i < len; i++) {
							copyLen += (int)outData[2 + i] * temp;
							temp = temp / 10;
							pos++;
						}
						byteSize = copyLen;
						// 测试输出
						cout << "完整一包数据: " << endl;
						cout << "copyLen = " << copyLen << endl;
						cout << "pos = " << pos << endl;                  // 8
						cout << "dataLength = " << dataLength << endl;    // 34
						// 判断data后面的字节位数是否等于copyLen
						// 如果小于copyLen 需要拼接下一个数据包 这次仅拷贝 dataLength - pos 个字节  这时候末尾还没有 0a 0d
						// BYTE[2] 到 BYTE[7]   ---->  计算出来数字6   ---->   [ (length-1-2) - 7 ] / 4 == 6 ?  等于6就不需要拼接  否则需要拼接数据包
						if (copyLen > (dataLength - 2 - pos)) {
							memcpy(result, &outData[pos], dataLength - pos);
							// 记录需要拼接的标志位
							flag = 1;
							mergePos = dataLength - pos;
							continue;
						}
						// 如果等于copyLen 则这个数据包就是完整数据  dataLength - 2 是去掉末尾的 0a 0d两个字节
						if (copyLen == (dataLength - 2 - pos)) {
							// 下标范围 0 到 (dataLength - 1) - 2
							memcpy(result, &outData[pos], dataLength - 2 - pos);
							cout << "dataLength-2-pos = " << (dataLength - 2 - pos) << endl;
							result[dataLength - 1 - pos] = '\0'; //加上结束符
							// TODO 发送数据给函数调用  
							getData[index](result, dataLength - 2 - pos, index);
							cout << "套接字sock: " << sock << "发送来的数据解析之后得到：" << result << endl;
							for (int i = 0; i < dataLength - 2 - pos; )
							{
								int m;
								memcpy(&m, &result[i], 4);
								cout << m << " ";
								i = i + 4;
							}
							cout << endl;
						}
					}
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
unsigned __stdcall CleanMemory(void* index) {
	int* i = (int*)index;
	CloseSocket(*i);
	CleanQuene(*i);
	CleanThread(*i);
	CleanSockInfo(*i);
	return 0;
}




























