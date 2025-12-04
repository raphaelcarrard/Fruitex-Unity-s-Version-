using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{

    [Header("UI References")]
    public RectTransform logo;
    public RectTransform startButton;
    public RectTransform leaderboardButton;
    public RectTransform achievementsButton;
    public RectTransform quitButton;

    [Header("Animation Settings")]
    public float logoSlideDuration = 1.2f;
    public float buttonRiseDuration = 1f;
    public float buttonSpacing = 0.2f;
    public float logoSlideSpeed = 100f;
    public float logoSlideRange = 75f;

    private Vector2 logoTargetPos;
    private Vector2 startTargetPos;
    private Vector2 leaderboardTargetPos;
    private Vector2 achievementsTargetPos;
    private Vector2 quitTargetPos;

    private Vector2 logoStartPos;
    private Vector2 startStartPos;
    private Vector2 leaderboardStartPos;
    private Vector2 achievementsStartPos;
    private Vector2 quitStartPos;

    void Start()
    {
        logoTargetPos = logo.anchoredPosition;
        startTargetPos = startButton.anchoredPosition;
        leaderboardTargetPos = leaderboardButton.anchoredPosition;
        achievementsTargetPos = achievementsButton.anchoredPosition;
        quitTargetPos = quitButton.anchoredPosition;

        logoStartPos = logoTargetPos + new Vector2(800f, 0);
        startStartPos = startTargetPos + new Vector2(0, -800f);
        leaderboardStartPos = leaderboardTargetPos + new Vector2(0, -800f);
        achievementsStartPos = achievementsTargetPos + new Vector2(0, -800f);
        quitStartPos = quitTargetPos + new Vector2(0, -800f);

        logo.anchoredPosition = logoStartPos;
        startButton.anchoredPosition = startStartPos;
        leaderboardButton.anchoredPosition = leaderboardStartPos;
        achievementsButton.anchoredPosition = achievementsStartPos;
        quitButton.anchoredPosition = quitStartPos;

        StartCoroutine(SlideLogo());
        StartCoroutine(RiseStartButton());
        StartCoroutine(RiseLeaderboardButton());
        StartCoroutine(RiseAchievementsButton());
        StartCoroutine(RiseQuitButton());
    }

    void Update()
    {
        float x = Mathf.Sin((Time.time + 1f) + logoSlideSpeed * 0.01f) * logoSlideRange;
        logo.anchoredPosition = logoTargetPos + new Vector2(x, 0);
    }

    private IEnumerator SlideLogo()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / logoSlideDuration;
            float eased = Mathf.SmoothStep(0, 1, t);
            logo.anchoredPosition = Vector2.Lerp(logoStartPos, logoTargetPos, eased);
            yield return null;
        }
    }

    private IEnumerator RiseStartButton()
    {
        yield return new WaitForSeconds(buttonSpacing);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / buttonRiseDuration;
            float eased = Mathf.SmoothStep(0, 1, t);
            startButton.anchoredPosition = Vector2.Lerp(startStartPos, startTargetPos, eased);
            yield return null;
        }
    }

    private IEnumerator RiseLeaderboardButton()
    {
        yield return new WaitForSeconds(buttonSpacing * 2f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / buttonRiseDuration;
            float eased = Mathf.SmoothStep(0, 1, t);
            leaderboardButton.anchoredPosition = Vector2.Lerp(leaderboardStartPos, leaderboardTargetPos, eased);
            yield return null;
        }
    }

    private IEnumerator RiseAchievementsButton()
    {
        yield return new WaitForSeconds(buttonSpacing * 2f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / buttonRiseDuration;
            float eased = Mathf.SmoothStep(0, 1, t);
            achievementsButton.anchoredPosition = Vector2.Lerp(achievementsStartPos, achievementsTargetPos, eased);
            yield return null;
        }
    }

    private IEnumerator RiseQuitButton()
    {
        yield return new WaitForSeconds(buttonSpacing);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / buttonRiseDuration;
            float eased = Mathf.SmoothStep(0, 1, t);
            quitButton.anchoredPosition = Vector2.Lerp(quitStartPos, quitTargetPos, eased);
            yield return null;
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
