using UnityEngine;

public class rigidbodyplayer : MonoBehaviour
{
    private Rigidbody rb; // Rigidbodyを格納する変数

    void Start()
    {
        // Rigidbodyを取得
        rb = GetComponent<Rigidbody>();

        // Rigidbodyが存在しない場合のエラーチェック
        if (rb == null)
        {
            Debug.LogError($"Rigidbodyがアタッチされていません: {gameObject.name}");
        }
    }

    void Update()
    {
        if (rb != null)
        {
            // Rigidbodyがある場合のみ処理を実行
            rb.velocity = new Vector3(1, 0, 0); // 例: 適当な動き
        }
    }
}
