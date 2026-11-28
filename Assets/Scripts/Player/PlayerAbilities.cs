using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(PlayerMana))]
public class PlayerAbilities : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private Ability startingBasicAttack;
    [SerializeField] private Ability startingAbility1;
    [SerializeField] private Ability startingAbility2;

    [Header("Aiming Visuals")]
    [SerializeField] private GameObject fearConeVisual;

    [Header("Multi-Projectile Settings")]
    [SerializeField] private float projectileSpreadAngle = 15f;

    //private bool isAimingFear = false;
    private bool isAiming = false; // Reemplaza a isAimingFear
    private AbilitySlot currentlyAimingSlot; // Guarda el slot que vamos a disparar al hacer clic

    private PlayerMana playerMana;
    private PlayerStats playerStats;
    private Camera mainCam;

    // Diccionarios para guardar las habilidades equipadas y sus cooldowns
    private Dictionary<AbilitySlot, Ability> equippedAbilities = new();
    private Dictionary<AbilitySlot, float> abilityCooldowns = new();

    private void Awake()
    {
        playerMana = GetComponent<PlayerMana>();
        playerStats = GetComponent<PlayerStats>();
        mainCam = Camera.main;
    }

    // Start is called before the first frame update
    void Start()
    {
        // Equipar habilidades
        if (startingBasicAttack != null)
        {
            EquipAbility(startingBasicAttack);
        }
        if (startingAbility1 != null)
        {
            EquipAbility(startingAbility1);
        }
        if (startingAbility2 != null)
        {
            EquipAbility(startingAbility2);
        }

        // Inicializar cooldowns para todos los slots
        //NOTE: System.Enum.GetValues(typeof(AbilitySlot)) -> Get de todos los valores de tipo AbilitySlot (Basic, Ability1, Ability2, Ability3)
        foreach (AbilitySlot slot in System.Enum.GetValues(typeof(AbilitySlot)))
        {
            // Ya existen habilidades asignadas?
            if (!abilityCooldowns.ContainsKey(slot))
            {
                // No? -> Se crea y se asigna -1f
                abilityCooldowns[slot] = -1f; // -1 == Listo
            }
        }

        // Forzamos el estado de juego a Playing si arrancamos directamente en el nivel
        if (GameManager.Instance.currentState != GameManager.GameState.Playing)
        {
            GameManager.Instance.ResumeGame();
        }
    }

    //NOTE:
    // Equipar una nueva habilidad, reemplazar cualquiera que esté en ese slot
    // Se llama al inicio, y se va a llamar al terminar una sala/nivel para mejorar habilidades
    public void EquipAbility(Ability ability)
    {
        if (ability == null) return;

        // La habilidad que se pasa por parametro tiene un slot asignado. Se asigna al crear el ScriptableObject desde Unity
        // con equippedAbilities[ability.slot] = ability; le decimos el slot que 'ability' tiene asignado buscalo en el diccionario 'equippedAbilities' y asigna la habilidad a esa key
        equippedAbilities[ability.slot] = ability;
        abilityCooldowns[ability.slot] = Time.time;

        GameEvents.ReportAbilityEquipped(ability.slot, ability);

        GameEvents.ReportStatsChanged(this, playerStats);

        Debug.Log($"Equipped {ability.abilityName} in {ability.slot}");
    }

    // Método público para obtener la habilidad equipada en un slot específico
    public Ability GetEquippedAbility(AbilitySlot slot)
    {
        if (equippedAbilities.ContainsKey(slot))
        {
            return equippedAbilities[slot];
        }
        return null; // Retorna nulo si no hay habilidad en ese slot
    }

    // Update is called once per frame
    void Update()
    {
        // Si el juego no está en estado de juego activo, ignoramos cualquier input
        if (GameManager.Instance.currentState != GameManager.GameState.Playing) return;

        // --- Input ---

        // Lógica de Apuntado
        if (isAiming)
        {
            HandleAimingLogic();
        }

        // Basic Attack (Fire1)
        if (Input.GetButton("Fire1"))
        {
            TryUseOrAimAbility(AbilitySlot.Basic);
        }

        //IMPORTANT: GetKeyDown es mejor para no spammear teclas
        // Ability 1 (Q)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TryUseOrAimAbility(AbilitySlot.Ability1);
        }

        // Ability 2 (E)
        //if (Input.GetKeyDown(KeyCode.E))
        //{
        //    TryUseAbility(AbilitySlot.Ability2);
        //}

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryUseOrAimAbility(AbilitySlot.Ability2);
        }

    }

    // Método intermedio para decidir si se apunta o se dispara directo
    private void TryUseOrAimAbility(AbilitySlot slot)
    {
        if (!equippedAbilities.ContainsKey(slot)) return;
        if (Time.time < abilityCooldowns[slot]) return;

        Ability ability = equippedAbilities[slot];

        if (ability.aimType == AimType.Cone)
        {
            ToggleAiming(slot);
        }
        else
        {
            TryUseAbility(slot); // Disparo instantáneo
        }
    }

    private void ToggleAiming(AbilitySlot slot)
    {
        if (!equippedAbilities.ContainsKey(slot)) return;

        if (Time.time < abilityCooldowns[slot])
        {
            Debug.Log($"La habilidad en {slot} está en Cooldown");
            return;
        }

        isAiming = !isAiming;

        // Guardamos en memoria qué habilidad estamos preparando para disparar
        if (isAiming)
        {
            currentlyAimingSlot = slot;
        }

        if (fearConeVisual != null)
        {
            fearConeVisual.SetActive(isAiming);
        }
    }

    private void HandleAimingLogic()
    {
        // 1. ROTAR EL CONO HACIA EL MOUSE
        Vector2 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDir = mousePos - (Vector2)transform.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;

        if (fearConeVisual != null)
        {
            fearConeVisual.transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // 2. DISPARAR CON CLIC IZQUIERDO
        if (Input.GetMouseButtonDown(0)) // Clic izquierdo
        {
            // Dispara la habilidad dinámica que guardamos al presionar la tecla
            TryUseAbility(currentlyAimingSlot);

            // Apagamos el modo apuntar
            isAiming = false;
            if (fearConeVisual != null) fearConeVisual.SetActive(false);

            // Evitar Fire1 al tirar la E
            if (abilityCooldowns.ContainsKey(AbilitySlot.Basic))
            {
                float safetyCooldown = Time.time + 0.2f;
                if (abilityCooldowns[AbilitySlot.Basic] < safetyCooldown)
                {
                    abilityCooldowns[AbilitySlot.Basic] = safetyCooldown;
                }
            }
        }

        // 3. CANCELAR CON CLIC DERECHO
        if (Input.GetMouseButtonDown(1))
        {
            isAiming = false;
            if (fearConeVisual != null) fearConeVisual.SetActive(false);
        }
    }

    private void TryUseAbility(AbilitySlot slot)
    {
        // 1. Tengo la habilidad equipada?
        if (!equippedAbilities.ContainsKey(slot))
        {
            Debug.Log($"No ability in slot {slot}");
            return;
        }

        // 2. Ya no está en cooldown?
        if (Time.time < abilityCooldowns[slot])
        {
            Debug.Log($"Ability {slot} on cooldown");
            return;
        }

        // 3. Get habilidad mediante su key (slot)
        Ability ability = equippedAbilities[slot];


        // --- Calcular Stats Finales ---
        // 4. Valores base de la habilidad
        int finalMinDamage = ability.minDamage;
        int finalMaxDamage = ability.maxDamage;
        int rolledDamage;

        int finalManaCost = ability.manaCost;
        int finalProjectiles = 1;

        // 5. Obtenemos el contenedor de stats correspondiente a este slot
        AbilityStatsContainer slotStats = playerStats.GetContainerForSlot(slot);

        if (slotStats != null)
        {
            // Sumamos todos los stats de forma directa y uniforme
            finalMinDamage += slotStats.damageBonus;
            finalMaxDamage += slotStats.damageBonus;

            finalManaCost += slotStats.manaCostReduction;
            finalProjectiles += slotStats.extraProjectiles;

            // Si el día de mañana agregas reducción de cooldown, 
            // simplemente agregas la línea aquí:
            // float finalCooldown = ability.cooldown - slotStats.cooldownReduction;
        }

        // 6. Asegurarse de que el maná nunca sea negativo
        if (finalManaCost < 0) finalManaCost = 0;

        // 7. Chequear Maná usando el costo final
        if (!playerMana.HasEnoughMana(finalManaCost))
        {
            Debug.Log("Not enough mana!");
            return;
        }

        // --- Si está todo okay, se lanza la habilidad ---

        // 1. Gastar mana
        if (playerMana.SpendMana(finalManaCost))
        {
            // 2. Set cooldown
            abilityCooldowns[slot] = Time.time + ability.cooldown;

            // Avisar a la UI para el efecto visual de cd
            GameEvents.ReportAbilityCooldownStarted(slot, ability.cooldown);

            // Avisar que el player atacó
            GameEvents.ReportPlayerAttack();

            // Calcular rotacion hacia el mouse
            Vector2 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
            Vector2 lookDir = mousePos - (Vector2)firePoint.position;
            float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;

            // Rotacion a partir de ese angulo
            Quaternion projectileRotation = Quaternion.Euler(0, 0, angle);

            // Tirar dados
            // Se usa +1 porque el valor maximo de Random.Range con enteros es "exclusivo"
            rolledDamage = Random.Range(finalMinDamage, finalMaxDamage + 1);

            // 3. Lanzar habilidad
            if (ability.projectilePrefab != null)
            {
                SpawnProjectiles(ability, angle, finalProjectiles, rolledDamage);

                if (ability.useSound != null)
                {
                    AudioManager.Instance.PlaySoundEffect(ability.useSound);
                }
            }
        }
        else
        {
            Debug.Log("Failed to spend mana!");
            return;
        }


        Debug.Log($"Used ability: {ability.abilityName} (Dmg: {rolledDamage}, Cost: {finalManaCost})");
    }

    private void SpawnProjectiles(Ability ability, float baseAngle, int count, int damage)
    {
        // Las habilidades de cono (como Fear) siempre se lanzan una sola vez
        if (count <= 1 || ability.aimType == AimType.Cone)
        {
            InstantiateProjectile(ability.projectilePrefab, baseAngle, damage);
            return;
        }

        float totalSpread = projectileSpreadAngle * (count - 1);
        float startAngle = baseAngle - (totalSpread / 2f);

        for (int i = 0; i < count; i++)
        {
            float currentAngle = startAngle + (projectileSpreadAngle * i);
            InstantiateProjectile(ability.projectilePrefab, currentAngle, damage);
        }
    }

    private void InstantiateProjectile(GameObject prefab, float angle, int damage)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        GameObject projObj = Instantiate(prefab, firePoint.position, rotation);

        if (projObj.TryGetComponent(out Projectile projScript))
        {
            projScript.Initialize(damage, gameObject);
        }
    }
}
