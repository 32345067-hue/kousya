using UnityEngine;

public class PlayerTalk : MonoBehaviour
{
    [Header("話しかけられる距離")]
    public float talkDistance = 3.0f;

    void Update()
    {
        // もしすでに会話中だったら、もう一度話しかける判定はしない
        if (TalkManager.instance != null && TalkManager.instance.isTalking)
        {
            return; // ここで処理をストップ
        }

        // スペースキーを押したとき
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // カメラの正面（画面中央）に向かって、目に見えない光線（Ray）を作る
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            // 光線を talkDistance の距離だけ飛ばして、何かに当たったかチェック
            if (Physics.Raycast(ray, out hit, talkDistance))
            {
                // 当たった相手（またはその親）に TeacherTalk スクリプトがついているかチェック
                TeacherTalk teacher = hit.collider.GetComponentInParent<TeacherTalk>();
                
                // もし TeacherTalk がついていたら（つまり先生だったら）会話開始！
                if (teacher != null)
                {
                    TalkManager.instance.StartTalk(teacher);
                }
                // ※壁や床に当たった場合は何もせず無視するようになりました
            }
        }
    }
}
