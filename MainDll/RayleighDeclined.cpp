#include <iostream>   





using namespace std;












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
		

		for (int i = 0; i < Nfft/2; i++) {
			ftn0[i] = tmp2;
			tmp2 = tmp2==511? 511 : tmp2 +1;
		}
		for (int i = Nfft / 2; i < Nfft-1; i++) {
			ftn0[i] = tmp2;
			tmp2 = tmp2 -1;
		}
		break;

	case 4:  //高斯谱
		for (int i = 0; i < Nfft ; i++) {

		
			ftn0[i] = exp(-f_axis[i] * f_axis[i]/(2* gauss_sigma * gauss_sigma));


			
		}
		break;
	

    }

    //按通带大小将ftn0下采样
    int fm_reci;
    fm_reci = int(1 / fm);
    int N_passband;
    N_passband = int(1024 * fm)+1;  //通带有几个点

    float ftn1[1024];  //前（N_passband+1）个数
    int index;
    for (int i = 0; i <N_passband; i++) {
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
        ftn[1024- N_left_half + i ] = ftn1[i];  //左半边赋给尾部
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
	double pr[1024],pi[1024];
	double fr[1024],fi[1024];   //ifft结果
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

		fx_time_I[i] = fr[512+i];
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
	float sum_squares=0;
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

void gen_freq_domin_filter(int type, float bandwidth, float gauss_sigma, int filter_coe_fixed[]) {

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
	int PSD_part_I[256],PSD_part_Q[256];

	   //只取首尾共256个，其它默认0
	for (int i = 0; i < 128; i++) {    //0~127
		PSD_part_I[i] = round( fr[i] * 1024 );    //10位定点
		PSD_part_Q[i] = round( fi[i] * 1024 );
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
		PSD_part_I[i + 128] = round( fr[i + 896] * 1024 );    //10位定点
		PSD_part_Q[i + 128] = round( fi[i + 896] * 1024 );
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
	


}










int main()
{
	int filter_coe_fixed[512];    //I0,Q0,I1,Q1,....I255,Q255  
	gen_freq_domin_filter(4, 0.2, 0.3, filter_coe_fixed);
	

}
