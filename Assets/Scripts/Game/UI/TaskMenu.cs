using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MetroidDX.Data;
using MetroidDX.Scriptables;

namespace MetroidDX.Game
{
    /// <summary>
    /// Attached in the main canvas gamobject
    /// </summary>
    public class TaskMenu : MonoBehaviour, IDataLoader
    {
        public static TaskMenu instance;
        [SerializeField] List<Task> tasks = new();
        [Header("UI")]
        [SerializeField] GameObject buttonSample;
        [SerializeField] TextMeshProUGUI missionName, description;
        private Dictionary<string, Button> tasksButtons = new();
        private void Start()
        {
            instance = this;
            tasks = tasks.OrderBy(t => t.listOrder).ToList();
            for (int i = 0; i < tasks.Count; i++)
            {
                int index = i;
                string name = tasks[index].missionName;
                GameObject newButton = Instantiate(buttonSample, Vector2.zero, Quaternion.identity, buttonSample.transform.parent);
                var eventTrigger = newButton.GetComponent<EventTrigger>();

                EventTrigger.Entry entry = new();
                entry.eventID = EventTriggerType.Select;
                entry.callback.AddListener(
                    data =>
                    {
                        missionName.text = name;
                        description.text = tasks[index].description;
                    }
                );
                eventTrigger.triggers.Add(entry);
                Button button = newButton.GetComponent<Button>();
                bool interactable = tasks[index].current;
                button.interactable = interactable;
                newButton.GetChild(0).GetComponent<Image>().sprite = tasks[index].icon;
                var textMesh = newButton.GetChild(1).GetComponent<TextMeshProUGUI>();
                if (interactable)
                    textMesh.text = name;
                else
                    textMesh.text = "???";
                newButton.SetActive(true);
                tasksButtons.Add(name, button);
                if (tasksButtons.Count == 1)
                    newButton.AddComponent(typeof(FirstSelect));
            }
        }
        private void UnlockTask(Task task)
        {
            Button b = tasksButtons[task.missionName];
            b.interactable = true;
            b.gameObject.GetChild(0).GetComponent<Image>().sprite = task.icon;
            var textMesh = b.gameObject.GetChild(1).GetComponent<TextMeshProUGUI>();
            textMesh.text = task.missionName;
        }
        public void UpdateTask(Task task)
        {
            string missionName = task.missionName;
            Task t = tasks.First(x => x.missionName == missionName);
            t.completed = true;

            if (task.final)
                return;

            Task next = tasks.First(x => x.dependsOf != null && x.dependsOf.missionName == missionName);
            next.current = true;
            UnlockTask(next);
        }

        public void LoadDefaultData(BaseData baseData)
        {
        }

        public void LoadFromSaveFileData(PersistentData data)
        {
            data.tasks?.ForEach(t =>
           {
               Task loadedTask = tasks.First(task => task.id == t);
               UpdateTask(loadedTask);
           });
        }
    }
}
