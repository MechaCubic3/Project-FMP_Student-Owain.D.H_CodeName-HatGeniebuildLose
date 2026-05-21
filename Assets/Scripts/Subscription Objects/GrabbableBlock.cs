using Unity.VisualScripting;
using UnityEngine;

public class GrabbableBlock : MonoBehaviour
{
    public GameObject Hand;

    public GameObject Mouse;

    public float speed;

    public float distanceBetween;

    private float distance;


    public float jumpForce;

    public Vector2 groundCheckSize;
    public float castDistance;
    public LayerMask groundLayer;

   

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       
        if (Input.GetMouseButton(0) && IsGrounded())
        {
            Point();
            Rotate();
            rb.gravityScale = 0;
        }

        if (Input.GetMouseButtonUp(0) && IsGrounded()) 
        {

            rb.gravityScale = 5;
            
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {

            rb.gravityScale = 5;

        }
    }

    public bool IsGrounded()
    {
        if (Physics2D.BoxCast(transform.position, groundCheckSize, 0, -transform.right, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    void Point()
    {
        distance = Vector2.Distance(transform.position, Hand.transform.position);
        Vector2 direction = Hand.transform.position - transform.position;
        direction.Normalize();
       

        if (distance < distanceBetween)
        {

            
            transform.position = Vector2.MoveTowards(this.transform.position, Hand.transform.position, speed * Time.deltaTime);
        }

   
    }

    void Rotate()
    {
        distance = Vector2.Distance(transform.position, Mouse.transform.position);
        Vector2 direction = Mouse.transform.position - transform.position;
        direction.Normalize();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (distance < distanceBetween)
        {

            transform.rotation = Quaternion.Euler(Vector3.forward * angle);
        }     
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, groundCheckSize);
    }
}
