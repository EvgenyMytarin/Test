using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;

    [SerializeField]
    private GameObject _enemyContainer;

    [SerializeField]
    private GameObject _asteroidPrefab;

    [SerializeField]
    private GameObject _powerUpContainer;

    [SerializeField]
    private GameObject[] powerups;

    private float leftBorder = -10f;
    private float rightBorder = 10f;

    private bool _stopSpawing = false;

    private int _enemyCount = 0;
    private int _asteroidCount = 0;
    private const int MAX_ENEMIES = 7;
    private const int MAX_ASTEROIDS = 30;

    void Start()
    {
        StartCoroutine(SpawnEnemyRoutine());
        StartCoroutine(SpawnAsteroidRoutine());
        StartCoroutine(SpawnPowerupRoutine());
    }

    IEnumerator SpawnPowerupRoutine()
    {
        while (!_stopSpawing)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(leftBorder, rightBorder), 7.075f, 0);
            int randomPowerup = Random.Range(0, 3);

            GameObject newTripleShot = Instantiate(powerups[randomPowerup], posToSpawn, Quaternion.identity);

            newTripleShot.transform.parent = _powerUpContainer.transform;

            yield return new WaitForSeconds(Random.Range(5.0f, 10.0f));
        }
    }

    IEnumerator SpawnAsteroidRoutine()
    {
        while (!_stopSpawing && _asteroidCount < MAX_ASTEROIDS)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(leftBorder, rightBorder), 7.075f, 0);
            GameObject newEnemy = Instantiate(_asteroidPrefab, posToSpawn, Quaternion.identity);

            newEnemy.transform.parent = _enemyContainer.transform;
            _asteroidCount++;

            yield return new WaitForSeconds(Random.Range(0.1f, 1.0f));
        }
    }

    IEnumerator SpawnEnemyRoutine()
    {
        while (!_stopSpawing && _enemyCount < MAX_ENEMIES)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(leftBorder, rightBorder), 7.075f, 0);
            GameObject newEnemy = Instantiate(_enemyPrefab, posToSpawn, Quaternion.identity);

            newEnemy.transform.parent = _enemyContainer.transform;
            _enemyCount++;

            yield return new WaitForSeconds(Random.Range(1.5f, 3.0f));
        }
    }

    public void OnPlayerDeath()
    {
        _stopSpawing = true; 
    }

    public void EnemyDestroyed()
    {
        _enemyCount--;
        if (_enemyCount < 0) _enemyCount = 0;
    }

    public void AsteroidDestroyed()
    {
        _asteroidCount--;
        if (_asteroidCount < 0) _asteroidCount = 0;
    }
}