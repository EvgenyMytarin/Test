using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField]
    private Transform _player;
    [SerializeField]
    private float _parallaxEffect = 0.5f;

    private Vector3 _lastPlayerPosition;
    private float _textureUnitSizeX;

    void Start()
    {
        if (_player != null)
        {
            _lastPlayerPosition = _player.position;

            Sprite sprite = GetComponent<SpriteRenderer>().sprite;
            Texture2D texture = sprite.texture;
            _textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
        }
    }

    void LateUpdate()
    {
        if (_player == null)
            return;

        Vector3 deltaMovement = _player.position - _lastPlayerPosition;
        transform.position += new Vector3(deltaMovement.x * _parallaxEffect, 0, 0);
        _lastPlayerPosition = _player.position;

        if (Mathf.Abs(_player.position.x - transform.position.x) >= _textureUnitSizeX)
        {
            float offsetPositionX = (_player.position.x - transform.position.x) % _textureUnitSizeX;
            transform.position = new Vector3(_player.position.x + offsetPositionX, transform.position.y);
        }
    }
}