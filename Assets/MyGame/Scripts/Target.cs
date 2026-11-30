using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;
    public int scoreChange = 1;
    [SerializeField] private float movementSpeed = 2f;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private Vector2 movementDirection;

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 2f);

        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Target needs a camera tagged MainCamera to move and bounce.", this);
            enabled = false;
            return;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        movementDirection = Random.insideUnitCircle.normalized;
        if (movementDirection.sqrMagnitude < 0.001f)
        {
            movementDirection = Vector2.right;
        }
    }

    private void Update()
    {
        float cameraDepth = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);
        Vector3 screenBottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, cameraDepth));
        Vector3 screenTopRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, cameraDepth));
        Vector2 spriteExtents = spriteRenderer != null
            ? new Vector2(spriteRenderer.bounds.extents.x, spriteRenderer.bounds.extents.y)
            : Vector2.zero;

        float minX = screenBottomLeft.x + spriteExtents.x;
        float maxX = screenTopRight.x - spriteExtents.x;
        float minY = screenBottomLeft.y + spriteExtents.y;
        float maxY = screenTopRight.y - spriteExtents.y;

        if (minX > maxX)
        {
            minX = maxX = (screenBottomLeft.x + screenTopRight.x) * 0.5f;
        }
        if (minY > maxY)
        {
            minY = maxY = (screenBottomLeft.y + screenTopRight.y) * 0.5f;
        }

        Vector3 position = transform.position;
        position += (Vector3)(movementDirection * movementSpeed * Time.deltaTime);

        if (position.x < minX)
        {
            position.x = minX;
            movementDirection.x = Mathf.Abs(movementDirection.x);
        }
        else if (position.x > maxX)
        {
            position.x = maxX;
            movementDirection.x = -Mathf.Abs(movementDirection.x);
        }

        if (position.y < minY)
        {
            position.y = minY;
            movementDirection.y = Mathf.Abs(movementDirection.y);
        }
        else if (position.y > maxY)
        {
            position.y = maxY;
            movementDirection.y = -Mathf.Abs(movementDirection.y);
        }

        transform.position = position;
    }

    private void OnMouseDown()
    {
        gameManager.ChangeScore(scoreChange);
        Destroy(gameObject);
    }
}
