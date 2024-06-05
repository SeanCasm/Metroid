using UnityEngine.InputSystem;
using UnityEngine;
using MetroidDX.Game.UI;

namespace MetroidDX.GameInput
{
    /// <summary>
    /// Handles the item selection for notes menu, must be attached in the UI gameobject
    /// to subscribe and unsubscribe.
    /// </summary>
    public class NotesMenuInput : MonoBehaviour
    {
        [SerializeField] NotesMenu notesMenu;
        private InputActionMap notesActions;

        private void OnEnable()
        {
            notesActions = BaseGameInput.current.GetActionMap("Notes");
            notesActions.FindAction("Navigation").started += notesMenu.OnNavigation;
            notesActions.Enable();
        }
        private void OnDisable()
        {
            notesActions.FindAction("Navigation").started -= notesMenu.OnNavigation;
            notesActions.Disable();
        }
    }
}