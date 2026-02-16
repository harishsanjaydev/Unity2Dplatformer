using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] protected float damage=2f;

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            collision.GetComponent<Healthsystem>().TakeDamage(damage);
    }
}