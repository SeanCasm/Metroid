using System.Collections;

public interface IFreezeable
{
    bool unFreezing { get; set; }
    bool IsFreezed { get; set; }
    void FreezeMe();
    void Unfreeze();
    IEnumerator FreezeVisualFeedBack();
}