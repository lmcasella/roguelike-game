using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMana : MonoBehaviour
{
    [SerializeField] private int maxMana = 100;

    private int currentMana;
    private bool isInfinite = false;
    private Coroutine infiniteManaCoroutine;

    private void Awake()
    {
        currentMana = maxMana;
    }

    // Start is called before the first frame update
    void Start()
    {
        GameEvents.ReportPlayerManaChanged(currentMana, maxMana);
    }

    // Checkear si el jugador tiene suficiente mana para tirar una habilidad
    public bool HasEnoughMana(int manaCost)
    {
        if (isInfinite) return true;
        return currentMana >= manaCost;
    }

    // Gastar mana. Debe llamarse despues de checkear si tiene suficiente mana
    public bool SpendMana(int manaCost)
    {
        // 1. Verificar si es infinito
        if (isInfinite) return true;

        // 2. Verificar si alcanza (sin restar todavía)
        if (currentMana >= manaCost)
        {
            // 3. Restamos
            currentMana -= manaCost;

            GameEvents.ReportPlayerManaChanged(currentMana, maxMana);
            return true;
        }

        // 4. No alcanza
        return false;
    }

    public void ApplyInfiniteMana(float duration)
    {
        if (infiniteManaCoroutine != null)
        {
            StopCoroutine(infiniteManaCoroutine);
        }
        infiniteManaCoroutine = StartCoroutine(ActivateInfiniteMana(duration));
    }

    private IEnumerator ActivateInfiniteMana(float duration)
    {
        isInfinite = true;
        Debug.Log("¡MANÁ INFINITO ACTIVADO!");

        yield return new WaitForSeconds(duration);

        isInfinite = false;
        infiniteManaCoroutine = null;
        Debug.Log("Fin del Maná Infinito");
    }

    // Restaurar maná actual (ej. poción) sin alterar el límite máximo
    public void RestoreMana(int amount)
    {
        currentMana += amount;
        if (currentMana > maxMana)
        {
            currentMana = maxMana;
        }

        GameEvents.ReportPlayerManaChanged(currentMana, maxMana);
    }

    // Incrementar el mana maximo (ej. upgrade)
    public void IncrementMana(int amount)
    {
        maxMana += amount;
        currentMana += amount;

        // Notificar nuevo mana
        GameEvents.ReportPlayerManaChanged(currentMana, maxMana);
    }

    public int GetCurrentMana() => currentMana;
    public int GetMaxMana() => maxMana;
    public void SetMaxMana(int value)
    {
        maxMana = Mathf.Max(0, value);
        currentMana = Mathf.Clamp(currentMana, 0, maxMana);
        GameEvents.ReportPlayerManaChanged(currentMana, maxMana);
    }

    public void SetMana(int value)
    {
        currentMana = Mathf.Clamp(value, 0, maxMana);
        GameEvents.ReportPlayerManaChanged(currentMana, maxMana);
    }
}
