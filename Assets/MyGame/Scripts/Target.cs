using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;
    public int scoreChange = 1;
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private GameObject iceParticlePrefab = null;

    private bool isDoublePointsPowerUp;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private Vector2 movementDirection;

    private void Start()
    {
        GameObject managerObject = GameObject.Find("GameManager");
        if (managerObject == null || !managerObject.TryGetComponent(out gameManager))
        {
            Debug.LogError("Target needs a GameManager in the scene.", this);
            enabled = false;
            return;
        }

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
        if (gameManager == null)
        {
            return;
        }

        if (isDoublePointsPowerUp)
        {
            if (gameManager.ActivateDoublePointsPowerUp())
            {
                SpawnIceBurst();
                Destroy(gameObject);
            }

            return;
        }

        if (gameManager.ChangeScore(scoreChange))
        {
            SpawnIceBurst();
            Destroy(gameObject);
        }
    }

    public void SetDoublePointsPowerUp()
    {
        isDoublePointsPowerUp = true;
    }

    private void SpawnIceBurst()
    {
        if (iceParticlePrefab == null)
        {
            Debug.LogWarning("Assign an ice particle prefab to this target.", this);
            return;
        }

        GameObject burstObject = Instantiate(
            iceParticlePrefab,
            transform.position,
            iceParticlePrefab.transform.rotation);
        ParticleSystem particles = burstObject.GetComponentInChildren<ParticleSystem>(true);
        if (particles == null)
        {
            Debug.LogError("The ice particle prefab must contain a ParticleSystem.", burstObject);
            Destroy(burstObject);
            return;
        }

        if (spriteRenderer != null)
        {
            foreach (ParticleSystemRenderer particleRenderer in burstObject.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                particleRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
                particleRenderer.sortingOrder = spriteRenderer.sortingOrder + 1;
            }
        }

        particles.Play(true);
        ParticleSystem.MainModule main = particles.main;
        Destroy(burstObject, main.duration + main.startLifetime.constantMax + main.startDelay.constantMax);
    }
}
