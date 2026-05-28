using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(LineRenderer))]
public class NavigationManager : MonoBehaviour
{
    [Header("経路探索の設定")]
    [Tooltip("プレイヤーのTransformを設定してください")]
    public Transform player;
    [Tooltip("目的地のTransformを設定してください")]
    public Transform target;

    [Header("線の見た目調整")]
    public float lineWidth = 0.3f;
    public float pathHeightOffset = 0.1f; // 床に埋もれないように少し上に浮かせる

    private LineRenderer lineRenderer;
    private NavMeshPath path;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        path = new NavMeshPath();

        // 線の太さを設定
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
    }

    void Update()
    {
        if (player != null && target != null)
        {
            // プレイヤーから目的地までの経路を計算
            NavMesh.CalculatePath(player.position, target.position, NavMesh.AllAreas, path);

            // 経路が見つかった場合、線を引く
            if (path.status == NavMeshPathStatus.PathComplete)
            {
                lineRenderer.positionCount = path.corners.Length;
                
                for (int i = 0; i < path.corners.Length; i++)
                {
                    // 床に埋もれないようにY座標を少し上げる
                    Vector3 cornerPos = path.corners[i];
                    cornerPos.y += pathHeightOffset;
                    lineRenderer.SetPosition(i, cornerPos);
                }
            }
            else
            {
                // 経路がない場合は線を消す
                lineRenderer.positionCount = 0;
            }
        }
    }
}
