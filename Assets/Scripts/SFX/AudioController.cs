using UnityEngine;

namespace RPG.Audio 
{
    public class AudioController : MonoBehaviour
    {
        [SerializeField] AudioClip[] clips;

        private AudioSource audioSource;

        private void Awake() 
        {
            audioSource = GetComponent<AudioSource>();
        }

        public void PlayRandomClip() 
        {   
            if (gameObject.activeSelf == false) return;
            if (clips.Length == 0) return;
            audioSource.clip = clips[Random.Range(0, clips.Length)];
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.Play();
        }

        public void DisableSelf()
        {
            gameObject.SetActive(false);
        }
    }
}