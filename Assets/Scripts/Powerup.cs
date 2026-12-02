using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Powerup : MonoBehaviour
{
    [SerializeField]
    private float _speed = 4.0f;

    [SerializeField]
    private int powerupID; //TripleShot = 0, SpeedBoost = 1, Shield = 2 

    [SerializeField]
    private AudioClip _powerupSound;

    void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);

        if (transform.position.y <= -6f)
            Destroy(this.gameObject);        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            Player player = collision.transform.GetComponent<Player>();

            if (player != null)
            {
                switch(powerupID)
                {
                    case 0:
                        player.TripleShotActive();
                        break;
                    case 1:
                        player.SpeedBoostActive();
                        break;
                    case 2:
                        player.ActiveShield();
                        break;
                    default:
                        Debug.LogError("Statement is not set");
                        break;
                }
            }

            PlayPowerupSound();

            Destroy(this.gameObject);
        }
    }

    void PlayPowerupSound()
    {
        GameObject soundGameObject = new GameObject("PowerAudio");
        soundGameObject.transform.position = transform.position;
        AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();
        audioSource.clip = _powerupSound;
        audioSource.volume = 1f;
        audioSource.spatialBlend = 0f; // 2D звук
        audioSource.Play();
        Destroy(soundGameObject, _powerupSound.length);
    }
}