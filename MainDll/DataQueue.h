#pragma once
#include "StructDefine.h"
#include "pch.h"

class DataQueue
{
public:
	DataQueue(UINT uSize, UINT bufLen);
	~DataQueue();

	BOOL EnQueue(BYTE* msg, int len);

	BOOL DeQueue(BYTE* msg, int& len);
	BOOL DeQueue(BYTE* msg, int& len, int& type);

	BOOL IsFull();
	BOOL IsEmpty();

	void InitQuene();
	int GetLength();

private:
	HANDLE handle;
	UINT size;          // 队列大小
	int  front;         // 队头
	int  rear;          // 队尾
	QueueNode* pData;
	int queueLen;       // 队列长度
};