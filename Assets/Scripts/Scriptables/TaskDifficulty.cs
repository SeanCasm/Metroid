using System;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "new TaskDifficulty", menuName = "ScriptableObjects/Tasks/Difficulty")]
public class TaskDifficulty : ScriptableObject
{
    public string difficultName;
    public Color difficultColor = Color.red;
}