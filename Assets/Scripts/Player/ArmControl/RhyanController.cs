using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class RhyanController : MonoBehaviour
{

    public Transform target;
    public float stoppingDistance = 0.1f;
    public float speed = 5f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

  

    private void FixedUpdate()
    {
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
}
