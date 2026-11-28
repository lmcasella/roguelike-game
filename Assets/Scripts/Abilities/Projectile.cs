using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Proyectil de Player
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime;

    [Header("Configuración de Bando")]
    [Tooltip("Marcar en true SOLO en los proyectiles de los enemigos")]
    [SerializeField] private bool isEnemyProjectile = false;

    // Daño final que envia PlayerAbilities
    protected int damage;

    private Rigidbody2D rb;

    // Prevenir que al impactar un objeto que está cerca del Player le haga daño igual antes de destruirse
    protected bool hasHit = false;
    protected GameObject owner;

    public void SetProjSpeed(int value) { speed = value; }

    private void OnEnable()
    {
        // Suscribirse al evento
        GameEvents.OnRoomCleared += DestroyProjectile;
    }

    private void OnDisable()
    {
        // Desuscribirse del evento
        GameEvents.OnRoomCleared -= DestroyProjectile;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Destruir projectil
        Destroy(gameObject, lifetime);
    }

    // Start is called before the first frame update
    void Start()
    {
        // Se mueve hacia adelante
        rb.velocity = transform.right * speed;   
    }

    // Funcion que PlayerAbilities llama para crear el proyectil e indicar cuanto daño hace
    public void Initialize(int damageAmount, GameObject shooter = null)
    {
        this.damage = damageAmount;
        this.owner = shooter;

        if (owner != null)
        {
            Collider2D myCollider = GetComponent<Collider2D>();
            Collider2D ownerCollider = owner.GetComponent<Collider2D>();

            if (myCollider != null && ownerCollider != null)
            {
                Physics2D.IgnoreCollision(myCollider, ownerCollider);
            }
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;
        if (collision.isTrigger) return;
        if (owner != null && collision.gameObject == owner) return;

        hasHit = true;

        SystemHealth health = collision.GetComponentInParent<SystemHealth>();
        if (health != null)
        {
            health.DealDamage(damage);
        }

        Destroy(gameObject);
    }

    public void DestroyProjectile()
    {
        if (isEnemyProjectile)
        {
            Destroy(gameObject);
        }
    }
}
