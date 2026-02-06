using System;
using TMPro;
using UnityEngine;

namespace FoxAndChiks.UI.Game
{
    public class CollectedPreyControllerUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI preyCollectedText;
        private int collected = 0;
        public void UpdatePreyCollectedText(int amount)
        {
            collected += amount;
            preyCollectedText.text = Convert.ToString(collected);
        }
    }
}