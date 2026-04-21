using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
	[Header("Spawner")]
	[SerializeField] private GameObject spawner;
	
    [SerializeField] private int lives = 10;
	[SerializeField] private int COMAX = 4;
	public int CO;
    public int TotalLives { get; set; }
	public int CurrentWave { get; set; }
	
    private void Start()
    {
        TotalLives = lives;
		CO = 0;
		CurrentWave = 1;
		spawner.SetActive(true);
    }

    private void ReduceLives(Enemy enemy)
    {
        TotalLives--;
        if (TotalLives <= 0)
        {
            TotalLives = 0;
            GameOver();
        }
    }
	
	private void GameOver()
    {
        UIManager.Instance.ShowGameOverPanel();
        spawner.SetActive(true);
    }

	
	private void WaveCompleted()
	{
		
		CO++;
		if (CO >= COMAX)
		{
		CurrentWave++;
		AchievementManager.Instance.SetProgress("Waves10", CurrentWave);
        AchievementManager.Instance.SetProgress("Waves20", CurrentWave);
        AchievementManager.Instance.SetProgress("Waves50", CurrentWave);
        AchievementManager.Instance.SetProgress("Waves100", CurrentWave);
		CO = 0;
		}
		
	}

    private void OnEnable()
    {
        Enemy.OnEndReached += ReduceLives;
		Spawner.OnWaveCompleted += WaveCompleted;
    }

    private void OnDisable()
    {
        Enemy.OnEndReached -= ReduceLives;
		Spawner.OnWaveCompleted -= WaveCompleted;
    }
}
