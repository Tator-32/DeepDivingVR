using UnityEngine;
using System;

public class SetEmissionToZero : MonoBehaviour
{
    public Color emissionColor = Color.black;
    private void Awake()
    {
        // 获取场景中所有的 Renderer 组件
        Renderer[] allRenderers = FindObjectsOfType<Renderer>();
        Console.WriteLine("All Renders: " + allRenderers.Length.ToString());

        // 遍历所有的 Renderer 组件
        foreach (Renderer r in allRenderers)
        {
            // 获取材质实例
            Material[] materials = r.materials;

            // 遍历所有的材质实例，将发光属性设置为0
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i].SetColor("_EmissionColor", emissionColor);
                Console.WriteLine("Test: " + i.ToString());
            }
        }
    }
}