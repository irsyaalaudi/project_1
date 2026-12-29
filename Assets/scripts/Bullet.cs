using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float maxLifeTime = 2f;

    private Action<Bullet> _returnToPool;
    private float _lifeTimer;
    private bool _isReleased;

    public void Initialize(Action<Bullet> returnAction)
    {
        _returnToPool = returnAction;
        _lifeTimer = maxLifeTime;
        _isReleased = false;
    }

    private void Update()
    {
        // Gerak lurus ke atas sesuai arah rotasi peluru
        transform.Translate(Vector3.up * (speed * Time.deltaTime));

        _lifeTimer -= Time.deltaTime;
        if (_lifeTimer <= 0f)
        {
            ReturnToPool();
        }
    }

    public void ReturnToPool()
    {
        if (_isReleased) return;

        _isReleased = true;
        _returnToPool?.Invoke(this);
    }
}
