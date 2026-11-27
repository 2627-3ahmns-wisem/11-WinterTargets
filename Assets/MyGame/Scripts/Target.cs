using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;
    public int scoreChange = 1;

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 2f);
    }

    private void OnMouseDown()
    {
        gameManager.ChangeScore(scoreChange);
        Destroy(gameObject);
    }
}
