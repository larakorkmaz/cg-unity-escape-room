using UnityEngine;

public class SymbolPuzzle : MonoBehaviour
{
    // Set the order in the Inspector: Moon, Sun, Star.
    public Renderer[] correctOrder;
    public Material idle;
    public Material green;
    public Material red;

    int nextSymbol;
    public bool Solved => nextSymbol == correctOrder.Length;

    public string Activate(Renderer symbol)
    {
        if (Solved) return "The chest is unlocked.";

        // Clear any red flash before accepting a quick retry.
        if (IsInvoking(nameof(ResetLights)))
        {
            CancelInvoke(nameof(ResetLights));
            ResetLights();
        }

        if (symbol != correctOrder[nextSymbol])
        {
            nextSymbol = 0;
            ResetLights();
            symbol.sharedMaterial = red;
            Invoke(nameof(ResetLights), 0.7f);
            return "Wrong order. Start again.";
        }

        symbol.sharedMaterial = green;
        nextSymbol++;
        if (Solved) return "The chest is unlocked!";
        return "Correct!  " + nextSymbol + " / " + correctOrder.Length;
    }

    void ResetLights()
    {
        foreach (Renderer symbol in correctOrder)
            symbol.sharedMaterial = idle;
    }
}
