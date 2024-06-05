using MetroidDX.Data;
using MetroidDX.Scriptables;

public interface IDataLoader
{
    void LoadDefaultData(BaseData baseData);
    void LoadFromSaveFileData(PersistentData data);
}