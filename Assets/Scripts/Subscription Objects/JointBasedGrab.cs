using UnityEngine;

public class JointBasedGrab : MonoBehaviour
{
    
    
    public Transform attachPoint;

    private TargetJoint2D targetJoint;

    private bool inRangeOfPickUp;

    public GameObject StopStick;

    void Start()
    {
        targetJoint = gameObject.GetComponent<TargetJoint2D>();
        targetJoint.enabled = false;
        StopStick.SetActive(false);
        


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
            StopStick.SetActive(true);
        }

        if (Input.GetMouseButtonUp(0))
        {
            targetJoint.enabled = false;
            StopStick.SetActive(false);
        }
        if (!inRangeOfPickUp)
        {
            targetJoint.enabled = false;
            StopStick.SetActive(false);
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            targetJoint.enabled = false;
            StopStick.SetActive(false);
        }
    }



    private void OnTriggerEnter2D(Collider2D collider2D)
    {

        if (collider2D.CompareTag("AttachPoint"))
        {
            inRangeOfPickUp = true;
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

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("AttachPoint"))
        {
            inRangeOfPickUp = false;
        }

    }
}
