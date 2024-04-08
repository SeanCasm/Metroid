using System.Collections;

public interface IFreezeable
{
    bool unFreezing { get; set; }
    bool freezed { get; set; }
    void FreezeMe();
    void Unfreeze();
    IEnumerator FreezeVisualFeedBack();
}