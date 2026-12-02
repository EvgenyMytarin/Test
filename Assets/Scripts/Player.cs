using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{  
    [SerializeField]
    private float _speedDefault = 10.0f;

    [SerializeField]
    private float _speedBoost = 10.0f;

    private float _speedCurrent;

    [SerializeField]
    private GameObject _laserPrefab;

    [SerializeField]
    private GameObject _tripleShotLaserPrefab;

    [SerializeField]
    private float _fireRateDefault = 0.4f;

    [SerializeField]
    private float _fireRateBoost = 0.1f;

    private float _fireRateCurrent = 0.4f;

    private float _canFire = -0.2f;

    [SerializeField]
    private int _lives = 3;
    private SpawnManager _spawnManager;

    [SerializeField]
    private bool _isTripleShotActive = false;

    [SerializeField]
    private bool _isShieldActive = false;

    [SerializeField]
    private bool _isSpeedBoostActive = false;

    [SerializeField]
    private GameObject _shiledVisualizer;

    [SerializeField]
    private int _score = 0;

    private UIManager _uiManager;

    [SerializeField]
    private GameObject _LeftEngine, _RightEngine;

    [SerializeField]
    private AudioClip _laserSoundClip;

    [SerializeField]
    private GameObject _explosionPrefab;

    void Start()
    {
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();

        if (_uiManager == null)
        {
            Debug.LogError("The UI Manager is NULL");
        }

        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();

        if(_spawnManager == null)
        {
            Debug.LogError("The Spawn Manager is NULL");
        }

            _speedCurrent = _speedDefault;
        _fireRateCurrent = _fireRateDefault;
        transform.position = Vector3.zero;
    }

    void PlayLaserSound()
    {
        GameObject soundGameObject = new GameObject("LaserAudio");
        soundGameObject.transform.position = transform.position;
        AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();
        audioSource.clip = _laserSoundClip;
        audioSource.volume = 0.5f;
        audioSource.spatialBlend = 0f; // 2D звук
        audioSource.Play();
        Destroy(soundGameObject, _laserSoundClip.length);
    }

    void Update()
    {
        CalculateMovement();

        if (Input.GetKey(KeyCode.Space) && Time.time > _canFire)
        {
            ShootLaser();
        }
    }

    void ShootLaser()
    {
        _canFire = Time.time + _fireRateCurrent;

        if (!_isTripleShotActive)
            Instantiate(_laserPrefab, transform.position + new Vector3(0, 0.4f, 0), Quaternion.identity);
        else
            Instantiate(_tripleShotLaserPrefab, transform.position, Quaternion.identity);

        PlayLaserSound();
    }

    void CalculateMovement()
    {
        float horizontalInput = _isSpeedBoostActive ? Input.GetAxisRaw("Horizontal") : Input.GetAxis("Horizontal");
        float verticalInput = _isSpeedBoostActive ? Input.GetAxisRaw("Vertical") : Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontalInput, verticalInput, 0);

        if (!_isSpeedBoostActive || direction != Vector3.zero)
        {
            transform.Translate(direction * _speedCurrent * Time.deltaTime);
        }

        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -10f, 10f), Mathf.Clamp(transform.position.y, -4.6f, 6.4f), 0);
    }

    public void Damage()
    {
        if (_isShieldActive)
        {
            _isShieldActive = false;
            _shiledVisualizer.SetActive(false);
            return;
        }

        _lives--;

        Instantiate(_explosionPrefab, transform.position, Quaternion.identity);

        if (_lives == 2)
            _LeftEngine.SetActive(true);

        if (_lives == 1)
            _RightEngine.SetActive(true);

        _uiManager.UpdateLives(_lives);

        if (_lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            Destroy(this.gameObject);
        }
    }

    public void ActiveShield()
    {
        _isShieldActive = true;
        _shiledVisualizer.SetActive(true);
    }

    public void TripleShotActive()
    {
        _isTripleShotActive = true;
        StartCoroutine(TripleShot());
    }

    IEnumerator TripleShot()
    {
        yield return new WaitForSeconds(5.0f);
        _isTripleShotActive = false;
    }

    public void SpeedBoostActive()
    {
        _speedCurrent = _speedBoost;
        _fireRateCurrent = _fireRateBoost;
        _isSpeedBoostActive = true;
        StartCoroutine(SpeedBoost());
    }

    IEnumerator SpeedBoost()
    {
        yield return new WaitForSeconds(5.0f);
        _isSpeedBoostActive = false;
        _speedCurrent = _speedDefault;
        _fireRateCurrent = _fireRateDefault;
    }

    public void AddScore(int score)
    {
        _score += score;
        _uiManager.UpdateScore(_score);
    }
}