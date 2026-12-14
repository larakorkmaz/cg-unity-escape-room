using UnityEngine;

public class Inspectable : MonoBehaviour
{
    public string description;
    public Animator lidAnimator;

    public void Inspect()
    {
        // Only the chest has a lid to animate.
        if (lidAnimator != null)
            lidAnimator.SetTrigger("Open");
    }
}
