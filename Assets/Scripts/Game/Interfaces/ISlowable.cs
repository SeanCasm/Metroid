public interface ISlowable
{
    void ApplySlow(float newSlow);
    void RevokeSlow();
}