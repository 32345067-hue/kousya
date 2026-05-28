using UnityEngine;
using UnityEngine.UI;

public class TwoWayWarp : MonoBehaviour
{
    [Header("ワープ先の設定")]
    [Tooltip("もう片方のワープポイント（TwoWayWarp）をここにドラッグ＆ドロップします")]
    public TwoWayWarp otherWarp; 

    [Header("プレイヤーとUIの設定")]
    public GameObject player;            
    public Text displayText;            

    [Header("表示する文字")]
    [Tooltip("「〇〇へ行く」などの文字を入力します")]
    public string warpText = "移動する";

    private bool canTeleport = false;    
    
    // 全てのワープで共有するクールダウン（連続ワープによる無限ループ防止）
    private static float lastWarpTime = 0f;
    private const float warpCooldown = 1.0f;

    private void Start()
    {
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            canTeleport = true;
            if (displayText != null)
            {
                displayText.text = warpText;
                displayText.gameObject.SetActive(true); 
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
        {
            canTeleport = false;
            if (displayText != null)
            {
                displayText.gameObject.SetActive(false); 
            }
        }
    }

    private void Update()
    {
        // スペースキーが押され、かつ前回のワープから1秒以上経過している場合
        if (canTeleport && Input.GetKeyDown(KeyCode.Space) && Time.time > lastWarpTime + warpCooldown)
        {
            if (otherWarp != null && player != null)
            {
                lastWarpTime = Time.time; // ワープした時間を記録
                
                // ワープ時の「沈み・すり抜け」を防止するため、プレイヤーの落下速度をリセット
                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.velocity = Vector3.zero;
                }
                
                // 相棒のワープポイントの位置より「わずかに上（10cm）」にプレイヤーを移動（めり込み防止の最低限の高さ）
                player.transform.position = otherWarp.transform.position + new Vector3(0, 0.1f, 0);

                // プレイヤーの向きを相棒の向きに合わせる
                player.transform.rotation = otherWarp.transform.rotation;
            }
            else
            {
                Debug.LogWarning("相棒のワープポイントか、プレイヤーが設定されていません！");
            }
        }
    }
}
