using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[CreateAssetMenu(fileName = "new Task", menuName = "ScriptableObjects/Tasks/Task")]
public class Task : ScriptableObject
{
    public Task dependsOf;
    public TaskDifficulty difficulty;
    public Sprite icon;
    public Sprite[] objectiveRefs;
    public bool principal = true;
    public bool current;
    public bool completed;
    public string missionName;
    [Multiline(5)]
    public string description;
    public int listOrder;
    public Reward[] reward;
    public void IsCurrent()
    {
        if (dependsOf != null)
            current = dependsOf.completed && principal;
        current = false;
    }
    public string[] RewardText()
    {
        string[] rewards = new string[reward.Length];
        for (int i = 0; i < reward.Length; i++)
        {
            switch (reward[i])
            {
                case Reward.MaxMissiles:
                    rewards[i] = "Missiles count fill";
                    break;
                case Reward.MaxSupers:
                    rewards[i] = "Supers count fill";
                    break;
                case Reward.MaxEnergyTank:
                    rewards[i] = "Energy tank fill";
                    break;
                case Reward.EnergyIncrement:
                    rewards[i] = "Energy capacity maximize";
                    break;
            }
            if (reward.Length > 1)
                rewards[i] += "\n";
        }
        return rewards;
    }
    // public Reward CompleteTask()
    // {
    //     completed = true;
    //     return reward;
    // }
}
public enum Reward
{
    MaxMissiles, MaxSupers, MaxEnergyTank, EnergyIncrement
}
