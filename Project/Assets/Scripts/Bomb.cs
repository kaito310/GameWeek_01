using UnityEngine;

public class Bomb : Bullet
{
    [SerializeField] GameObject explosion;
    [SerializeField] float explodeTime;
    float explodeTimer;
    SpriteRenderer spriteRenderer;

    protected override void Start()
    {
        explodeTimer = explodeTime;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void Update()
    {
        Debug.Log(explosion);
        GameStateCheck();
        if (transform.position.y <= BOTTOM || explosion == null)
        {
            Destroy(gameObject);
        }

        explodeTimer -= Time.deltaTime;
        if ((explodeTimer <= 0 || hit) && !explosion.activeSelf)
        {
            explosion.SetActive(true);
            spriteRenderer.enabled = false;
        }

        // 非表示の時のみ動かす
        if (!explosion.activeSelf)
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }
    }

    /// <summary>
    /// パーティクルの再生が終了したら消す
    /// </summary>
    void OnParticleSystemStopped()
    {
        Destroy(gameObject);
    }
}
