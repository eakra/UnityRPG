using RPG.Stats;
using UnityEngine;

namespace RPG.VFX 
{

    public class VFXManager : MonoBehaviour
    {
        [SerializeField] GameObject levelUpEffectPrefab;
        [SerializeField] AudioClip levelUpSound;

        BaseStats baseStats = null;
        AudioSource audioSource;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            baseStats = GetComponentInParent<BaseStats>();
            audioSource = GetComponent<AudioSource>();
            baseStats.onLevelledUp += LevelUpEffect;
        }

        private void LevelUpEffect()
        {
            if (levelUpEffectPrefab != null)
            {
            GameObject effect = Instantiate(levelUpEffectPrefab, transform.position, Quaternion.identity, transform);
            effect.transform.SetParent(transform);

            if (levelUpSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(levelUpSound);
            }
            }
        }
    }


}