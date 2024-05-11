public interface ISlowable
{
    float CurrentGravityForce { get; set; }
    void ApplySlow(float newSlow);
    void RevokeSlow();
}