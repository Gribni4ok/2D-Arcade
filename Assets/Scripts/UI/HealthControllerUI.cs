using System;
using TMPro;
using UnityEngine;

namespace FoxAndChiks.UI.Game
{

    public class HealthControllerUI : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI healthText;

        public void UpdateHealthText(int health)
        {
            healthText.text = Convert.ToString(health);
        }
    }
}
