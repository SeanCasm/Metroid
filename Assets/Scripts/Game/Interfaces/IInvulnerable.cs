using System.Collections.Generic;
public interface IInvulnerable
{
    void SetDefaultInvulnerabilities();
    void SetFreezedInv();
    void AddDefaultInv2Dictionary();
    Dictionary<string, bool> DefaultInvulnerabilities { get; }
}