using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSphere : MonoBehaviour
{
    [SerializeField] private int _damage = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<LifeController>(out var lifeController)) return;
        
        lifeController.TakeDamage(_damage);
    }
}
