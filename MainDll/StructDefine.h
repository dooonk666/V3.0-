#pragma once
#include <windows.h>
#include <thread>

// 队列节点结构体
typedef struct QueueNode
{
	char* pNodeBuf;
	UINT bufSize;
	UINT16 dataType;     // 数据类型(待使用)
}QueueNode;


typedef struct SockInfo
{
	// SOCKET sock;                 // 通信 套接字   
	UINT_PTR sock;               // 通信 套接字
	int index;                   // 套接字数组的下标
	char* command;               // 命令
}SockInfo;
