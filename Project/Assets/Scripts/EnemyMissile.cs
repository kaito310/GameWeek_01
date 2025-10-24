using UnityEngine;

public class EnemyMissile : Bullet
{
    [Header("向きをプレイヤーに合わせる頻度"), SerializeField]
    float dirUpdateTime;
    [Header("この時間が経過したら、追尾を止める"), SerializeField]
    float homingTime;

    GameObject playerObj;
    
    float dirUpdateTimer;
    float homingTimer;

    protected override void Start()
    {
        disTimer = disTime;
        dirUpdateTimer = dirUpdateTime;
        homingTimer = homingTime;
      //  playerObj = GameObject.FindWithTag("Player");
    }

    protected override void Update()
    {
        GameStateCheck();

        disTimer -= Time.deltaTime;
        if (transform.position.y <= BOTTOM || disTimer <= 0 || hit)
        {
            Destroy(gameObject);
        }

        // 何秒かに一度、角度を変更
        if (dirUpdateTimer <= 0 && homingTimer > 0)
        {
            Vector2 dir = player.transform.position - transform.position;
            float rad = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            // 向きの調整
            transform.rotation = Quaternion.AngleAxis(rad - 90.0f, Vector3.forward);
            dirUpdateTimer = dirUpdateTime;
        }
        else
        {
            dirUpdateTimer -= Time.deltaTime;
        }
        if (homingTimer > 0)
        {
            homingTimer -= Time.deltaTime;
        }

        transform.position += transform.up * speed * Time.deltaTime;
    }
}
