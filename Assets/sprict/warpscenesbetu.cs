using UnityEngine;
using UnityEngine.SceneManagement;

public class warpscenesbetu : MonoBehaviour
{
    public string targetSceneName;  // ワープ先のシーン名（例: "4"）
    public Vector3 targetPosition; // ワープ先シーンでのプレイヤー位置
    public GameObject player;      // プレイヤーオブジェクト

    private bool canTeleport = false; // ワープ可能かどうか

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            canTeleport = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
        {
            canTeleport = false;
        }
    }

    private void Update()
    {
        if (canTeleport && Input.GetKeyDown(KeyCode.Space))
        {
            // プレイヤー位置を保存
            PlayerPrefs.SetFloat("PlayerX", targetPosition.x);
            PlayerPrefs.SetFloat("PlayerY", targetPosition.y);
            PlayerPrefs.SetFloat("PlayerZ", targetPosition.z);

            // シーンを切り替える
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
