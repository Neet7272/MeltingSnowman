using UnityEngine;

// INCREASES: kar yığınına değince kardan adam tekrar soğur.
public class SnowPile : MonoBehaviour
{
    [SerializeField] private float coldAmount = 25f;

    void OnTriggerEnter(Collider other)
    {
        Snowman snowman = other.GetComponent<Snowman>();
        if (snowman != null)
        {
            snowman.Refreeze(coldAmount);
            Destroy(gameObject); // yığın bir kere kullanılır
        }
    }
}
