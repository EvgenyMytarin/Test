using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float _speed = 2.0f;

    private float leftBorder = -9f;
    private float rightBorder = 9f;

    [SerializeField]
    private Player _player;

    private Animator _anim;
    private Collider2D _collider;

    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    private AudioClip _explosionSoundClip;

    [SerializeField]
    private GameObject _enemyLaserPrefab;

    private SpawnManager _spawnManager;

    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        if (_player == null)
        {
            Debug.LogError("Player is not found");
        }

        _anim = GetComponent<Animator>();
        if (_anim == null)
        {
            Debug.LogError("The Animator is not found");
        }

        _collider = GetComponent<Collider2D>();
        if (_collider == null)
        {
            Debug.LogError("The Collider2D is not found");
        }

        if (_audioSource == null)
        {
            Debug.LogError("Audio Source is NULL");
        }

        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        if (_spawnManager == null)
        {
            Debug.LogError("SpawnManager is not found");
        }

        SetRandomSpeed();
        StartCoroutine(SpawnLaser());
    }

    void SetRandomSpeed()
    {
        _speed = Random.Range(2.0f, 5.0f);
    }

    void Update()
    {
        CalculateMovement();
    }

    void CalculateMovement()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);

        if (transform.position.y <= -6f)
        {
            float randomX = Random.Range(leftBorder, rightBorder);
            transform.position = new Vector3(randomX, 8, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            StopAllCoroutines();
            Player player = other.transform.GetComponent<Player>();

            if (player != null)
            {
                player.Damage();
            }
            _anim.SetTrigger("OnEnemyDeath");
            _speed = 0;
            _collider.enabled = false;

            _audioSource.clip = _explosionSoundClip;
            _audioSource.Play();

            _spawnManager.EnemyDestroyed();

            Destroy(this.gameObject, 2.5f);
        }

        if(other.tag == "Laser")
        {
            StopAllCoroutines();
            Destroy(other.gameObject);
            if(_player != null)
            {
                _player.AddScore(20);
            }
            _anim.SetTrigger("OnEnemyDeath");
            _speed = 0;
            _collider.enabled = false;

            _audioSource.clip = _explosionSoundClip;
            _audioSource.Play();

            _spawnManager.EnemyDestroyed();

            Destroy(this.gameObject, 2.5f);
        }
    }

    IEnumerator SpawnLaser()
    {
        while (true)
        {
            GameObject newEnemy = Instantiate(_enemyLaserPrefab, transform.position, Quaternion.identity);

            //newEnemy.transform.parent = _enemyContainer.transform;

            yield return new WaitForSeconds(3f);
        }
    }
}
