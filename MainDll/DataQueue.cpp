#include <windows.h>
#include <stdio.h>
#include "pch.h"
#include "DataQueue.h"
#include "StructDefine.h"

DataQueue::DataQueue(UINT uSize, UINT bufLen)
	:size(uSize),
	front(0),
	rear(0)
{
	// 队列长度
	queueLen = 0;
	pData = new QueueNode[uSize];

	for (UINT i = 0; i < uSize; i++)
	{
		// 分配空间
		pData[i].pNodeBuf = new char[bufLen];
		memset(pData[i].pNodeBuf, 0, bufLen);
	}
	// CreateSemaphore() 创建或打开命名或未命名的信号量对象
	// CreateSemaphore(信号量属性, 信号量初始值, 信号量最大值, 信号量名字)    
	handle = CreateSemaphore(NULL, 1, 1, NULL);
	if (NULL == handle)
	{
		return;
	}
}

DataQueue::~DataQueue()
{
	for (UINT i = 0; i < size; i++)
	{
		// char *pNodeBuf;  pNodeBuf是一个字符串 它的释放需要用 delete[]
		delete[]pData[i].pNodeBuf;
		pData[i].pNodeBuf = NULL;
	}
	delete[]pData;
	pData = NULL;
	if (handle)
	{
		CloseHandle(handle);
		handle = NULL;
	}
}

// 判断队列是否空
BOOL DataQueue::IsEmpty()
{
	WaitForSingleObject(handle, INFINITE);
	BOOL res = (front == rear);
	// 释放信号量    ReleaseSemaphore(信号量句柄, 释放的数量, 存放以前信号量的数量)
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
	return res;
}

// 判断队列是否已满
BOOL DataQueue::IsFull()
{
	WaitForSingleObject(handle, INFINITE);
	BOOL res = (front == (rear + 1) % size);
	// 释放信号量
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
	return res;
}

/**
* @brief      添加消息数据到队列
* @param      msg：消息数据内容       len：消息长度
*/
BOOL DataQueue::EnQueue(BYTE* msg, int len)
{
	/*
	// 队列已满
	if (IsFull())
	{
	  return FALSE;
	}
	*/
	WaitForSingleObject(handle, INFINITE);
	// 队尾插入
	memcpy(pData[rear].pNodeBuf, msg, len);
	pData[rear].bufSize = len;
	// 循环队列
	rear = (rear + 1) % size;
	// 队列长度加1
	queueLen++;
	// 释放信号量
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
	return TRUE;
}


/**
* @brief      添加消息数据到队列
* @param      msg：消息数据内容       len：消息长度     type:数据类型
*/
/*
BOOL DataQueue::EnQueue(BYTE* msg, int len, int type)
{
	// 队列已满
	if (IsFull())
	{
	  return FALSE;
	}
	WaitForSingleObject(handle, INFINITE);
	// 队尾插入
	memcpy(pData[rear].pNodeBuf, msg, len);
	pData[rear].bufSize = len;
	// 数据类型
	pData[rear].dataType = type;
	// 循环队列
	rear = (rear + 1) % size;
	// 队列长度加1
	queueLen++;
	// 释放信号量
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
	return TRUE;
}
*/


/**
* @brief      删除消息队列队头
* @param      msg：消息数据内容       len：消息长度
* @return     删除的队列头指针
*/
BOOL DataQueue::DeQueue(BYTE* msg, int& len)
{
	if (IsEmpty())
	{
		return FALSE;
	}
	WaitForSingleObject(handle, INFINITE);
	// 取出队头
	len = pData[front].bufSize;
	// memcpy并不是遇到'\0'就结束，而是一定会拷贝完n个字节
	memcpy(msg, pData[front].pNodeBuf, len);
	// 循环队列
	front = (front + 1) % size;
	// 队列长度减1
	queueLen--;
	// 释放信号量
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
	return TRUE;
}

/**
* @brief      删除消息队列队头
* @param      msg：消息数据内容       len：消息长度     type:数据类型
* @return     删除的队列头指针
*/
/*
BOOL DataQueue::DeQueue(BYTE* msg, int& len, int& type)
{
	if (IsEmpty())
	{
		return FALSE;
	}
	WaitForSingleObject(handle, INFINITE);
	len = pData[front].bufSize;
	memcpy(msg, pData[front].pNodeBuf, len);
	// 数据类型
	type = pData[front].dataType;
	// 循环队列
	front = (front + 1) % size;
	// 队列长度减1
	queueLen--;
	// 释放信号量
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
	return TRUE;
}
*/


/**
* @brief      初始化队列
*/
void DataQueue::InitQuene()
{
	WaitForSingleObject(handle, INFINITE);
	// 队头
	front = 0;
	// 队尾
	rear = 0;
	// 队列长度
	queueLen = 0;
	// 释放信号量
	if (!ReleaseSemaphore(handle, 1, NULL))
	{
		// printf("ReleaseSemaphore error: %d\n", GetLastError());
	}
}

int DataQueue::GetLength()
{
	return queueLen;
}
