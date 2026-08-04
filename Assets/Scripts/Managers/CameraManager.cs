using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 2f;

    public static CameraManager Instance;

    private Camera mainCamera;

    private float targetSize;
    private float defaultSize;
    private Vector3 defaultPosition;

    // World-space Y that should always stay at the bottom
    private float bottomWorldY;

    // ========================
    // Camera Boundaries
    // ========================

    public float LeftBoundary =>
        mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, 0f)).x;

    public float RightBoundary =>
        mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, 0f)).x;

    public float TopBoundary =>
        mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f)).y;

    public float BottomBoundary =>
        mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0f, 0f)).y;

    private void Awake()
    {
        Instance = this;
        mainCamera = Camera.main;
        defaultSize = mainCamera.orthographicSize;
        defaultPosition = transform.position;
        targetSize = defaultSize;
        // Remember where the bottom of the screen is
        bottomWorldY = transform.position.y - defaultSize;
    }
    void Update()
    {
        // Smooth zoom
        mainCamera.orthographicSize =Mathf.Lerp(mainCamera.orthographicSize,targetSize,zoomSpeed * Time.deltaTime);
        // Keep the bottom edge fixed
        Vector3 pos = transform.position;

        float desiredY = bottomWorldY + mainCamera.orthographicSize;

        pos.y = Mathf.Lerp(pos.y,desiredY,zoomSpeed * Time.deltaTime);

        transform.position = pos;
    }
    void OnEnable()
    {
        GameEvents.OnWaveChanged += UpdateZoom;
        GameEvents.OnRestart += ResetCamera;
    }
    void OnDisable()
    {
        GameEvents.OnWaveChanged -= UpdateZoom;
        GameEvents.OnRestart -= ResetCamera;
    }
    public void SetOrthographicSize(float size)
    {
        targetSize = size;
    }
    private void UpdateZoom(int wave)
    {
        if (wave <= 5)
            SetOrthographicSize(13f);
        else if (wave <= 10)
            SetOrthographicSize(14f);
        else
            SetOrthographicSize(15f);
    }
    public void ResetCamera()
    {
        targetSize = defaultSize;
        mainCamera.orthographicSize = defaultSize;
        transform.position = defaultPosition;
    }
}
