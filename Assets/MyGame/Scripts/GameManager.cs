using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject target;
    public GameObject PresentTarget;
    public GameObject iceTarget;
    public GameObject snowmanTarget;
    public GameObject parentOfTargets;
    public Text scoreText;
    public float roundDuration = 60f;

    private const float SpawnInterval = 1f;
    private int score;
    private float timeRemaining;
    private float spawnTimer;
    private int lastDisplayedSecond = -1;
    private bool roundActive;
    private bool canStartRound;
    private GameObject[] targets;

    private void Start()
    {
        targets = new[] { target, PresentTarget, iceTarget, snowmanTarget }
            .Where(candidate => candidate != null)
            .ToArray();

        if (targets.Length == 0)
        {
            Debug.LogError("GameManager needs at least one target prefab assigned.", this);
            return;
        }

        if (parentOfTargets == null || scoreText == null)
        {
            Debug.LogError("GameManager needs a target parent and score text assigned.", this);
            return;
        }

        if (roundDuration <= 0f)
        {
            Debug.LogError("GameManager round duration must be greater than zero.", this);
            return;
        }

        canStartRound = true;
        StartNewRound();
    }

    private void Update()
    {
        if (!roundActive && canStartRound && Input.GetKeyDown(KeyCode.R))
        {
            StartNewRound();
        }

        if (roundActive)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0f)
            {
                EndRound();
            }
            else
            {
                int displayedSecond = Mathf.CeilToInt(timeRemaining);
                if (displayedSecond != lastDisplayedSecond)
                {
                    UpdateScoreText();
                }

                spawnTimer += Time.deltaTime;
                if (spawnTimer >= SpawnInterval)
                {
                    spawnTimer -= SpawnInterval;
                    Spawn();
                }
            }
        }

        if (roundActive && Input.GetMouseButtonDown(0))
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }

    private void StartNewRound()
    {
        ClearTargets();
        score = 0;
        timeRemaining = roundDuration;
        spawnTimer = 0f;
        roundActive = true;
        lastDisplayedSecond = -1;
        UpdateScoreText();
    }

    private void EndRound()
    {
        timeRemaining = 0f;
        roundActive = false;
        ClearTargets();
        UpdateScoreText();
    }

    private void ClearTargets()
    {
        if (parentOfTargets == null)
        {
            return;
        }

        foreach (Transform child in parentOfTargets.transform)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText == null)
        {
            return;
        }

        lastDisplayedSecond = Mathf.CeilToInt(timeRemaining);
        if (roundActive)
        {
            int seconds = lastDisplayedSecond;
            scoreText.text = string.Format("Punkte: {0}\nZeit: {1:00}:{2:00}", score, seconds / 60, seconds % 60);
        }
        else
        {
            scoreText.text = string.Format("Runde beendet!\nPunkte: {0}\nR zum Neustart", score);
        }
    }

    private void Spawn()
    {
        SpawnTarget(target, 0.5f);
        SpawnTarget(iceTarget, 0.2f);
        SpawnTarget(snowmanTarget, 0.2f);
        SpawnTarget(PresentTarget, 0.1f);
    }

    private void SpawnTarget(GameObject prefab, float chance)
    {
        if (!roundActive || prefab == null || Random.value >= chance)
        {
            return;
        }

        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        GameObject newTarget = Instantiate(prefab, parentOfTargets.transform);
        newTarget.transform.localPosition = new Vector2(randomX, randomY);
    }

    public bool ChangeScore(int amount)
    {
        if (!roundActive)
        {
            return false;
        }

        score += amount;
        UpdateScoreText();
        return true;
    }
}
