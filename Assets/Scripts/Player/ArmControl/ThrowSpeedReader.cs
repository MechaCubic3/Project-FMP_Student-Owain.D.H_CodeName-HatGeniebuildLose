using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
public class ThrowSpeedReader : MonoBehaviour
{
    public float speed = 1;

    public Vector3 oldPosition;

    public Transform target;

    public float stoppingDistance = 0.1f;

    private Rigidbody2D rb;

    [SerializeField]
    private Transform rhyanSpawnPoint;

    [SerializeField]
    private GameObject realRhyan;



    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        realRhyan.SetActive(false);
    }

    private void FixedUpdate()
    {
        

        if (Input.GetMouseButtonUp(0))
        {
            //realRhyan.SetActive(true);

            realRhyan.transform.position = rhyanSpawnPoint.position;
            realRhyan.transform.rotation = rhyanSpawnPoint.rotation;

            StartCoroutine(StopDashing());
        }

        moveTo();

        Vector2 targetPosition = target.position;
        Vector2 currentPosition = transform.position;

        float distance = Vector2.Distance(currentPosition, targetPosition);

        if (distance > stoppingDistance)
        {
            Vector2 directionOfTravel = targetPosition - currentPosition;
            directionOfTravel.Normalize();

            rb.MovePosition(currentPosition + (directionOfTravel * speed * Time.deltaTime));
        }
    }

    private IEnumerator StopDashing()
    {
        yield return new WaitForSeconds(0.5f);
        realRhyan.SetActive(false);
        StopCoroutine(StopDashing());
    }

    private void moveTo()
    {
       
    }


}
