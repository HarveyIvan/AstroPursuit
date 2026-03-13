using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject enemyPrefab;
    public float minInstantiateValue;
    public float maxInstantiateValue;
    public float enemyDestroyTime = 10f;

    public int enemiesDestroyed = 0;
    public int enemiesNeededToAdvance = 10;
    public bool isFinalLevel = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        InvokeRepeating("InstantiateEnemy", 1f, 1f);
    }

    void InstantiateEnemy()
    {
        Vector3 enemypos = new Vector3(Random.Range(minInstantiateValue, maxInstantiateValue), 5f, 0f);
        GameObject enemy = Instantiate(enemyPrefab, enemypos, Quaternion.Euler(0f, 0f, 180f));
        Destroy(enemy, enemyDestroyTime);
    }

    public void EnemyDestroyed()
    {
        enemiesDestroyed++;

        if (enemiesDestroyed >= enemiesNeededToAdvance)
        {
            if (isFinalLevel)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            else
            {
                SceneManager.LoadScene("Level2");
            }
        }
    }
}