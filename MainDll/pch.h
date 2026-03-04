// pch.h: 这是预编译标头文件。
// 下方列出的文件仅编译一次，提高了将来生成的生成性能。
// 这还将影响 IntelliSense 性能，包括代码完成和许多代码浏览功能。
// 但是，如果此处列出的文件中的任何一个在生成之间有更新，它们全部都将被重新编译。
// 请勿在此处添加要频繁更新的文件，这将使得性能优势无效。

#ifndef PCH_H
#define PCH_H

// 添加要在此处预编译的标头
#include "framework.h"
const int CONNECT_COUNT = 8;        // 设备连接数量
typedef int(__stdcall* GetData)(BYTE* pBuf, unsigned long len, int nReciever);
GetData getData[CONNECT_COUNT];

extern "C" __declspec(dllexport) int __stdcall StartResolve(GetData gData, char* ip, int serverPort, int clientPort);
extern "C" __declspec(dllexport) int __stdcall CleanMemory(int index);
extern "C" __declspec(dllexport) int __stdcall UpDataSend(char* command, int index);
extern "C" __declspec(dllexport) int __stdcall UpSend(BYTE* data, int len, int index); //发字节命令
extern "C" __declspec(dllexport) int __stdcall gen_freq_domin_filter(int type, float bandwidth, float gauss_sigma, int* filter_coe_fixed);


#endif //PCH_H
