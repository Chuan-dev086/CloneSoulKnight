using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // 拖入 Player
    [Header("Target")] [SerializeField] private Transform target;

    // 镜头跟随平滑度，越大越紧
    [Header("Follow Settings")] [SerializeField]
    private float smoothSpeed = 6f;

    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    // 是否朝鼠标方向微微偏移
    [Header("Look Ahead (Meta Feel)")] [SerializeField]
    private bool enableLookAhead = true;

    [SerializeField] private float lookAheadDistance = 1.2f;

    private Camera mainCam;

    private void Awake()
    {
        mainCam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // 元气骑士手感核心：朝鼠标瞄准方向稍微偏一点，视野更好
        if (enableLookAhead && mainCam != null)
        {
            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;
            Vector2 dir = mouseWorld - target.position;
            if (dir.magnitude > 0.1f)
            {
                desiredPosition += (Vector3)dir.normalized * Mathf.Min(dir.magnitude * 0.25f, lookAheadDistance);
            }
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}