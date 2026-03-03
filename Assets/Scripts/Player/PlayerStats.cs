using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events; 

public class PlayerStats : MonoBehaviour
{
    
    [SerializeField] List<Stat> stats = new List<Stat>();
    
    public UnityEvent<int> onStatsChange;
    

    private void Start()
    {
        onStatsChange?.Invoke(findStatByType(StatType.Strength).statValue);
    }

    public void addStat(Stat stat)
    
    {
        findStatByType(stat.statType).statValue += stat.statValue;
        onStatsChange?.Invoke(findStatByType(StatType.Strength).statValue);
    }

    public bool checkStat(Stat stat) 
    {
        if (findStatByType(stat.statType).statValue >= stat.statValue)
            return true;
        return false;
    }

    Stat findStatByType(StatType statType) 
    {
        foreach (Stat stat in stats)
        {
            if (stat.statType == statType)
                return stat;
        }
        return null;
    }
}
