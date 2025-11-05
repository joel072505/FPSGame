using UnityEngine;
using System.Collections;

public class AxisMoveRotateSpawner : MonoBehaviour
{
    [Header("Movement (World Space)")]
    public float moveStepX = 50f;   // |x| 이동량 (요청: -50 → +50)
    public float moveStepZ = 50f;   // |z| 이동량 (요청: -50 → +50)
    public float moveSpeed = 5f;    // 유닛/초

    [Header("Rotation (Self Y Axis)")]
    public float rotationPerTurn = -90f; // 요청: -90도
    public float rotationSpeedDegPerSec = 180f; // 도/초

    [Header("Spawning")]
    public GameObject prefabToSpawn;
    public float spawnInterval = 10f;
    public Transform spawnParent;

    // 내부 상태
    private Vector3 _startPos;

    void Start()
    {
        _startPos = transform.position;
        StartCoroutine(RunPatternLoop());
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator RunPatternLoop()
    {
        while (true)
        {
            // 1) x로 -50 이동 → y축 -90° 회전
            yield return MoveByWorld(new Vector3(-moveStepX, 0f, 0f));
            yield return RotateSelfY(rotationPerTurn);

            // 2) z로 -50 이동 → y축 -90° 회전
            yield return MoveByWorld(new Vector3(0f, 0f, -moveStepZ));
            yield return RotateSelfY(rotationPerTurn);

            // 3) x로 +50 이동 → y축 -90° 회전
            yield return MoveByWorld(new Vector3(+moveStepX, 0f, 0f));
            yield return RotateSelfY(rotationPerTurn);

            // 4) z로 +50 이동 → y축 -90° 회전
            yield return MoveByWorld(new Vector3(0f, 0f, +moveStepZ));
            yield return RotateSelfY(rotationPerTurn);

            // 위 4단계를 계속 반복
        }
    }

    IEnumerator MoveByWorld(Vector3 delta)
    {
        Vector3 start = transform.position;
        Vector3 target = start + delta;

        // MoveTowards로 월드 좌표 기준 이동
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.position = target; // 오차 정리
    }

    IEnumerator RotateSelfY(float deltaDeg)
    {
        float rotated = 0f;
        float sign = Mathf.Sign(deltaDeg);
        float total = Mathf.Abs(deltaDeg);

        while (rotated < total)
        {
            float step = rotationSpeedDegPerSec * Time.deltaTime;
            step = Mathf.Min(step, total - rotated);
            transform.Rotate(0f, step * sign, 0f, Space.Self);
            rotated += step;
            yield return null;
        }
    }

    IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            yield return wait;
            if (prefabToSpawn != null)
            {
                Instantiate(prefabToSpawn, transform.position, Quaternion.identity, spawnParent);
            }
            else
            {
                Debug.LogWarning("[AxisMoveRotateSpawner] 'prefabToSpawn'이 비어 있습니다.");
            }
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        // 에디터에서 대략적인 사각 경로 가이드 (현재 위치 기준)
        Gizmos.color = Color.cyan;
        Vector3 p0 = Application.isPlaying ? _startPos : transform.position;
        Vector3 p1 = p0 + new Vector3(-moveStepX, 0f, 0f);
        Vector3 p2 = p1 + new Vector3(0f, 0f, -moveStepZ);
        Vector3 p3 = p2 + new Vector3(+moveStepX, 0f, 0f);
        Vector3 p4 = p3 + new Vector3(0f, 0f, +moveStepZ);

        Gizmos.DrawLine(p0, p1);
        Gizmos.DrawLine(p1, p2);
        Gizmos.DrawLine(p2, p3);
        Gizmos.DrawLine(p3, p4);
        Gizmos.DrawLine(p4, p0);
    }
#endif
}
