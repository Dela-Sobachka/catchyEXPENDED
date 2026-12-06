using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public ObjectSpawner spawner;
    public Text levelText;

    public GameObject crateNormal;
    public GameObject crateValuable;
    public GameObject bomb;
    public GameObject megaBomb;
    public GameObject shield;

    private int currentLevel = 1;
    private int coinsForNextLevel = 100;

    void Start()
    {
        SetupLevel(1);
    }

    void Update()
    {
        if (GameManager.instance.totalCoins >= coinsForNextLevel)
        {
            currentLevel++;
            coinsForNextLevel += 150;
            SetupLevel(currentLevel);
        }
    }

    void SetupLevel(int level)
    {
        if (levelText != null) levelText.text = "Уровень: " + level;

        switch (level)
        {
            case 1:
                spawner.UpdateSpawner(new GameObject[] { crateNormal }, 1.8f, 0.5f);
                Debug.Log("Уровень 1: Обучение");
                break;
            case 2:
                spawner.UpdateSpawner(new GameObject[] { crateNormal, crateValuable, bomb }, 1.5f, 0.8f);
                Debug.Log("Уровень 2: Осторожно, бомбы!");
                break;
            case 3:
                spawner.UpdateSpawner(new GameObject[] { crateNormal, crateValuable, bomb, megaBomb }, 1.2f, 1.0f);
                Debug.Log("Уровень 3: Мега-бомбы!");
                break;
            case 4:
                spawner.UpdateSpawner(new GameObject[] { crateNormal, crateValuable, bomb, bomb, megaBomb }, 0.9f, 1.3f);
                Debug.Log("Уровень 4: Ад!");
                break;
            default:
                spawner.UpdateSpawner(new GameObject[] { crateNormal, crateValuable, bomb, bomb, megaBomb, shield }, 0.7f, 1.6f);
                Debug.Log("Бесконечный режим!");
                break;
        }
    }
}