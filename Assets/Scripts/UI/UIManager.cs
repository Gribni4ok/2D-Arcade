using FoxAndChiks.UI.Game;
using UnityEngine;
using UnityEngine.Events;

namespace FoxAndChiks
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [SerializeField]
        private HealthControllerUI healthUI;
        [SerializeField]
        private CollectedPreyControllerUI collectedPreyUI;

        public UnityAction<int> CollectedPrey { get; private set; }
        public UnityAction<int> HealthChanged { get; private set; }
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        private void Start()
        {
            CollectedPrey += collectedPreyUI.UpdatePreyCollectedText;
            HealthChanged += healthUI.UpdateHealthText;
        }
        private void OnDestroy()
        {
            CollectedPrey -= collectedPreyUI.UpdatePreyCollectedText;
            HealthChanged -= healthUI.UpdateHealthText;
        }
        
    }
}
