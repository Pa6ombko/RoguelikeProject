using UnityEngine;

public class CameraFollowHorizontal : MonoBehaviour
{
    [Header("Цель")]
    public Transform target;

    [Header("Скорость следования")]
    public float smoothSpeed = 5f;

    [Header("Смещение камеры")]
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Границы по X")]
    public float minX = -10f;
    public float maxX = 10f;

    [Header("Фиксированная позиция по Y")]
    public float fixedY = 0f;

    void Start()
    {

        if (target == null)
        {
            FindPlayer();
        }
    }

    void LateUpdate()
    {

        if (target == null)
        {
            FindPlayer();
            return;
        }

        float targetX = target.position.x + offset.x;
        float targetY = fixedY + offset.y;

        float clampedX = Mathf.Clamp(targetX, minX, maxX);

        Vector3 desiredPosition = new Vector3(clampedX, targetY, offset.z);

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.position = smoothedPosition;
    }

    void FindPlayer()
    {

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            Debug.Log("Камера нашла игрока: " + player.name);
        }
        else
        {

            player = GameObject.Find("MapPlayer");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("Камера нашла MapPlayer по имени");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 topLeft = new Vector3(minX, fixedY + 5, 0);
        Vector3 topRight = new Vector3(maxX, fixedY + 5, 0);
        Vector3 bottomLeft = new Vector3(minX, fixedY - 5, 0);
        Vector3 bottomRight = new Vector3(maxX, fixedY - 5, 0);

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(topLeft, bottomLeft);
        Gizmos.DrawLine(topRight, bottomRight);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(new Vector3((minX + maxX) / 2, fixedY, 0), new Vector3(maxX - minX, 10, 0));
    }
}