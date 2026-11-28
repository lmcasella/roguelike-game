using System.Collections.Generic;
using UnityEngine;

public class UI_BuffPanel : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject buffIconPrefab;
    [SerializeField] private Transform container;

    private readonly Dictionary<BuffEffect, UI_BuffIcon> activeIcons = new();

    private void OnEnable()
    {
        GameEvents.OnBuffApplied += AddBuffIcon;
    }

    private void OnDisable()
    {
        GameEvents.OnBuffApplied -= AddBuffIcon;
    }

    private void AddBuffIcon(BuffEffect buff, float duration)
    {
        if (duration < 0.1f || buff == null) return;

        // Si ya existe un ícono activo para este buff, solo reiniciamos su tiempo
        if (activeIcons.TryGetValue(buff, out UI_BuffIcon existingIcon) && existingIcon != null)
        {
            existingIcon.Refresh(duration);
            return;
        }

        GameObject newIconObj = Instantiate(buffIconPrefab, container);
        if (newIconObj.TryGetComponent(out UI_BuffIcon iconScript))
        {
            iconScript.Initialize(buff, duration);
            activeIcons[buff] = iconScript;
        }
    }
}