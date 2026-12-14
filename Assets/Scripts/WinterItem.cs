using UnityEngine;

// BASE CLASS: kardan adama dokunan her şeyin ortak kodu burada.
public class WinterItem : MonoBehaviour
{
    // protected: child class'lar bu alanı kullanabilir
    [SerializeField] protected float amount = 25f;

    // Ortak dokunma kodu SADECE burada yazılı
    void OnTriggerEnter(Collider other)
    {
        Snowman snowman = other.GetComponent<Snowman>();
        if (snowman != null)
        {
            Apply(snowman);
            Destroy(gameObject);
        }
    }

    // VIRTUAL: child class'lar bunu override edip değiştirir
    protected virtual void Apply(Snowman snowman)
    {
        Debug.Log(gameObject.name + " kardan adama dokundu.");
    }
}
