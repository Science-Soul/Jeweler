using UnityEngine;

public class CameraEdgeAnchor : MonoBehaviour
{
    [Header("Отступ в процентах от ширины экрана (0.05 = 5% от края)")]
    [Range(0f, 0.4f)]
    [SerializeField] private float screenMarginPercent = 0.05f;

    [Tooltip("Учитывать ли половину ширины спрайта/коллайдера, чтобы объект не обрезался краем экрана")]
    [SerializeField] private bool includeObjectHalfWidth = true;

    private Camera _mainCamera;
    private int _lastScreenWidth;
    private int _lastScreenHeight;

    private void Awake()
    {
        _mainCamera = Camera.main;
        UpdatePosition();
    }

    private void LateUpdate()
    {
        if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
        {
            UpdatePosition();
        }
    }

    public void UpdatePosition()
    {
        if (_mainCamera == null) _mainCamera = Camera.main;
        if (_mainCamera == null) return;

        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        float zDistance = Mathf.Abs(transform.position.z - _mainCamera.transform.position.z);

        // Берем точку не на самом краю (1.0), а с отступом в % от ширины экрана (например, 0.95)
        float viewportX = 1f - screenMarginPercent;
        Vector3 targetWorldPos = _mainCamera.ViewportToWorldPoint(new Vector3(viewportX, 0.5f, zDistance));

        // Вычисляем половину ширины объекта, чтобы его правый край не упирался в границу экрана
        float halfWidth = 0f;
        if (includeObjectHalfWidth)
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                halfWidth = col.bounds.extents.x;
            }
            else
            {
                var sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    halfWidth = sr.bounds.extents.x;
                }
            }
        }

        Vector3 pos = transform.position;
        pos.x = targetWorldPos.x - halfWidth;
        transform.position = pos;
    }
}
