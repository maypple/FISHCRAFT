using UnityEngine;
using UnityEngine.UI;

public class FishingMinigame : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform fishingArea; // The background container
    public RectTransform playerBar;   // The bar the player controls
    public RectTransform fishBar;     // The fish icon/bar
    public Slider progressBar;        // The catch progress meter

    [Header("Player Bar Settings")]
    public float barHeight = 100f;
    private float barPosition = 0f;
    private float barVelocity = 0f;
    public float gravity = -1500f;
    public float liftForce = 600f;

    [Header("Fish Settings")]
    private float fishPosition = 0f;
    private float fishTargetPosition = 0f;
    private float fishTimer = 0f;
    public float fishSpeed = 2f;

    [Header("Game State")]
    public bool isFishing = false;
    private float catchProgress = 0.5f; // Starts at 50%

    void Start()
    {
        // Ensure UI components are assigned
        if (progressBar != null)
        {
            progressBar.value = catchProgress;
        }
    }

    void Update()
    {
        if (!isFishing) return;

        HandlePlayerInput();
        HandleFishMovement();
        CheckOverlap();

        // Update UI positions
        UpdateUI();
    }

    public void StartFishing()
    {
        isFishing = true;
        catchProgress = 0.5f;
        barPosition = 0f;
        barVelocity = 0f;
        fishPosition = fishingArea.rect.height / 2f;
    }

    void HandlePlayerInput()
    {
        float containerHeight = fishingArea.rect.height;
        float halfBar = barHeight / 2f;

        // Apply lift when holding space or mouse click
        if (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0))
        {
            barVelocity += liftForce * Time.deltaTime;
        }
        else
        {
            barVelocity += gravity * Time.deltaTime;
        }

        barPosition += barVelocity * Time.deltaTime;

        // Clamp inside the fishing area bounds
        float minY = -containerHeight / 2f + halfBar;
        float maxY = containerHeight / 2f - halfBar;

        if (barPosition < minY)
        {
            barPosition = minY;
            barVelocity = 0f; // Stop downward momentum on floor collision
        }
        if (barPosition > maxY)
        {
            barPosition = maxY;
            barVelocity = 0f; // Stop upward momentum on ceiling collision
        }
    }

    void HandleFishMovement()
    {
        float containerHeight = fishingArea.rect.height;
        fishTimer -= Time.deltaTime;

        // Pick a new random target position for the fish periodically
        if (fishTimer <= 0f)
        {
            fishTargetPosition = Random.Range(-containerHeight / 2f + 50f, containerHeight / 2f - 50f);
            fishTimer = Random.Range(1f, 3f);
        }

        // Smoothly move the fish toward its target
        fishPosition = Mathf.MoveTowards(fishPosition, fishTargetPosition, fishSpeed * 100f * Time.deltaTime);
    }

    void CheckOverlap()
    {
        float halfBar = barHeight / 2f;
        float playerBottom = barPosition - halfBar;
        float playerTop = barPosition + halfBar;

        // Assuming fish has a small height (e.g., 30 pixels)
        float fishHeight = 30f;
        float fishBottom = fishPosition - fishHeight / 2f;
        float fishTop = fishPosition + fishHeight / 2f;

        // Check if the fish is inside the player's bar
        bool isOverlapping = playerBottom <= fishTop && playerTop >= fishBottom;

        if (isOverlapping)
        {
            catchProgress += 0.3f * Time.deltaTime; // Fills up
        }
        else
        {
            catchProgress -= 0.4f * Time.deltaTime; // Drains faster when missing
        }

        catchProgress = Mathf.Clamp01(catchProgress);

        if (progressBar != null)
        {
            progressBar.value = catchProgress;
        }

        // Win or Lose conditions
        if (catchProgress >= 1f)
        {
            WinGame();
        }
        else if (catchProgress <= 0f)
        {
            LoseGame();
        }
    }

    void UpdateUI()
    {
        if (playerBar != null)
        {
            playerBar.anchoredPosition = new Vector2(0, barPosition);
        }
        if (fishBar != null)
        {
            fishBar.anchoredPosition = new Vector2(0, fishPosition);
        }
    }

    void WinGame()
    {
        isFishing = false;
        Debug.Log("Fish Caught! Give player raft resources.");
        // TODO: Add your inventory/resource reward logic here
    }

    void LoseGame()
    {
        isFishing = false;
        Debug.Log("Fish Got Away!");
    }
}
