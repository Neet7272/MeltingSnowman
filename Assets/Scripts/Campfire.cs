// CHILD CLASS: ateş kardan adamı eritir.
public class Campfire : WinterItem
{
    protected override void Apply(Snowman snowman)
    {
        base.Apply(snowman);     // önce base class'ın mesajı yazılır
        snowman.Melt(amount);
    }
}
