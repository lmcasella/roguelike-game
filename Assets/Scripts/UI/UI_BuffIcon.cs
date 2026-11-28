using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_BuffIcon : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private TextMeshProUGUI title;

    private float totalDuration;
    private float timer;
    private bool isRunning = false;

    public void Initialize(BuffEffect buff, float duration)
    {
        if (iconImage != null && buff.icon != null)
        {
            iconImage.sprite = buff.icon;
        }

        if (title != null)
        {
            title.text = buff.buffName;
        }

        Refresh(duration);
    }

    public void Refresh(float duration)
    {
        totalDuration = duration;
        timer = duration;
        isRunning = true;

        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 1f;
        }
    }

    private void Update()
    {
        if (!isRunning) return;

        timer -= Time.deltaTime;

        if (cooldownOverlay != null && totalDuration > 0f)
        {
            cooldownOverlay.fillAmount = Mathf.Clamp01(timer / totalDuration);
        }

        if (timer <= 0f)
        {
            isRunning = false;
            Destroy(gameObject);
        }
    }
}