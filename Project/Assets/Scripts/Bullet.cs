using UnityEngine;

public class Bullet : MonoBehaviour
{
    public enum BulletType
    {
        NORMAL = 0, // 通常の弾
        MISSILE,    // 追尾弾（敵のみ）
        BOMB,       // ボム
    }
    [SerializeField] BulletType type;

    [SerializeField] protected bool isPlayer;
    [SerializeField] protected float speed;
    [SerializeField] protected float disTime; // 消えるまでの時間
    protected float disTimer;
    protected const float BOTTOM = -5.0f; // y座標がこれ以下になったら削除する
    protected bool hit = false; // オブジェクトに当たったかどうか
    protected PlayerController player;

    public BulletType GetBulletType() { return type; }
    public bool GetIsPlayer() { return isPlayer; }
    
    public void SetPlayerController(PlayerController _script) { player = _script; }

    protected void GameStateCheck()
    {
        if (player.GetHP() <= 0)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // 敵との衝突判定
        if (isPlayer)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
                enemy.IsDamaged();
                hit = true;
            }
            if (collision.gameObject.CompareTag("EnemyBullet"))
            {
                hit = true;
            }
        }
        else
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                PlayerController player = collision.gameObject.GetComponent<PlayerController>();
                player.IsDamaged();
                hit = true;
            }
            if (collision.gameObject.CompareTag("PlayerBullet"))
            {
                hit = true;
            }
        }
    }
}
