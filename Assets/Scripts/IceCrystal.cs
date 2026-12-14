// CHILD CLASS: buz kristali iki kat soğutur.
public class IceCrystal : WinterItem
{
    protected override void Apply(Snowman snowman)
    {
        snowman.Refreeze(amount * 2);
    }
}
