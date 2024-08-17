public interface IFreezingEmitter
{
    bool TryFreeze(IFreezeable freeze);
    void InstantiateSoundEffect();
}