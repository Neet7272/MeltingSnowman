// DATA CLASS: normal C# sınıfı, MonoBehaviour DEĞİL.
public class SnowmanStats
{
    // private alanlar
    private string name;
    private float maxCold;
    private float moveSpeed;

    // parametreli constructor
    public SnowmanStats(string name, float maxCold, float moveSpeed)
    {
        this.name = name;
        this.maxCold = maxCold;
        this.moveSpeed = moveSpeed;
    }

    // sadece okunabilen property'ler
    public string Name { get { return name; } }
    public float MaxCold { get { return maxCold; } }
    public float MoveSpeed { get { return moveSpeed; } }
}
