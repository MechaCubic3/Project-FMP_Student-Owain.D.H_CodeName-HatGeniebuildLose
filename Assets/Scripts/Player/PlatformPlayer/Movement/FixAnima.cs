using UnityEngine;

public class FixAnima : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    private void Awake()
    {
        
    }

    private void OnDisable()
    {
        animator.SetBool("walk", false);
        animator.SetBool("Jump", false);
        animator.SetBool("Land", false);
        animator.SetBool("Floating", false);
    }
}
