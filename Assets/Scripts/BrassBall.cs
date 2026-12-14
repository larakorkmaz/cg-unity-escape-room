using UnityEngine;

public class BrassBall : MonoBehaviour
{
    public Material airborne;
    public Material landed;
    Rigidbody body;
    Renderer ball;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        ball = GetComponent<Renderer>();
        InvokeRepeating(nameof(Launch), 1f, 3f);
    }

    void Launch()
    {
        ball.sharedMaterial = airborne;
        body.AddForce(Vector3.up * 2.8f, ForceMode.Impulse);
    }

    void OnCollisionEnter(Collision collision)
    {
        ball.sharedMaterial = landed;
    }
}
