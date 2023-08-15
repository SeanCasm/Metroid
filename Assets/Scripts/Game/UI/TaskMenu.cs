using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MetroidDX.Player;

namespace MetroidDX.Game
{
    public class TaskMenu : MonoBehaviour
    {
        public static TaskMenu current;
        [SerializeField] List<Task> tasks = new();
        [Header("UI")]
        [SerializeField] List<GameObject> taskItems = new();
        [SerializeField] TextMeshProUGUI missionName, description;
        [SerializeField] TextMeshProUGUI type, reward;
        [Header("Player")]
        [SerializeField] PlayerInventory playerInventory;
        private Dictionary<string, Task> taskMap = new();
        private void Start()
        {
            current = this;
            taskMap = tasks.ToDictionary(x => x.missionName, j => j);
            tasks = tasks.OrderBy(t => t.listOrder).ToList();
            if (taskItems.Count == tasks.Count)
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    int index = i;

                    var eventTrigger = taskItems[index].GetComponent<EventTrigger>();

                    EventTrigger.Entry entry = new EventTrigger.Entry();
                    entry.eventID = EventTriggerType.Select;
                    entry.callback.AddListener(
                        data =>
                        {
                            missionName.text = tasks[index].missionName;
                            description.text = tasks[index].description;
                        }
                    );
                    eventTrigger.triggers.Add(entry);
                    Button b = taskItems[index].GetComponent<Button>();
                    bool interactable = tasks[index].current;
                    b.interactable = interactable;
                    taskItems[index].GetChild(0).GetComponent<Image>().sprite = tasks[index].icon;
                    var t = taskItems[index].GetChild(1).GetComponent<TextMeshProUGUI>();
                    t.text = tasks[index].missionName;
                }
            }
        }
        public void UpdateTask(Task task)
        {
            string name = task.missionName;
            if (taskMap.ContainsKey(name))
            {
                taskMap[name].completed = true;

            }
        }
    }
}
