using System.Text;
using UnityEngine;
using TMPro;

public class UI_StatsPanel : MonoBehaviour
{
    [Header("Columna Izquierda - Stats Generales")]
    [SerializeField] private TextMeshProUGUI generalStatsText;

    [Header("Columna Derecha - Habilidades")]
    [Tooltip("Asignar los 4 textos en orden: Básico, Habilidad 1, Habilidad 2 y Dash")]
    [SerializeField] private TextMeshProUGUI[] abilityTexts = new TextMeshProUGUI[4];

    [Header("Colores")]
    [SerializeField] private string hexHighlightColor = "#FFD166"; // Amarillo suave
    [SerializeField] private string hexDamageColor = "#00FF00";    // Verde
    [SerializeField] private string hexCDColor = "#00FFFF";        // Cyan
    [SerializeField] private string hexManaColor = "#60A5FA";      // Azul

    // Orden fijo de slots (readonly para no recrear el array en cada llamada)
    private static readonly AbilitySlot[] SlotsToDisplay =
    {
        AbilitySlot.Basic,
        AbilitySlot.Ability1,
        AbilitySlot.Ability2,
        AbilitySlot.Dash
    };

    private void OnEnable()
    {
        GameEvents.OnPlayerStatsChanged += UpdateUI;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerStatsChanged -= UpdateUI;
    }

    public void UpdateUI(PlayerAbilities playerAbilities, PlayerStats playerStats)
    {
        if (playerAbilities == null || playerStats == null) return;

        UpdateGeneralStats(playerStats.gameObject, playerStats);
        UpdateAbilities(playerAbilities, playerStats);
    }

    private void UpdateGeneralStats(GameObject playerObj, PlayerStats playerStats)
    {
        if (generalStatsText == null) return;

        StringBuilder sb = new StringBuilder();

        if (playerObj.TryGetComponent(out SystemHealth health))
        {
            sb.AppendLine($"Vida: <color={hexDamageColor}>{health.GetCurrentHealth()} / {health.GetMaxHealth()}</color>");
        }

        if (playerObj.TryGetComponent(out PlayerMana mana))
        {
            sb.AppendLine($"Maná: <color={hexManaColor}>{mana.GetCurrentMana()} / {mana.GetMaxMana()}</color>");
        }

        if (playerObj.TryGetComponent(out Player player))
        {
            sb.AppendLine($"Velocidad: <color={hexHighlightColor}>{player.TotalMoveSpeed:0.#}</color>");
        }

        if (playerObj.TryGetComponent(out VampireBehaviour vamp))
        {
            sb.AppendLine($"Pasiva: <color=#FF6B6B>Vampirismo (+{vamp.GetHealAmount()} HP/kill)</color>");
        }
        else
        {
            sb.AppendLine("Pasiva: <color=#888888>Ninguna</color>");
        }

        generalStatsText.text = sb.ToString();
    }

    private void UpdateAbilities(PlayerAbilities playerAbilities, PlayerStats playerStats)
    {
        if (abilityTexts == null) return;

        for (int i = 0; i < abilityTexts.Length && i < SlotsToDisplay.Length; i++)
        {
            // Protección contra referencias sin asignar en el Inspector
            if (abilityTexts[i] == null) continue;

            AbilitySlot currentSlot = SlotsToDisplay[i];

            if (currentSlot == AbilitySlot.Dash)
            {
                if (playerAbilities.TryGetComponent(out Player player) && player.DashAbilityData != null)
                {
                    abilityTexts[i].text = $"<b>{player.DashAbilityData.abilityName}</b>\n" +
                                           $"CD: <color={hexCDColor}>{player.DashTotalCooldown:0.##}s</color>";
                }
                else
                {
                    abilityTexts[i].text = "<b>Dash</b>\n<color=#888888>Vacío</color>";
                }
                continue;
            }

            Ability ability = playerAbilities.GetEquippedAbility(currentSlot);

            if (ability == null)
            {
                abilityTexts[i].text = $"<b>{currentSlot}</b>\n<color=#888888>Vacío</color>";
                continue;
            }

            AbilityStatsContainer slotStats = playerStats.GetContainerForSlot(currentSlot);

            int finalMin = ability.minDamage;
            int finalMax = ability.maxDamage;
            int finalManaCost = ability.manaCost;
            int finalProjectiles = 1;
            float finalCD = ability.cooldown;

            if (slotStats != null)
            {
                finalMin += slotStats.damageBonus;
                finalMax += slotStats.damageBonus;
                finalManaCost = Mathf.Max(0, finalManaCost + slotStats.manaCostReduction);
                finalProjectiles += slotStats.extraProjectiles;
                finalCD = Mathf.Max(0f, finalCD - slotStats.cooldownReduction);
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"<b>{ability.abilityName}</b>");

            // Solo mostramos daño si la habilidad hace daño (evita "Daño: 0 - 0" en Dash o Fear)
            if (finalMax > 0)
            {
                sb.Append($"Daño: <color={hexDamageColor}>{finalMin}-{finalMax}</color>  ");
            }

            sb.Append($"CD: <color={hexCDColor}>{finalCD:0.##}s</color>");

            if (finalManaCost > 0)
            {
                sb.Append($"  Maná: <color={hexManaColor}>{finalManaCost}</color>");
            }

            if (finalProjectiles > 1 && ability.aimType != AimType.Cone)
            {
                sb.Append($"  Proy.: <color={hexHighlightColor}>x{finalProjectiles}</color>");
            }

            abilityTexts[i].text = sb.ToString();
        }
    }
}