using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float spawnOffset = 2f;

    private float targetZ;

    public static CameraManager Instance;

    private Camera mainCamera;

    void Update()
    {
        Vector3 pos = transform.position;

        pos.z = Mathf.Lerp(pos.z, targetZ, zoomSpeed * Time.deltaTime);

        transform.position = pos;
    }
    private void Awake()
    {
        targetZ = transform.position.z;
        Instance = this;
        mainCamera = Camera.main;
    }
    void OnEnable()
    {
        GameEvents.OnWaveChanged += UpdateZoom;
    }

    void OnDisable()
    {
        GameEvents.OnWaveChanged -= UpdateZoom;
    }

    public float GetTopWorldY()
    {
        float distance = Mathf.Abs(transform.position.z);

        Vector3 topPoint = mainCamera.ViewportToWorldPoint(new Vector3(0.5f,1f,distance));

        return topPoint.y;
    }
    public void SetZoom(float zPosition)
    {
        targetZ = zPosition;
    }
    private void UpdateZoom(int wave)
    {
        if (wave <= 5)
        {
            SetZoom(5f);
        }
        else if (wave <= 10)
        {
            SetZoom(-10f);
        }
        else
        {
            SetZoom(-20f);
        }
    }
}
