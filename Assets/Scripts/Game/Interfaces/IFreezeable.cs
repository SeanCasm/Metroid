using System.Collections;

public interface IFreezeable
{
    bool unFreezing { get; set; }
    bool IsFreezed { get; set; }
    bool FreezeMe(int damage);
    void Unfreeze();
    IEnumerator FreezeVisualFeedBack();
}