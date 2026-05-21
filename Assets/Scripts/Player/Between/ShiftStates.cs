using UnityEngine;


public class ShiftStates : MonoBehaviour
{
    public GameObject Arm;

    public GameObject PlatPlay;

    [SerializeField]
    private Transform TranPos;

    [SerializeField]
    private GameObject PlatFormPlay;

    [SerializeField]
    private Transform MakeArmUp;

    [SerializeField]
    private GameObject realRhyan;

    [SerializeField]
    private Transform HandSa;

    [SerializeField]
    private GameObject Pointer;

    public float speed;

    public float distanceBetween;

    public GameObject Pplayer;

    private float distance;

    

    public Vector2 groundCheckSize;
    public float castDistance;
    public LayerMask groundLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Arm.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
            if (Input.GetKeyDown(KeyCode.LeftShift) && IsGrounded())
            {

                PlatFormPlay.SetActive(false);
                realRhyan.transform.position = MakeArmUp.position;
                Pointer.transform.position = HandSa.position;


            Arm.SetActive(true);
                Debug.Log("ArmAct");
            }
        
     

        if (Input.GetKeyUp(KeyCode.LeftShift) || !IsGrounded())
        {
            Pointer.transform.position = HandSa.position;
            PlatFormPlay.SetActive(true);

           
            Arm.SetActive(false);

            
        }

        distance = Vector2.Distance(transform.position, Pplayer.transform.position);
        Vector2 direction = Pplayer.transform.position - transform.position;
        direction.Normalize();


        if (distance < distanceBetween)
        {
            transform.position = Vector2.MoveTowards(this.transform.position, Pplayer.transform.position, speed * Time.deltaTime);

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
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, groundCheckSize);
    }
}
