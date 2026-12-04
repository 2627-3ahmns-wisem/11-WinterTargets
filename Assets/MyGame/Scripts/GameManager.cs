using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject target;
    public GameObject PresentTarget;
    public GameObject iceTarget;
    public GameObject snowmanTarget;
    public GameObject doublePointsPowerUp;
    public GameObject parentOfTargets;
    public Text scoreText;
    public float roundDuration = 60f;

    private const float SpawnInterval = 1f;
    private const float DoublePointsDuration = 10f;
    private int score;
    private float timeRemaining;
    private float doublePointsTimeRemaining;
    private float spawnTimer;
    private int lastDisplayedSecond = -1;
    private bool roundActive;
    private bool canStartRound;
    private bool doublePointsActive;
    private Text doublePointsStatusText;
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

        if (scoreText.transform.parent == null)
        {
            Debug.LogError("GameManager score text must be under a Canvas.", this);
            return;
        }

        CreateDoublePointsStatusText();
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

        if (roundActive && doublePointsActive)
        {
            UpdateDoublePointsPowerUp();
        }
    }

    private void StartNewRound()
    {
        ClearTargets();
        score = 0;
        ResetDoublePointsPowerUp();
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
        ResetDoublePointsPowerUp();
        ClearTargets();
        UpdateScoreText();
    }

    private void CreateDoublePointsStatusText()
    {
        GameObject textObject = new GameObject(
            "DoublePointsStatusText",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text));
        textObject.transform.SetParent(scoreText.transform.parent, false);
        textObject.transform.SetAsLastSibling();

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.one;
        textRect.anchorMax = Vector2.one;
        textRect.pivot = Vector2.one;
        textRect.anchoredPosition = new Vector2(-24f, -24f);
        textRect.sizeDelta = new Vector2(320f, 90f);

        doublePointsStatusText = textObject.GetComponent<Text>();
        doublePointsStatusText.font = scoreText.font;
        doublePointsStatusText.fontSize = 30;
        doublePointsStatusText.fontStyle = FontStyle.Bold;
        doublePointsStatusText.alignment = TextAnchor.UpperRight;
        doublePointsStatusText.color = new Color(1f, 0.9f, 0.2f, 1f);
        doublePointsStatusText.raycastTarget = false;
        doublePointsStatusText.enabled = false;
    }

    private void UpdateDoublePointsPowerUp()
    {
        doublePointsTimeRemaining -= Time.deltaTime;
        if (doublePointsTimeRemaining <= 0f)
        {
            ResetDoublePointsPowerUp();
            return;
        }

        doublePointsStatusText.text = string.Format(
            "DOUBLE POINTS\n{0} sec",
            Mathf.CeilToInt(doublePointsTimeRemaining));
        doublePointsStatusText.enabled = Mathf.FloorToInt(Time.time * 2f) % 2 == 0;
    }

    private void ResetDoublePointsPowerUp()
    {
        doublePointsActive = false;
        doublePointsTimeRemaining = 0f;
        if (doublePointsStatusText != null)
        {
            doublePointsStatusText.enabled = false;
        }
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
        SpawnTarget(doublePointsPowerUp, 0.1f, true);
    }

    private void SpawnTarget(GameObject prefab, float chance, bool isDoublePointsPowerUp = false)
    {
        if (!roundActive || prefab == null || Random.value >= chance)
        {
            return;
        }

        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        GameObject newTarget = Instantiate(prefab, parentOfTargets.transform);
        if (isDoublePointsPowerUp)
        {
            if (!newTarget.TryGetComponent(out Target targetComponent))
            {
                Debug.LogError("The double-points power-up prefab must contain a Target component.", newTarget);
                Destroy(newTarget);
                return;
            }

            targetComponent.SetDoublePointsPowerUp();
        }

        newTarget.transform.localPosition = new Vector2(randomX, randomY);
    }

    public bool ActivateDoublePointsPowerUp()
    {
        if (!roundActive)
        {
            return false;
        }

        doublePointsActive = true;
        doublePointsTimeRemaining = DoublePointsDuration;
        doublePointsStatusText.text = string.Format(
            "DOUBLE POINTS\n{0} sec",
            Mathf.CeilToInt(doublePointsTimeRemaining));
        doublePointsStatusText.enabled = true;
        return true;
    }

    public bool ChangeScore(int amount)
    {
        if (!roundActive)
        {
            return false;
        }

        score += doublePointsActive ? amount * 2 : amount;
        UpdateScoreText();
        return true;
    }
}
