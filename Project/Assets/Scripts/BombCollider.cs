using UnityEngine;

public class BombCollider : MonoBehaviour
{
    [SerializeField] Bomb parent;

    void OnTriggerEnter2D(Collider2D collision)
    {
        // ìGÇ∆ÇÃè’ìÀîªíË
        if (parent.GetIsPlayer())
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
                enemy.IsDamaged();
            }
            if (collision.gameObject.CompareTag("EnemyBullet"))
            {
                Destroy(collision.gameObject);
            }
        }
        else
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                PlayerController player = collision.gameObject.GetComponent<PlayerController>();
                player.IsDamaged();
            }
            if (collision.gameObject.CompareTag("PlayerBullet"))
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
