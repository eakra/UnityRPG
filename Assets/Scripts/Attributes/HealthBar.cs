using UnityEngine;

namespace RPG.Attributes {
    public class HealthBar : MonoBehaviour {
        [SerializeField] Health health = null;
        [SerializeField] RectTransform foreground = null;
        [SerializeField] Canvas rootCanvas = null;


        private void Start()
        {
            rootCanvas.enabled = false;
        }

        public void DrawHealthBar(float damage) {

            float healthPercentage = health.GetPercentage(); 

            if (Mathf.Approximately(healthPercentage, 0) || Mathf.Approximately(healthPercentage, 1)) {
                rootCanvas.enabled = false;
                return;
            }

            rootCanvas.enabled = true;
            foreground.localScale = new Vector3(healthPercentage, 1, 1);
        }
    }
}
