using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeSpan;
    [SerializeField] private int _damage = 10;

    private Rigidbody _rb;

    private void Start()
    {
        Destroy(gameObject, _lifeSpan);
    }

    public void SetUp(Vector3 direction)
    {
        if (_rb == null) _rb = GetComponent<Rigidbody>();
        _rb.velocity = direction * _speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);

        if (!collision.collider.TryGetComponent<LifeController>(out var lifeController)) return;

        lifeController.TakeDamage(_damage);
    }
}
