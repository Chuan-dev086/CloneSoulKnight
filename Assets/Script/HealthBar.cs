using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text valueText;

    public void UpdateBar(int current, int max)
    {
        if (max <= 0) return;

        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Clamp01((float)current / max);
        }

        if (valueText != null)
        {
            valueText.text = $"{current}/{max}";
        }
    }
}