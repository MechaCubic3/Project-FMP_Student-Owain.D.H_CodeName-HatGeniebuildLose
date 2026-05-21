using Mono.Cecil.Cil;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

using static UnityEngine.GraphicsBuffer;

public class RhyanLaserSpawner : MonoBehaviour
{
    public GameObject Mouse;

    public float distanceBetween;

    [SerializeField] private Transform _gunPoint;

    [SerializeField] private GameObject RhyanObject;


    [SerializeField] private float _weaponRange = 10f;

    [SerializeField] private LayerMask RayBlock;

    [SerializeField] private LayerMask RayBlock2;

    private float distance;

    private void Update()
    {
        distance = Vector2.Distance(transform.position, Mouse.transform.position);
        Vector2 direction = Mouse.transform.position - transform.position;
        direction.Normalize();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (distance < distanceBetween)
        {

            transform.rotation = Quaternion.Euler(Vector3.forward * angle);

        }

        Shoot();
    }

    private void Shoot()
    {
        

       
            var hit = Physics2D.Raycast(_gunPoint.position, transform.right, _weaponRange, RayBlock, RayBlock2);

            if (hit.collider != null)
            {
                RhyanObject.transform.position = hit.point;
            }
            else
            {
                var endPosition = _gunPoint.position + transform.right * _weaponRange;
                RhyanObject.transform.position = endPosition;
            }
        

    }


}
