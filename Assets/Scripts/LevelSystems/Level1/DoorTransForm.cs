using Unity.Cinemachine;
using UnityEngine;

public class DoorTransForm : MonoBehaviour
{
    public Transform otherDoor;
    public GameObject Player;

    private bool isTouchingDoor;

    public BoxCollider2D mapBound;

     private CinemachineConfiner2D confiner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [System.Obsolete]
    void Start()
    {
        isTouchingDoor = false;
        confiner = FindFirstObjectByType<CinemachineConfiner2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) && isTouchingDoor)
        {
            Player.transform.position = otherDoor.position;
            confiner.BoundingShape2D = mapBound;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            isTouchingDoor = true;
            
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            isTouchingDoor = false;
        }

    }
}
