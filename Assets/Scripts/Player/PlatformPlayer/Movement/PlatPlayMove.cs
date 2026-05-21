using System;
using System.Collections;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class PlatPlayMove : MonoBehaviour
{

    [SerializeField]
    private Animator animator;

    public float moveSpeed;

    public float acceleration;

    public float decceleration;

    public float velPower;

    private Rigidbody2D rb;
    private float horizontal;

    public float jumpForce;


    public Vector2 groundCheckSize;
    public float castDistance;
    public LayerMask groundLayer;
    

    public float jumpDel;

    [SerializeField]
    private Transform rhyanSpawnPoint;

    [SerializeField]
    private GameObject realRhyan;

    private bool jumpNow;

    private Collider2D c2d;

    public float fiction;

    public float nofiction;

    public float howMuchFloat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        c2d = GetComponent<Collider2D>();

        


    }

    private void Awake()
    {
        
        StartCoroutine(AnimaReset());
    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");

        if (horizontal != 0)
        {
            animator.SetBool("walk", true);

        }
        else
        {
            animator.SetBool("walk", false);
        }

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {

            animator.SetBool("Jump", true);


        }
      

     

        if (IsGrounded())
        {
            animator.SetBool("Land", true);
        }
        else
        {

            animator.SetBool("Land", false);
        }

        if (IsGrounded()) 
        {
            c2d.sharedMaterial.friction = fiction;
            rb.sharedMaterial.friction = fiction;
        }
        if (IsGrounded() == false)
        {
            c2d.sharedMaterial.friction = nofiction;
            rb.sharedMaterial.friction = nofiction;
        }

        Jump();
        Floating();
        
        if (Input.GetMouseButtonDown(0) && IsGrounded())
        {
            Attack();
        }
       


    }

    private void Floating()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded() == false) 
        {
            rb.gravityScale = howMuchFloat;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0);
            animator.SetBool("Floating", true);
        }

        if (Input.GetKeyUp(KeyCode.Space) || IsGrounded() == true) 
        {
            rb.gravityScale = 1f;
            animator.SetBool("Floating", false);
        }
    }

    public bool IsGrounded()
    {
        if (Physics2D.BoxCast(transform.position, groundCheckSize, 0, -transform.up, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Attack()
    {
        animator.SetBool("Attack", true);
        StartCoroutine(AttackNeed());
    }

    public void Jump()
    {
        if (IsGrounded() == true && Input.GetKeyDown(KeyCode.Space))
        {
            
            StartCoroutine(JumpNeed());
        }

        if (IsGrounded() == false)
        {
            StopCoroutine(JumpNeed());
        }

    }

    private IEnumerator AttackNeed()
    {
        yield return new WaitForSeconds(0.02f);
        animator.SetBool("Attack", false);
        StopCoroutine(AttackNeed());
    }

    private IEnumerator JumpNeed()
    {
        
        yield return new WaitForSeconds(0.01f);
        animator.SetBool("Jump", false);
        animator.SetBool("Land", false);
        yield return new WaitForSeconds(jumpDel);
        animator.SetBool("Land", false);

        if (IsGrounded() == true)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        StopCoroutine(JumpNeed());

    }

    private IEnumerator AnimaReset()
    {
        yield return new WaitForSeconds(0.02f);
        
        yield return new WaitForSeconds(0.01f);
        StopCoroutine(AnimaReset());
    }

    private void FixedUpdate()
    {
        float targetSpeed = horizontal * moveSpeed;

        float speedDif = targetSpeed - rb.linearVelocity.x;

        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : decceleration;

        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelRate, velPower) * Mathf.Sign(speedDif);


        rb.AddForce(movement * Vector2.right);



        if (horizontal > 0)
        {
            gameObject.transform.localScale = new Vector3(1, 1, 1);

        }
        if (horizontal < 0)
        {
            gameObject.transform.localScale = new Vector3(-1, 1, 1);

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, groundCheckSize);
    }
}
