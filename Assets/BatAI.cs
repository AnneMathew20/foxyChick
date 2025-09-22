using UnityEngine;

public class BatAI : MonoBehaviour
{
    public float speed = 3f;
    public float detectionRange = 5f;
    public float attackRange = 1f;

    private Transform chicken;
    private Animator anim;
    private Vector3 originalScale;

    private Vector3 startPos;

    void Start()
    {
        // Find chicken (make sure chicken GameObject has tag "Player")
        chicken = GameObject.FindGameObjectWithTag("Player").transform;
        anim = GetComponent<Animator>();
        startPos = transform.position;

        originalScale = transform.localScale; 
    }

    void Update()
    {
        if (chicken == null) return;

        float distance = Vector2.Distance(transform.position, chicken.position);

        if (distance < attackRange)
        {
            // Attack
            anim.SetBool("isFlying", false);
            anim.SetBool("isHitting", true);
        }
        else if (distance < detectionRange)
        {
            // Fly towards chicken
            anim.SetBool("isFlying", true);
            anim.SetBool("isHitting", false);

            transform.position = Vector2.MoveTowards(
                transform.position,
                chicken.position,
                speed * Time.deltaTime
            );

            FlipTowardsChicken(); // face chicken
        }
        else
        {
            // Idle → return to start position
            anim.SetBool("isFlying", false);
            anim.SetBool("isHitting", false);

            transform.position = Vector2.MoveTowards(
                transform.position,
                startPos,
                speed * Time.deltaTime
            );
        }
    }
    


   void FlipTowardsChicken()
    {
    if (chicken == null) return;

    float xSign = chicken.position.x < transform.position.x ? -1 : 1;
    transform.localScale = new Vector3(originalScale.x * xSign, originalScale.y, originalScale.z);
    }
   



}
