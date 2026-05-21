using UnityEngine;

public class HandCloser : MonoBehaviour
{

    public Sprite sp1, sp2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            GetComponent<SpriteRenderer>().sprite = sp2;
        }

        if (Input.GetMouseButtonUp(0))
        {

            GetComponent<SpriteRenderer>().sprite = sp1;

        }
    }
}
