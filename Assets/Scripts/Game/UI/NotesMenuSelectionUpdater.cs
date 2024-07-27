using UnityEngine;
namespace MetroidDX.Game.UI
{
    /// <summary>
    /// Attached in the notes menu container
    /// </summary>
    public class NotesMenuSelectionUpdater : MonoBehaviour
    {
        [SerializeField] NotesMenu notesMenu;
        private void OnEnable()
        {
            notesMenu.UpdatePanel(0);
        }
    }
}