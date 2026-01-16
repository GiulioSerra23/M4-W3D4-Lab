using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShootController : MonoBehaviour
{
    [SerializeField] private Bullet _bulletPrefab;    
    [SerializeField] private Transform _shotPoint;
    [SerializeField] private float _fireRate;
    [SerializeField] private float _radius;
    [SerializeField] private float _maxDistance;

    private Camera _cam;
    private float _lastShot;

    private void Awake()
    {
        _cam = Camera.main;
    }

    private bool CanShootNow() => Time.time - _lastShot >= _fireRate;

    private void Shoot()
    {
        Vector3 direction = transform.forward.normalized;

        Bullet cloneBullet = Instantiate(_bulletPrefab, _shotPoint.position, Quaternion.LookRotation(direction));
        cloneBullet.SetUp(direction);
    }

    private void TryToShoot()
    {
        if (!CanShootNow()) return;
        Shoot();
        _lastShot = Time.time;
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            TryToShoot();
        }
    }
}
