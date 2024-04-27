using System;

namespace MetroidDX.Game.Map
{
    [Serializable]
    public class DoorData
    {
        public string Side { get; set; }
        public bool IsOpened { get; set; }
        public DoorType DoorType { get; set; }
        public DoorData(string side, bool isOpened, DoorType doorType)
        {
            Side = side;
            IsOpened = isOpened;
            DoorType = doorType;
        }
    }
}