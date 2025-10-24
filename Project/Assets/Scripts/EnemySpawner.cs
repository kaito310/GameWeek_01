using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemies;
    [SerializeField] float spawnTime;
    float spawnTimer;

    [Header("各敵の生成位置")]
    [SerializeField] Transform[] normalPos;
    [SerializeField] Transform[] missilePos;
    [SerializeField] Transform[] bombPos;

    /* インデックスを、上記の「～Pos」に合わせる */
    List<bool> normalExists = new List<bool>();
    List<bool> missileExists = new List<bool>();
    List<bool> bombExists = new List<bool>();

    [SerializeField] PlayerController player;
    [SerializeField] GameManager gameManager;

    void Start()
    {
        for (int i = 0; i < normalPos.Length; i++)
        {
            normalExists.Add(false);
        }

        for (int i = 0; i < missilePos.Length; i++)
        {
            missileExists.Add(false);
        }
        
        for (int i = 0; i < bombPos.Length; i++)
        {
            bombExists.Add(false);
        }

        spawnTimer = 2;
    }

    void Update()
    {
        if (player.GetHP() <= 0) return;

        if (spawnTimer <= 0)
        {
            Spawn();
            spawnTimer = spawnTime;
        }
        spawnTimer -= Time.deltaTime;
    }

    void Spawn()
    {
        bool normalCheck = false;
        bool missileCheck = false;
        bool bombCheck = false;

        /* 各敵の数が、限界値を迎えるまで生成する */
        while (!(normalCheck && missileCheck && bombCheck))
        {
            // 通常弾
            if (gameManager.GetEnemyAmount(EnemyType.NORMAL) < gameManager.GetEnemyLimit(EnemyType.NORMAL))
            {
                int rand = RandomIdx(normalExists);
                GameObject enemy = Instantiate(enemies[0], normalPos[rand].position, Quaternion.identity);
                EnemyController enemyScript = enemy.GetComponent<EnemyController>();
                enemyScript.SetPlayerController(player);
                enemyScript.SetGameManager(gameManager);
                gameManager.AddEnemyAmount(EnemyType.NORMAL);

                normalExists[rand] = true;
            }
            else
            {
                normalCheck = true;
            }

            // 追尾弾
            if (gameManager.GetEnemyAmount(EnemyType.MISSILE) < gameManager.GetEnemyLimit(EnemyType.MISSILE))
            {
                int rand = RandomIdx(missileExists);
                GameObject enemy = Instantiate(enemies[1], missilePos[rand].position, Quaternion.identity);
                EnemyController enemyScript = enemy.GetComponent<EnemyController>();
                enemyScript.SetPlayerController(player);
                enemyScript.SetGameManager(gameManager);
                gameManager.AddEnemyAmount(EnemyType.MISSILE);

                missileExists[rand] = true;
            }
            else
            {
                missileCheck = true;
            }

            // ボム
            if (gameManager.GetEnemyAmount(EnemyType.BOMB) < gameManager.GetEnemyLimit(EnemyType.BOMB))
            {
                int rand = RandomIdx(bombExists);
                GameObject enemy = Instantiate(enemies[2], bombPos[rand].position, Quaternion.identity);
                EnemyController enemyScript = enemy.GetComponent<EnemyController>();
                enemyScript.SetPlayerController(player);
                enemyScript.SetGameManager(gameManager);
                gameManager.AddEnemyAmount(EnemyType.BOMB);

                bombExists[rand] = true;
            }
            else
            {
                bombCheck = true;
            }
        }
    }

    /// <summary>
    /// ランダムなインデックスを生成する関数
    /// </summary>
    /// <param name="_exists">インデックスを得たい敵に対応する配列</param>
    /// <returns>生成できる位置のインデックス</returns>
    int RandomIdx(List<bool> _exists)
    {
        /* ランダムなインデックスを生成し、まだいないところを探す */
        int rand = 0;
        int idx = 0;
        do
        {
            rand = Random.Range(0, _exists.Count);
        } while (_exists[rand] && idx++ < _exists.Count - 1);
        return rand;
    }
}
