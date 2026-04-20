using System;
using UnityEngine;
using XCharts.Runtime;
using System.Collections.Generic;
using UnityEngine.UI;
using System.IO.Ports;

[DisallowMultipleComponent]
//[ExecuteInEditMode]
[RequireComponent(typeof(BaseChart))]
public class ECG_Dynamic_Chart : MonoBehaviour
{
    public GetSerialData data = null;
    public Text HRText;
    public int maxCacheDataNumber = 500;
    public float initDataTime = 2;
    public bool insertDataToHead = false;
    private BaseChart chart;
    private DateTime timeNow;
    //Chart ECG

    void Awake()
    {
        chart = gameObject.GetComponent<BaseChart>();
        var serie = chart.GetSerie(0);
        serie.symbol.show = false;
        serie.maxCache = maxCacheDataNumber;

        var xAxis = chart.EnsureChartComponent<XAxis>();
        xAxis.maxCache = maxCacheDataNumber;
        timeNow = DateTime.Now;
        timeNow = timeNow.AddSeconds(-maxCacheDataNumber);

        serie.insertDataToHead = insertDataToHead;
        xAxis.insertDataToHead = insertDataToHead;
    }

    void Update()
    {
        HRText.text = "Heart Rate : " + data.heartRate;


        var category = DateTime.Now.ToString("hh:mm:ss");
        var value = data.heartSignal;
        if (value > 1000)
        {
            value = 1000;
        }
        chart.AddXAxisData(category);
        chart.AddData(0, value);
        chart.RefreshChart();
    }
    //Update the chart.


}

 
