using UnityEngine;
using UnityEngine.SceneManagement; // シーン移動に必要
using UnityEngine.UI; // Textに必要

public class SceneWarpWithText : MonoBehaviour
{
    [Header("ワープ先の設定")]
    [Tooltip("移動先のシーン名を入力（例: scenes3floor）")]
    public string targetSceneName; 
    
    [Tooltip("移動先のシーンでのプレイヤーの出現座標")]
    public Vector3 targetPosition; 

    [Header("プレイヤーとUIの設定")]
    public GameObject player;            
    public Text displayText;            

    [Header("表示する文字")]
    [Tooltip("「3階に行く」などの文字を入力します")]
    public string warpText = "移動する";

    private bool canTeleport = false;    

    private void Start()
    {
        // 最初は文字を隠しておく
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // プレイヤーが近づいたら文字を表示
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
        // プレイヤーが離れたら文字を消す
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
        // 範囲内にいてスペースキーが押されたらワープ実行
        if (canTeleport && Input.GetKeyDown(KeyCode.Space))
        {
            if (player != null && !string.IsNullOrEmpty(targetSceneName))
            {
                // 次のシーンでプレイヤーが出現する場所（座標）をセーブデータとして保存
                PlayerPrefs.SetFloat("PlayerX", targetPosition.x);
                PlayerPrefs.SetFloat("PlayerY", targetPosition.y);
                PlayerPrefs.SetFloat("PlayerZ", targetPosition.z);

                // 移動前に文字を消しておく（次のシーンに残らないように）
                if (displayText != null)
                {
                    displayText.gameObject.SetActive(false); 
                }

                // 指定したシーンへ移動！
                SceneManager.LoadScene(targetSceneName);
            }
            else
            {
                Debug.LogWarning("ワープ先のシーン名、またはプレイヤーが設定されていません！");
            }
        }
    }
}
