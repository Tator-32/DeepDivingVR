using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectBonus : MonoBehaviour
{
    public GameObject[] checkList = null;
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Bonus"))
        {
            other.gameObject.GetComponent<BonusFound>().bonusFound = true;
            other.gameObject.SetActive(false);
            checkList[other.gameObject.GetComponent<BonusFound>().bonusNo].SetActive(true);
        }
    }
}
