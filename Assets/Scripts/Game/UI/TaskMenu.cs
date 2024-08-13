using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MetroidDX.Data;
using MetroidDX.Scriptables;
using MetroidDX.Player;

namespace MetroidDX.Game
{
    /// <summary>
    /// Attached in the main canvas gamobject
    /// </summary>
    public class TaskMenu : MonoBehaviour, IDataLoader
    {
        [SerializeField] List<Task> tasksScriptables = new();
        [Header("UI")]
        [SerializeField] GameObject buttonSample;
        [SerializeField] TextMeshProUGUI missionName, description;
        private Dictionary<string, Button> tasksButtons = new();
        TaskStatus[] taskStatus;
        private void Start()
        {
            tasksScriptables = tasksScriptables.OrderBy(t => t.listOrder).ToList();
            CreateDefaultButtons(tasksScriptables);
            CreateTaskStatus(tasksScriptables);
        }
        void CreateDefaultButtons(List<Task> tasksScriptables)
        {
            for (int i = 0; i < tasksScriptables.Count; i++)
            {
                int index = i;
                string name = tasksScriptables[index].missionName;
                GameObject newButton = Instantiate(buttonSample, Vector2.zero, Quaternion.identity, buttonSample.transform.parent);
                var eventTrigger = newButton.GetComponent<EventTrigger>();

                EventTrigger.Entry entry = new();
                entry.eventID = EventTriggerType.Select;
                entry.callback.AddListener(
                    data =>
                    {
                        missionName.text = name;
                        description.text = tasksScriptables[index].description;
                    }
                );
                eventTrigger.triggers.Add(entry);
                Button button = newButton.GetComponent<Button>();
                button.interactable = false;
                newButton.GetChild(0).GetComponent<Image>().sprite = tasksScriptables[index].icon;
                var textMesh = newButton.GetChild(1).GetComponent<TextMeshProUGUI>();
                textMesh.text = "???";
                newButton.SetActive(true);
                tasksButtons.Add(name, button);
                if (tasksButtons.Count == 1)
                    newButton.AddComponent(typeof(FirstSelect));
            }
        }
        void CreateTaskStatus(List<Task> tasksScriptables)
        {
            taskStatus = new TaskStatus[tasksScriptables.Count];
            for (int i = 0; i < taskStatus.Length; i++)
            {
                taskStatus[i] = new TaskStatus(tasksScriptables[i]);
            }
            taskStatus[0].SetCurrentTask();
            UnlockTask(taskStatus[0]);
        }
        private void UnlockTask(TaskStatus task)
        {
            Button b = tasksButtons[task.TaskName];
            b.interactable = true;
            var textMesh = b.gameObject.GetChild(1).GetComponent<TextMeshProUGUI>();
            textMesh.text = task.TaskName;
        }
        public void UpdateTask(string missionName)
        {
            var t = taskStatus.FirstOrDefault(x => x.TaskName == missionName);
            AddToRuntime(t);
            if (t.IsFinalMission)
                return;

            var nextTask = tasksScriptables.First(x => x.dependsOf != null && x.dependsOf.missionName == missionName);
            var nextStatus = taskStatus.FirstOrDefault(x => x.TaskName == nextTask.missionName);
            nextStatus.SetCurrentTask();
            UnlockTask(nextStatus);
        }
        void AddToRuntime(TaskStatus relatedTask)
        {
            relatedTask.CompleteTask();
            RuntimeData.instance.AddTask(relatedTask);
        }
        public void LoadDefaultData(BaseData baseData)
        {
        }

        public void LoadFromSaveFileData(PersistentData data)
        {
            data.tasks?.ForEach(t => UpdateTask(t.TaskName));
        }
    }
}
