using Unity.Burst.Intrinsics;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;

public class MeEnScript : MonoBehaviour
{

    public GameObject Enemy;

    public PlayerHealth _MEnemyHealth = new PlayerHealth(3, 3);

    private Animator anima;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_MEnemyHealth.Health == 0)
        {
            Enemy.SetActive(false);
        } 
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "P_Hurtbox")
        {
            EnemyTakeDmg(1);
            Debug.Log(_MEnemyHealth.Health);
            Debug.Log("EnemyHit");
            GetComponent<SpriteRenderer>().color = Color.red;
            StartCoroutine(HurtColour());
        }
    }
    private void EnemyTakeDmg(int dmg)
    {
        _MEnemyHealth.DmgUnit(dmg);
        anima.SetBool("IsHurt", true);
        Debug.Log("EnemyHurt");
    }

    private IEnumerator HurtColour()
    {
        yield return new WaitForSeconds(0.5f);
        GetComponent<SpriteRenderer>().color = Color.white;
        StopCoroutine(HurtColour());
    }
}
