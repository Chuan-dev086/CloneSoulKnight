using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    public void UpdateBar(int current, int max)
    {
        if (fillImage == null || max <= 0) return;
        fillImage.fillAmount = Mathf.Clamp01((float)current / max);
    }
}