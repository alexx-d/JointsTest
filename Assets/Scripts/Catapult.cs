using UnityEngine;

public class Catapult : MonoBehaviour
{
    [SerializeField] private SpringJoint _springJoint;
    [SerializeField] private Rigidbody _spoon;
    [SerializeField] private Transform _projectileSpawnPoint;
    [SerializeField] private GameObject _projectilePrefab;

    [SerializeField] private float _launchSpringForce = 1000f;
    [SerializeField] private float _resetSpringForce = 0f;

    private GameObject _currentProjectile;

    private void Start()
    {
        _springJoint.spring = _launchSpringForce;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            ChargeCatapult();
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            ReleaseCatapult();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SpawnProjectile();
        }
    }

    private void ChargeCatapult()
    {
        if (_spoon.IsSleeping())
        {
            _spoon.WakeUp();
        }

        _springJoint.spring = _resetSpringForce;
    }

    private void ReleaseCatapult()
    {
        if (_spoon.IsSleeping())
        {
            _spoon.WakeUp();
        }

        _springJoint.spring = _launchSpringForce;

        if (_currentProjectile != null)
        {
            _currentProjectile.transform.SetParent(null);
            _currentProjectile = null;
        }
    }

    public void SpawnProjectile()
    {
        if (_currentProjectile != null)
        {
            Destroy(_currentProjectile);
        }

        if (_projectilePrefab != null && _projectileSpawnPoint != null)
        {
            _currentProjectile = Instantiate(_projectilePrefab, _projectileSpawnPoint.position, _projectileSpawnPoint.rotation);
            _currentProjectile.transform.SetParent(_projectileSpawnPoint);
        }
    }
}