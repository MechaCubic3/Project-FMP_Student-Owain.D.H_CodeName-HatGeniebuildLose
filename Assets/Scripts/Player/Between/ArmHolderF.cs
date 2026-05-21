using UnityEngine;


public class ArmHolderF : MonoBehaviour
{

    public float speed;

    public float distanceBetween;

    public GameObject Pplayer;

    private float distance;

    private float horizontal;

    private bool flipLock = true;

    void Update()
    {
        distance = Vector2.Distance(transform.position, Pplayer.transform.position);
        Vector2 direction = Pplayer.transform.position - transform.position;
        direction.Normalize();


        if (distance < distanceBetween)
        {
            transform.position = Vector2.MoveTowards(this.transform.position, Pplayer.transform.position, speed * Time.deltaTime);

        }

        horizontal = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            flipLock = false;

        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {

 
            flipLock = true;
        }
    }

    private void FixedUpdate()
    {
        if (flipLock == true)
        {
            if (horizontal > 0)
            {
                gameObject.transform.localScale = new Vector3(1, 1, 1);

            }
            if (horizontal < 0)
            {
                gameObject.transform.localScale = new Vector3(-1, 1, 1);

            }
        }

    }
}
