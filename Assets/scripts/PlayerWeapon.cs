using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(PlayerInput))]
public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.15f; // Jeda antar tembakan (detik)

    private PlayerInput _input;
    private ObjectPool<Bullet> _bulletPool;
    private float _nextFireTime;

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();

        // Inisialisasi Object Pool bawaan Unity
        _bulletPool = new ObjectPool<Bullet>(
            createFunc: () => Instantiate(bulletPrefab),
            actionOnGet: bullet => bullet.gameObject.SetActive(true),
            actionOnRelease: bullet => bullet.gameObject.SetActive(false),
            actionOnDestroy: bullet => Destroy(bullet.gameObject),
            collectionCheck: true,
            defaultCapacity: 20,
            maxSize: 50
        );
    }

    private void Update()
    {
        if (_input.isFiring && Time.time >= _nextFireTime)
        {
            Fire();
            _nextFireTime = Time.time + fireRate;
        }
    }

    private void Fire()
    {
        Bullet bullet = _bulletPool.Get();
        bullet.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);
        bullet.Initialize(_bulletPool.Release);
    }
}
