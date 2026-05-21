using UnityEngine;

public class DamageOnDrop : MonoBehaviour
{


    public Transform attachPoint;

    private TargetJoint2D targetJoint;

    private bool inRangeOfPickUp;

    private M_Enemy m_Enemy;

    private bool timerActive;

    public float currentTime;

    private bool letGo = false;

    void Start()
    {
        targetJoint = gameObject.GetComponent<TargetJoint2D>();
        targetJoint.enabled = false;
        m_Enemy = gameObject.GetComponent<M_Enemy>();
        currentTime = 0;
    }


    void Update()
    {
        if (targetJoint == null)
        {
            targetJoint = gameObject.AddComponent<TargetJoint2D>();
        }


        targetJoint.target = attachPoint.position;

        if (Input.GetMouseButton(0) && inRangeOfPickUp)
        {
            targetJoint.enabled = true;
           
            letGo = false;
            
        }

        if (Input.GetMouseButtonUp(0))
        {
            targetJoint.enabled = false;
            letGo = true;
            StartTimer();
        }
        if (!inRangeOfPickUp)
        {
            targetJoint.enabled = false;
            letGo = true;
            StartTimer();
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            targetJoint.enabled = false;
            letGo = true;
            StartTimer();
        }

        if (timerActive)
        {
            currentTime = currentTime + Time.deltaTime;
        }
    }



    private void OnTriggerEnter2D(Collider2D collider2D)
    {

        if (collider2D.CompareTag("AttachPoint"))
        {
            inRangeOfPickUp = true;
        }
        if (collider2D.CompareTag("Ground") && letGo)
        {
            
            if (currentTime > 0 && currentTime < 1.1)
            {
                Debug.Log("1T");
            }
            if (currentTime > 1 && currentTime < 2.1)
            {
                Debug.Log("2T");
            }
            if (currentTime > 2)
            {
                Debug.Log("3T");
            }
            StopTimer();
           
        }
    }

    private void OnTriggerStay2D(Collider2D collider2D)
    {

        if (collider2D.CompareTag("StickObjectStop"))
        {
            inRangeOfPickUp = false;
        }
        else
        {

        }
        if (collider2D.CompareTag("Ground"))
        {
            m_Enemy.enabled = true;
            timerActive = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("AttachPoint"))
        {
            inRangeOfPickUp = false;
        }
        if (collision.CompareTag("Ground"))
        {
            m_Enemy.enabled = false;
        }
    }

    private void StartTimer()
    {
        timerActive = true;
    }
    private void StopTimer()
    {
        timerActive = false;
        currentTime = 0;
    }
}
