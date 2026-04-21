using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : Singleton<AchievementManager>
{    
	public static Action<Achievement> OnAchievementUnlocked;  
	public static Action<Achievement> OnProgressUpdated;  

    [SerializeField] private AchievementCard achievementCardPrefab;
    [SerializeField] private Transform achievementPanelContainer;
    [SerializeField] private Achievement[] achievements;

    private void Start()
    {
        LoadAchievements();
    }

    private void LoadAchievements()
    {
        for (int i = 0; i < achievements.Length; i++)
        {
            AchievementCard card = Instantiate(achievementCardPrefab, achievementPanelContainer);
            card.SetupAchievement(achievements[i]);
        }
}
	//i have now seperate add progress into two seperate function. add will now only be for enemy kills.
	// set progress is now used for wave.
    public void AddProgress(string achivementID, int amount)
    {
        Achievement achievementWanted = AchievementExists(achivementID);
        if (achievementWanted != null)
        {
            achievementWanted.AddProgress(amount);
        }
	}
	//instead of adding, we set the value based on current wave. this solve the problem where the addprogress function was applying (1*level_manager) times. 
	    public void SetProgress(string achivementID, int val)
    {
        Achievement achievementWanted = AchievementExists(achivementID);
        if (achievementWanted != null)
        {
            achievementWanted.SetProgress(val);
        }
	}

    private Achievement AchievementExists(string achievementID)
    {
        for (int i = 0; i < achievements.Length; i++)
        {
            if (achievements[i].ID == achievementID)
            {
                return achievements[i];
            }
        }

        return null;
    }
}
