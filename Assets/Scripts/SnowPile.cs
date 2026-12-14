// CHILD CLASS: kar yığını kardan adamı soğutur.
public class SnowPile : WinterItem
{
    protected override void Apply(Snowman snowman)
    {
        snowman.Refreeze(amount);
    }
}
