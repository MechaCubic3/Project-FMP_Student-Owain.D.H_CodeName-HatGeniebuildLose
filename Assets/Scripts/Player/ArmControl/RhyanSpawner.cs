using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class RhyanSpawner : MonoBehaviour
{
    [SerializeField]
    private Transform rhyanSpawnPoint;

    [SerializeField]
    private GameObject realRhyan;

    public float rSpawnLoop;

    private bool timeLoop;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StopDashing());
    }

    // Update is called once per frame
    void Update()
    {
        if (timeLoop)
        {
            realRhyan.transform.position = rhyanSpawnPoint.position;
            realRhyan.transform.rotation = rhyanSpawnPoint.rotation;
            Rpawn();
        }
    }


    private IEnumerator StopDashing()
    {
        timeLoop = false;
        yield return new WaitForSeconds(rSpawnLoop);
        timeLoop = true;
    }

    void Rpawn()
    {
        StartCoroutine(StopDashing());
    }

    private void OnTriggerEnter2D(Collider2D collider2D)
    {


        if (collider2D.CompareTag("Smooth"))
        {
            
        }



    }

    private void OnTriggerExit2D(Collider2D collider2D)
    {
        if (collider2D.CompareTag("Smooth"))
        {
            
        }
    }
}



