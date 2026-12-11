using UnityEngine;

// DECREASES: kamp ateşine değince kardan adam erir, ateş de söner.
public class Campfire : MonoBehaviour
{
    [SerializeField] private float meltAmount = 30f;

    void OnTriggerEnter(Collider other)
    {
        Snowman snowman = other.GetComponent<Snowman>();
        if (snowman != null)
        {
            snowman.Melt(meltAmount);
            Destroy(gameObject); // ateş bir kere yakar, sonra söner
        }
    }
}
