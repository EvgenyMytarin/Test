using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3.0f;

    private float leftBorder = -9f;
    private float rightBorder = 9f;

    [SerializeField]
    private Player _player;

    private Collider2D _collider;

    [SerializeField]
    private GameObject _explosionPrefab;

    private SpriteRenderer _sprite;

    private SpawnManager _spawnManager;

    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        if (_player == null)
        {
            Debug.LogError("Player is not found");
        }

        _collider = GetComponent<Collider2D>();
        if (_collider == null)
        {
            Debug.LogError("The Collider2D is not found");
        }

        _sprite = transform.GetComponent<SpriteRenderer>();
        if (_sprite == null)
        {
            Debug.LogError("The Sprite is not found");
        }

        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        if (_spawnManager == null)
        {
            Debug.LogError("SpawnManager is not found");
        }

        float newScale = Random.Range(0.4f, 0.6f);
        transform.localScale = new Vector3(newScale, newScale, 0);

        float newRotation = Random.Range(0f,360f);
        transform.rotation = new Quaternion(0, 0, newRotation, 0);

        SetRandomSpeed();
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
        transform.Translate(Vector3.down * _speed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, 50 * Time.deltaTime);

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
            Player player = other.transform.GetComponent<Player>();

            if (player != null)
            {
                player.Damage();
            }
            _speed = 0;
            _collider.enabled = false;
            _sprite.enabled = false;

            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);

            _spawnManager.AsteroidDestroyed();

            Destroy(this.gameObject, 2.5f);
        }

        if (other.tag == "Laser")
        {
            Destroy(other.gameObject);
            if (_player != null)
            {
                _player.AddScore(5);
            }
            _speed = 0;
            _collider.enabled = false;
            _sprite.enabled = false;

            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);

            _spawnManager.AsteroidDestroyed();

            Destroy(this.gameObject, 2.5f);
        }
    }
}