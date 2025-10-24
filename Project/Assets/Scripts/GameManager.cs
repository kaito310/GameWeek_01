using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    const string TITLE_SCENE_NAME = "Title";
    const string MAIN_SCENE_NAME = "Main";

    [SerializeField] GameObject gameclearText;
    [SerializeField] GameObject gameoverText;
    [SerializeField] GameObject toTitleButton;
    [SerializeField] Text scoreText;
    int score = 0;

    [SerializeField] Text defeatEnemyText;
    int defeatEnemy = 0;
    const int CLEAR_DEFEAT = 30;

    [Header("Še“G‚ÌŒÀŠE”")]
    public const int NORMAL_LIMIT = 2;
    int normalAmount = 0;
    public const int MISSILE_LIMIT = 2;
    int missileAmount = 0;
    public const int BOMB_LIMIT = 1;
    int bombAmount = 0;

    void Update()
    {
        if (defeatEnemyText != null)
        {
            defeatEnemyText.text = defeatEnemy + " / " + CLEAR_DEFEAT;
        }
        // “|‚µ‚½“G‚Ì”‚ª30‘Ì‚ğ’´‚¦‚½‚çƒNƒŠƒA
        if (defeatEnemy >= CLEAR_DEFEAT)
        {
            GameClear();
        }

        if (Input.GetKey(KeyCode.Escape))
        {
            Exit();
        }
    }

    /// <summary>
    /// “G‚Ì”‚ğ‰ÁZ‚·‚éŠÖ”
    /// ** ¶¬‚µ‚½Û‚ÉŒÄ‚Ô **
    /// </summary>
    /// <param name="_type">“G‚Ìí—Ş</param>
    public void AddEnemyAmount(EnemyType _type)
    {
        switch (_type)
        {
            case EnemyType.NORMAL:
                normalAmount++;
                break;
            case EnemyType.MISSILE:
                missileAmount++;
                break;
            case EnemyType.BOMB:
                bombAmount++;
                break;
        }
    }

    /// <summary>
    /// Še“G‚ÌŒ»İ‚Ì”‚ğæ“¾‚·‚éŠÖ”
    /// </summary>
    /// <param name="_type">“G‚Ìí—Ş</param>
    /// <returns>w’è‚µ‚½“G‚ÌŒ»İ‚Ì”</returns>
    public int GetEnemyAmount(EnemyType _type)
    {
        int amount = 0;
        switch (_type)
        {
            case EnemyType.NORMAL:
                amount = normalAmount;
                break;
            case EnemyType.MISSILE:
                amount = missileAmount;
                break;
            case EnemyType.BOMB:
                amount = bombAmount;
                break;
        }
        return amount;
    }

    /// <summary>
    /// Še“G‚ÌŒÀŠE”‚ğæ“¾‚·‚éŠÖ”
    /// </summary>
    /// <param name="_type">“G‚Ìí—Ş</param>
    /// <returns>w’è‚µ‚½“G‚ÌŒÀŠE”</returns>
    public int GetEnemyLimit(EnemyType _type)
    {
        int limit = 0;
        switch (_type)
        {
            case EnemyType.NORMAL:
                limit = NORMAL_LIMIT;
                break;
            case EnemyType.MISSILE:
                limit = MISSILE_LIMIT;
                break;
            case EnemyType.BOMB:
                limit = BOMB_LIMIT;
                break;
        }
        return limit;
    }

    /// <summary>
    /// ƒXƒRƒA‚ğ‰ÁZ‚·‚éŠÖ”
    /// ** “G‚ª“|‚³‚ê‚½‚ÉŒÄ‚Î‚ê‚é **
    /// </summary>
    /// <param name="_score">“¾‚éƒXƒRƒA</param>
    /// <param name="_type">“G‚Ìƒ^ƒCƒv</param>
    public void AddScore(int _score, EnemyType _type)
    {
        switch (_type)
        {
            case EnemyType.NORMAL:
                normalAmount--;
                break;
            case EnemyType.MISSILE:
                missileAmount--;
                break;
            case EnemyType.BOMB:
                bombAmount--;
                break;
        }

        score += _score;
        defeatEnemy++;
    }

    public void GameClear()
    {
        gameclearText.SetActive(true);
        toTitleButton.SetActive(true);
        scoreText.text = "ScoreF" + score;
    }

    public void GameOver()
    {
        gameoverText.SetActive(true);
        toTitleButton.SetActive(true);
        scoreText.text = "ScoreF" + score;
    }

    /// <summary>
    /// ƒƒCƒ“ƒQ[ƒ€ƒV[ƒ“‚Ö‘JˆÚ
    /// </summary>
    public void GameStart()
    {
        SceneManager.LoadScene(MAIN_SCENE_NAME);
    }

    /// <summary>
    /// ƒ^ƒCƒgƒ‹ƒV[ƒ“‚Ö‘JˆÚ
    /// </summary>
    public void BackTitle()
    {
        SceneManager.LoadScene(TITLE_SCENE_NAME);
    }

    /// <summary>
    /// ƒQ[ƒ€I—¹
    /// </summary>
    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
