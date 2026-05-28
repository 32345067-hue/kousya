using UnityEngine;

public class TeacherTalk : MonoBehaviour
{
    [Header("先生の名前")]
    public string teacherName = "先生";

    [Header("話す内容（複数行書けます）")]
    [TextArea(3, 10)]
    public string[] messages;
}
