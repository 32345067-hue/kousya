using UnityEngine;

public class warpscenebetuout: MonoBehaviour
{
    public GameObject player; // シーン内のプレイヤーオブジェクト

    private void Start()
    {
        // もし保存された位置データが存在すれば、プレイヤーをその位置に移動
        if (PlayerPrefs.HasKey("PlayerX"))
        {
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            float z = PlayerPrefs.GetFloat("PlayerZ");

            player.transform.position = new Vector3(x, y, z);

            // 保存データをクリア
            PlayerPrefs.DeleteKey("PlayerX");
            PlayerPrefs.DeleteKey("PlayerY");
            PlayerPrefs.DeleteKey("PlayerZ");
        }
    }
}
