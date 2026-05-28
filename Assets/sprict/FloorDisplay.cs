using UnityEngine;
using TMPro; // TextMeshProを使うために必要
using UnityEngine.SceneManagement;

public class FloorDisplay : MonoBehaviour
{
    [Header("UIの設定")]
    [Tooltip("階数を表示するTextMeshProのテキスト")]
    public TextMeshProUGUI floorText;
    
    [Header("1階・2階の判定用")]
    [Tooltip("プレイヤーをセットしてください")]
    public Transform player;

    [Tooltip("1階と2階の境界となるY座標（これより上なら2階と判定）")]
    public float thresholdY = 3.5f; // 環境に合わせて数字を調整してください

    void Update()
    {
        // テキストがセットされていない場合は何もしない
        if (floorText == null) return;

        // 現在のシーン名を取得
        string currentScene = SceneManager.GetActiveScene().name;

        // シーンごとに表示テキストを変える
        if (currentScene == "scenes 3floor")
        {
            floorText.text = "3階";
        }
        else if (currentScene == "scenes 4floor")
        {
            floorText.text = "4階";
        }
        else if (currentScene == "scenes 1and2floor")
        {
            // プレイヤーの高さ（Y座標）で1階か2階かを判定する
            if (player != null)
            {
                if (player.position.y >= thresholdY)
                {
                    floorText.text = "2階";
                }
                else
                {
                    floorText.text = "1階";
                }
            }
        }
    }
}
