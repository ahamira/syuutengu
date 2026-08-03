using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }
}