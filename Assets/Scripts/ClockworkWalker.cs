using UnityEngine;

public class ClockworkWalker : MonoBehaviour
{
    Animator animator;
    float speed;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Alternate between resting and marching in place every three seconds.
        float target = Time.timeSinceLevelLoad % 6f < 3f ? 0f : 1f;
        speed = Mathf.MoveTowards(speed, target, 2f * Time.deltaTime);
        animator.SetFloat("Speed", speed);
    }
}
