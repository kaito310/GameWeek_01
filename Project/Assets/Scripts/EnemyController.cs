using UnityEngine;
using System.Collections;

public enum EnemyType
{
    NORMAL = 0,
    MISSILE,
    BOMB,
}


public class EnemyController : MonoBehaviour
{
    [SerializeField] EnemyType type;

    [SerializeField] float hp;
    [SerializeField] int score;
    [SerializeField] GameObject bullet;
    [SerializeField] Transform shootPoint;
    [SerializeField] float bulletSpawnTime;
    float bulletSpawnTimer;

    [SerializeField] Sprite[] sprite;
    [SerializeField] float flashInterval;
    [SerializeField] float maxFlashTime;
    float flashTimer;

    PlayerController playerController;
    GameManager gameManager;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;

    public void SetPlayerController(PlayerController _script) { playerController = _script; }
    public void SetGameManager(GameManager _script) {  gameManager = _script; }

    void Start()
    {
        bulletSpawnTimer = bulletSpawnTime;
        flashTimer = maxFlashTime;

        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (playerController.GetHP() <= 0) return;

        if (hp <= 0)
        {
            gameManager.AddScore(score, type);
            Destroy(gameObject);
        }

        if (bulletSpawnTimer <= 0)
        {
            Spawn();
            bulletSpawnTimer = bulletSpawnTime;
        }
        else
        {
            bulletSpawnTimer -= Time.deltaTime;
        }

        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;
        }
    }

    void Spawn()
    {
        GameObject obj = Instantiate(bullet, shootPoint.position, shootPoint.rotation);
        obj.GetComponent<Bullet>().SetPlayerController(playerController);
    }

    /// <summary>
    /// 無敵時間中の点滅処理
    /// </summary>
    IEnumerator Flashing()
    {
        WaitForSeconds wait = new WaitForSeconds(flashInterval);
        while (flashTimer > 0)
        {
            if (playerController.GetHP() <= 0) yield break;

            yield return wait;
            spriteRenderer.sprite = sprite[1];
            yield return wait;
            spriteRenderer.sprite = sprite[0];
        }
    }

    /// <summary>
    /// ダメージを受ける際に呼ばれる関数
    /// </summary>
    public void IsDamaged()
    {
        if (--hp == 0) return;

        flashTimer = maxFlashTime;
        StartCoroutine(Flashing());
    }
}
