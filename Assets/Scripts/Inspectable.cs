using UnityEngine;

public class Inspectable : MonoBehaviour
{
    public string description;
    public Animator lidAnimator;
    public SymbolPuzzle puzzle;
    public Renderer symbol;

    public void Inspect()
    {
        if (symbol != null)
        {
            description = puzzle.Activate(symbol);
            return;
        }

        // The door and other props only display their descriptions.
        if (lidAnimator == null) return;

        if (puzzle == null || !puzzle.Solved)
        {
            description = "Locked. Find the three symbols.";
            return;
        }

        lidAnimator.SetTrigger("Open");
        description = "The chest is open.";
    }
}
