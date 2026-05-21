using UnityEngine;

public class TriggerAreaCheck : MonoBehaviour
{
    private M_Enemy enemyParent;

    private void Awake()
    {
        enemyParent = GetComponentInParent<M_Enemy>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("PlayerHitbox"))
        {
            gameObject.SetActive(false);
            enemyParent.target = collider.transform;
            enemyParent.inRange = true;
            enemyParent.hotZone.SetActive(true);
            Debug.Log("EnteredTriggerArea");
        }
    }
}
