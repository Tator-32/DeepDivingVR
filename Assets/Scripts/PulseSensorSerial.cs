using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO.Ports;
using XCharts.Runtime;
#if INPUT_SYSTEM_ENABLED
using Input = XCharts.Runtime.InputHelper;
#endif

public class PulseSensorSerial : MonoBehaviour
{
    public Text HRText;
    private SerialPort serialPort;
    int heartRate = 0;
    int IBI = 0;
    int rawValue = 0;

    // Start is called before the first frame update
    void Start()
    {
        serialPort = new SerialPort("COM9", 115200); // 这里需要根据实际情况修改端口号
        serialPort.Open();
        serialPort.ReadTimeout = 1000; // 超时时间设为1秒
    }

    // Update is called once per frame
    void Update()
    {
        try
        {
            string data = serialPort.ReadLine(); // 读取一行数据
            List<string> list = new List<string>(data.Split(','));
            IBI = int.Parse(list[1]);
            rawValue = int.Parse(list[2]);

            //Debug.Log("HR:" + heartRate);
            //Debug.Log("IBI:" + IBI);
            //Debug.Log("RawValue:" + rawValue);

            HRText.text = "Heart Rate : " + list[0];
        }
        catch (System.Exception)
        {
            // 如果读取超时或发生其他异常，这里可以对异常进行处理
        }
    }

    void OnApplicationQuit()
    {
        serialPort.Close();
    }
}