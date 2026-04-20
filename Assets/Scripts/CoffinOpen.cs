using UnityEngine;
using System.Collections;

namespace Valve.VR.InteractionSystem.Sample
{
    public class CoffinOpen : MonoBehaviour
    {
        public float openSpeed = 2.0f;

        public HoverButton hoverButton;

        public GameObject coffinTop;

        public AudioClip soundEffect = null;

        private void Start()
        {
            hoverButton.onButtonDown.AddListener(OnButtonDown);
        }

        private void OnButtonDown(Hand hand)
        {
            StartCoroutine(DoOpen());
            
        }

        private IEnumerator DoOpen()
        {
            Debug.Log("Test");
            Rigidbody rigidbody = coffinTop.GetComponent<Rigidbody>();

            Vector3 velocity = new Vector3(0.0f, openSpeed, 0.0f);
            rigidbody.velocity = coffinTop.transform.TransformDirection(velocity);

            GetComponent<AudioSource>().clip = soundEffect ; // 获取音效播放组件
            GetComponent<AudioSource>().PlayOneShot(soundEffect); // 播放音效

            yield return null;
        }
    }
}