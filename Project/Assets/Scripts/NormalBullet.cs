using UnityEngine;

public class NormalBullet : Bullet
{
    protected override void Start()
    {
        disTimer = disTime;
    }

    protected override void Update()
    {
        GameStateCheck();

        disTimer -= Time.deltaTime;
        if (transform.position.y <= BOTTOM || disTimer <= 0 || hit)
        {
            Destroy(gameObject);
        }

        transform.position += transform.up * speed * Time.deltaTime;
    }
}
