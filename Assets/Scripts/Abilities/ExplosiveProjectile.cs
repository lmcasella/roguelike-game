using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// TODO: No probado todavia
public class ExplosiveProjectile : Projectile
{
    [Header("Configuración Explosiva")]
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private GameObject explosionVFX; // Sistema de particulas
    [SerializeField] private LayerMask damageLayer; // Capas que recibiran daño

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;
        if (collision.isTrigger) return;
        if (owner != null && collision.gameObject == owner) return;
        if (owner == null && collision.CompareTag("Player")) return;

        Explode();
    }

    private void Explode()
    {
        hasHit = true;

        if (explosionVFX != null)
        {
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, damageLayer);

        foreach (var hit in hits)
        {
            SystemHealth targetHealth = hit.GetComponentInParent<SystemHealth>();
            if (targetHealth == null) continue;

            bool isOwner = (owner != null && targetHealth.gameObject == owner) || hit.CompareTag("Player");
            if (!isOwner)
            {
                targetHealth.DealDamage(damage);
            }
        }

        Destroy(gameObject);
    }

    // Dibujar el radio en el editor para verlo
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
