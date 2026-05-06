using UnityEngine;

public class TossPad : MonoBehaviour
{
    public float tossForce = 4f;
    public float flipForce = 200f;
    private int bounceCount = 0;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                if (bounceCount < 2)
                {
                    // Force upward toss and flip
                    rb.linearVelocity = new Vector3(0, tossForce, 0);
                    rb.angularVelocity = new Vector3(flipForce, 0, 0);
                    bounceCount++;
                }
                else
                {
                    // Stop completely after 2 bounces
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
        }
    }
}