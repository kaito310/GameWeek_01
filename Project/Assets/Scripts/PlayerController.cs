using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    int hp = 3;
    public int GetHP() { return hp; }
    [Header("HP画像"), SerializeField] GameObject[] lifes;
    
    [SerializeField] float invincebleTime; // 無敵時間
    float invincebleTimer;
    bool invincebling; // 無敵時間中かどうか
    [SerializeField] float flashInterval;
    SpriteRenderer spriteRenderer; 

    [SerializeField] GameObject bullet;
    [SerializeField] GameObject bomb;
    [SerializeField] Transform shootPoint;
    [SerializeField] float bulletCoolTime;
    float bulletTimer;
    [SerializeField] float bombCoolTime;
    float bombTimer;

    GameManager gameManager;
    Rigidbody2D rb;

    void Start()
    {
        invincebleTimer = 0;
        bulletTimer = 0;

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (hp <= 0)
        {
            gameManager.GameOver();
            StopCoroutine(Flashing());
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector2(inputX, inputY) * moveSpeed;

        /* 画面外に出ないようにする */
        float posX = transform.position.x;
        float posY = transform.position.y;
        if (posX < -8.5f)
        {
             transform.position = new Vector2(-8.5f, posY);
            rb.linearVelocityX = 0;
        }
        else if (posX > 8.5f)
        {
            transform.position = new Vector2(8.5f, posY);
            rb.linearVelocityX = 0;
        }
        if (posY < -4.5f)
        {
            transform.position = new Vector2(posX, -4.5f);
            rb.linearVelocityY = 0;
        }
        else if (posY > 4.5f)
        {
            transform.position = new Vector2(posX, 4.5f);
            rb.linearVelocityY = 0;
        }

        if (bulletTimer > 0)
        {
            bulletTimer -= Time.deltaTime;
        }
        if (bombTimer > 0)
        {
            bombTimer -= Time.deltaTime;
        }
        if (invincebleTimer > 0)
        {
            invincebleTimer -= Time.deltaTime;
        }

        // 弾を発射
        if (Input.GetKey(KeyCode.Space))
        {
            if (bulletTimer <= 0)
            {
                GameObject obj = Instantiate(bullet, shootPoint.position, Quaternion.identity);
                obj.GetComponent<Bullet>().SetPlayerController(this);
                bulletTimer = bulletCoolTime;
            }
        }

        // ボムを発射
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (bombTimer <= 0)
            {
                GameObject obj = Instantiate(bomb, shootPoint.position, Quaternion.identity);
                obj.GetComponent<Bullet>().SetPlayerController(this);
                bombTimer = bombCoolTime;
            }
        }
    }

    /// <summary>
    /// 無敵時間中の点滅処理
    /// </summary>
    IEnumerator Flashing()
    {
        WaitForSeconds wait = new WaitForSeconds(flashInterval);
        while (invincebleTimer > 0)
        {
            yield return wait;
            spriteRenderer.enabled = false;
            yield return wait;
            spriteRenderer.enabled = true;
        }
    }

    /// <summary>
    /// 敵からダメージを受ける際に呼ばれる関数
    /// </summary>
    public void IsDamaged()
    {
        if (invincebleTimer > 0) return;

        if (--hp == 0) return;

        lifes[hp].SetActive(false); // 画像非表示
        invincebleTimer = invincebleTime;
        StartCoroutine(Flashing());
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            IsDamaged();
        }
    }
}
