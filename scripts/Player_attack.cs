using UnityEngine;

public class Player_attack : MonoBehaviour
{
    public float attackRange = 1.0f; // I have stored this as a public variable so i can change it in the inspector. I have done this because i can change the attack range easily.
    public string attackTag = "barrel"; // I have used this variable to store the tag of an object that the player can destroy.
    private Animator animator; // I have used this to access the animator component of the player.

    void Start()
    {
        animator = GetComponent<Animator>(); // This is also used to access the animator component of the player.
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PerformAttack(); // I have used this to call the PerformAttack function when the player presses the space key.
        }
    }

    void PerformAttack()
    {
        animator.SetTrigger("Attack");
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (Collider2D hitCollider in hitColliders) // I have used this to loop through all the colliders that are within the attack range of the player.
        {
            if (hitCollider.CompareTag(attackTag))
            {
                Destroy(hitCollider.gameObject);
            } // I have used this to check if the collider has the tag that i have specified in the attackTag variable. If the collider has the tag, the object is destroyed.
        }
    }

    // Draw the attack range in the Scene view for debugging
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange); // I have used this to draw a red circle in the scene view to show the attack range of the player. I needed to do this as i was facing an issue where the objects were not being destroyed. I later learned that the attack range was not set correctly. This helped me to visualize the attack range and fix the issue.
    }
}

