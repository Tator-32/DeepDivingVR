using System;
using UnityEngine;
using XCharts.Runtime;
using System.Collections.Generic;
using UnityEngine.UI;
using System.IO.Ports;

public class GetSerialData : MonoBehaviour
{
    public bool openPort = false;
    public string portName = " ";
    private SerialPort serialPort;
    //SerialPort

    public int heartRate = 0;
    public int heartSignal = 0;
    int preVal = 0;
    int tempVal = 0;
    //Chart ECG

    public int breathSignal = 0;
    //Breath Bubbles

    void Awake()
    {
        if (openPort)
        {
            serialPort = new SerialPort(portName, 115200); // 这里需要根据实际情况修改端口号
            serialPort.Open();
            serialPort.ReadTimeout = 1000; // 超时时间设为1秒
        }
    }

    void Update()
    {
        if (openPort)
        {
            try
            {
                string data = serialPort.ReadLine(); // 读取一行数据
                List<string> list = new List<string>(data.Split(','));

                tempVal = int.Parse(list[2]);
                heartRate = int.Parse(list[0]);
                if (tempVal != preVal)
                {
                    heartSignal = tempVal;
                    if (heartSignal > 1000)
                    {
                        heartSignal = 1000;
                    }
                    preVal = tempVal;
                }
                //Update heart data

                breathSignal = int.Parse(list[3]);
            }
            catch (System.Exception)
            {
                // 如果读取超时或发生其他异常，这里可以对异常进行处理
            }
        }
        else
        {
            heartSignal = UnityEngine.Random.Range(0, 100);
        }
    }

    void OnApplicationQuit()
    {
        if (openPort)
        {
            serialPort.Close();
        }
    }
}
