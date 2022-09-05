using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Player.Gun;
using MetroidDX.Player;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Data;
namespace MetroidDX.Game.Scenario
{
    /// <summary>
    /// Class attached to map revealer GameObjects in scene.
    /// </summary>
    public class MapTerminal : MonoBehaviour
    {
        [SerializeField] GameObject acqPanel, arm, armLeft;
        [SerializeField] Animator light;
        private int id;
        TextMeshProUGUI panelText;
        private bool active = true;
        private Animator animator;
        private PlayerController pContr;
        private List<MiniMap> miniMapForLevel = new List<MiniMap>();
        private void Awake()
        {
            animator = GetComponent<Animator>();
            bool registered = GameSessionData.instance.MapTerminalIsUsed(id);
            if (registered)
            {
                active = false;
                TurnOff();
                ClearReferences();
                return;
            }

            GameObject[] miniMapObjects = GameObject
            .FindGameObjectWithTag("Map")
            .GetChilds();

            foreach (GameObject item in miniMapObjects)
            {
                miniMapForLevel.Add(item.GetComponent<MiniMap>());
            }

        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<HandCannon>() && active)
            {
                pContr = other.GetComponentInParent<PlayerController>();
                Player.GroundChecker groundChecker = other.GetComponentInParent<Player.GroundChecker>();
                Player.JumpController jumpC = other.GetComponentInParent<Player.JumpController>();
                if (groundChecker.isGrounded && jumpC.CurrentJump == JumpType.None)
                {
                    if (other.transform.position.x > transform.position.x) arm.SetActive(true);
                    else armLeft.SetActive(true);

                    PlayerControllerInput.instance.Disable();
                    GameMenuInput.instance.Disable();
                    PauseInput.instance.Disable();
                    HandCannonInput.instance.Disable();
                    PassMapData();
                }
            }
        }
        private void PassMapData()
        {
            animator.SetTrigger("Detected");
            light.SetTrigger("Activated");
            miniMapForLevel.ForEach(item =>
            {
                item.SetTile();
            });
            //minimapTiles=null;
        }
        /// <summary>
        /// Called in animation event.
        /// </summary>
        public void Completed()
        {
            var obj = Instantiate(acqPanel, References.current.canvas.position, Quaternion.identity, References.current.canvas);
            panelText = obj.GetChild(0).GetComponent<TextMeshProUGUI>();
            panelText.text = "Map update completed";
            GameSessionData.instance.AddMapTerminal(id);
            Destroy(obj, 1f);
            Invoke("TransitionToMinimap", 1f);
        }
        private void ClearReferences()
        {
            panelText = null;
            acqPanel = null;
        }
        private void TransitionToMinimap()
        {
            float time = GameEvents.instance.StartTransition.Invoke();
            Invoke("EnablePlayer", time / 2);
        }
        private void EnablePlayer()
        {
            TurnOff();
            panelText.text = "";
            ClearReferences();
            arm.SetActive(false);
            armLeft.SetActive(false);
            PlayerControllerInput.instance.Enable();
            GameMenuInput.instance.Enable();
            PauseInput.instance.Enable();
            HandCannonInput.instance.Enable();
            active = false;
        }
        private void TurnOff()
        {
            light.gameObject.SetActive(false);
            animator.enabled = false;
            miniMapForLevel = null;
        }
    }
}