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
    public GameObject winSprite;
    public Text scoreText;
    
    private int score = 0;
    private bool win = false;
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

        InvokeRepeating(nameof(Spawn), 1f, 1f);
    }

    private void Update()
    {
        //if the player hits 10 times, the player has won and the Spawn method will not called further. 
        if(win)
        {
            CancelInvoke(nameof(Spawn));
        }

        //every shoot (clicking left mouse button) produce a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }
    }

    //Spawn a target at a random position within a specified x and y range.
    //Instantiate (make a concrete GameObject, i.e., a clone from the given prefeb target) the target as a child
    //of the GameObject ParentTargets. In this case transform.localPosition instead of transform.position is important!!
    private void Spawn()
    {
        SpawnTarget(target, 0.5f);
        SpawnTarget(iceTarget, 0.2f);
        SpawnTarget(snowmanTarget, 0.2f);
        SpawnTarget(PresentTarget, 0.1f);
    }

    private void SpawnTarget(GameObject prefab, float chance)
    {
        if (prefab == null || Random.value >= chance)
        {
            return;
        }

        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f, 202f);

        GameObject newTarget = Instantiate(prefab, parentOfTargets.transform);
        newTarget.transform.localPosition = new Vector2(randomX, randomY);
    }

    public void ChangeScore(int amount)
    {
        score += amount;
        print(score);

        scoreText.text = score.ToString();

        if (score >= 150)
        {
            win = true;
            winSprite.SetActive(true);
        }
    }
}
