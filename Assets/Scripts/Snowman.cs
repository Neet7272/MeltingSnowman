using UnityEngine;

// MAIN CHARACTER: oyuncunun klavyeyle yönettiği kardan adam.
public class Snowman : MonoBehaviour
{
    // Inspector'dan ayarlanan değerler (public değil, [SerializeField] private)
    [SerializeField] private string snowmanName = "Frosty";
    [SerializeField] private float maxCold = 100f;
    [SerializeField] private float moveSpeed = 5f;

    private SnowmanStats stats;   // data class nesnesi
    private float cold;           // korunan değer (soğukluk)

    // PROTECTED VALUE: setter'da guard var, 0'ın altına ve maxCold'un üstüne çıkamaz
    public float Cold
    {
        get { return cold; }
        private set
        {
            if (value < 0f) value = 0f;
            if (value > stats.MaxCold) value = stats.MaxCold;
            cold = value;
        }
    }

    // Hesaplanan property (sadece get): soğukluk 0 ise eridi
    public bool IsMelted
    {
        get { return cold <= 0f; }
    }

    void Start()
    {
        // MonoBehaviour'da constructor yok, başlangıç değerleri Start()'ta
        stats = new SnowmanStats(snowmanName, maxCold, moveSpeed);
        Cold = stats.MaxCold;
        Debug.Log(stats.Name + " hazır! Soğukluk: " + Cold);
    }

    void Update()
    {
        // Kardan adam eridikçe küçülür
        float size = Cold / stats.MaxCold;
        transform.localScale = new Vector3(size, size, size);

        if (IsMelted) return; // eridiyse hareket edemez

        // Klavye ile hareket (WASD / ok tuşları)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * stats.MoveSpeed * Time.deltaTime, Space.World);
    }

    // Basit arayüz: soğukluk çubuğu ve yazı
    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.color = Color.gray;
        GUI.DrawTexture(new Rect(20, 20, 300, 30), Texture2D.whiteTexture);
        GUI.color = Color.cyan;
        GUI.DrawTexture(new Rect(20, 20, Cold * 3, 30), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(20, 55, 400, 40), "Soğukluk: " + Mathf.RoundToInt(Cold));

        if (IsMelted)
        {
            GUI.Label(new Rect(20, 95, 400, 40), "ERİDİN! Oyun bitti.");
        }
    }

    // Değeri azaltan şeyler bunu çağırır
    public void Melt(float amount)
    {
        Cold -= amount;
        Debug.Log("Ateşe değdin! Soğukluk: " + Cold);
    }

    // Değeri artıran şeyler bunu çağırır
    public void Refreeze(float amount)
    {
        Cold += amount;
        Debug.Log("Kar topladın! Soğukluk: " + Cold);
    }
}
