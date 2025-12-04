using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GooglePlayGames;

public class AchievementManager : MonoBehaviour
{
    
    public static AchievementManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void CheckAchievements()
    {
        if(GameManager.instance.score >= 160)
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievement160Pts, 100f, (bool success) => { });
        }
        if (GameManager.instance.score >= 320)
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievement320Pts, 100f, (bool success) => { });
        }
        if (GameManager.instance.score >= 480)
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievement480Pts, 100f, (bool success) => { });
        }
        if (GameManager.instance.score >= 640)
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievement640Pts, 100f, (bool success) => { });
        }
        if (GameManager.instance.score >= 800)
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievement800Pts, 100f, (bool success) => { });
        }
    }
}
