using UnityEngine;

public class HotZoneCheck : MonoBehaviour
{
    private M_Enemy enemyParent;
    private bool inRange;
    private Animator anim;

    private void Awake()
    {
        enemyParent = GetComponentInParent<M_Enemy>();
        anim = GetComponentInParent<Animator>();
        Debug.Log("HotZoneAwake");
    }

    private void Update()
    {
        if (inRange && !anim.GetCurrentAnimatorStateInfo(0).IsName("AttackMEnemy"))
        {
            enemyParent.Flip();
            Debug.Log("FlipCalledFromHotZone");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerHitbox"))
        {
            inRange = true;
            Debug.Log("EnteredHotZone");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerHitbox"))
        {
            inRange = false;
            gameObject.SetActive(false);
            enemyParent.triggerArea.SetActive(true);
            enemyParent.inRange = false;
            enemyParent.SelectTarget();
            Debug.Log("ExitedHotZone");
        }
    }

    
}
