using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhenPlayerArrive : MonoBehaviour
{
    public GetSerialData data = null;
    public AudioClip[] audioClips = null;
    public AudioSource player = null;
    public GameObject cat = null;
    public GameObject ghost = null;
    public Transform catParent = null;
    public Transform ghostParent = null;
    public bool isPlayed = false;
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") && !isPlayed)
        {
            if(data.heartRate == 0)
            {
                player.PlayOneShot(audioClips[0]);
                GameObject newObject = Instantiate(cat, catParent.position, Quaternion.identity);
                newObject.transform.SetParent(catParent);
                newObject.transform.localPosition = new Vector3(0, 2, 0);
                newObject.transform.localRotation = Quaternion.identity; 
            }
            else if (data.heartRate > 0 && data.heartRate < 150)
            {
                player.PlayOneShot(audioClips[1]);
            }
            else if (data.heartRate >= 150)
            {
                player.PlayOneShot(audioClips[2]);
                ghost.SetActive(true);
                //StartCoroutine(DestroyAfterDelay(newObject, 10f));
            }
            isPlayed = true;
        }
    }

    IEnumerator DestroyAfterDelay(GameObject obj, float delayTime)
    {
        yield return new WaitForSeconds(delayTime); // 等待 delayTime 秒
        Destroy(obj); // 析构物体
    }
}
