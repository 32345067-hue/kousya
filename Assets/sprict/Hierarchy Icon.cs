using UnityEditor;
using UnityEngine;

public static class HierarchyIcon
{
    private const int ICON_SIZE = 16;

    // activation を trueにすると実行され，falseにすると実行されなくなります。
    private readonly static bool activation = true;
    // notification は，Debug.Logに読み込み状況を表示(true)/非表示(false)する設定です。
    private readonly static bool notification = true;

    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        if(activation){
            EditorApplication.hierarchyWindowItemOnGUI += OnGUI;
            if(notification){
                Debug.Log("Hierarchy Icon.cs is Sucessfully (Re)Roaded!");
            }
        }
        else if(notification){
            Debug.Log("Hierarcht Icon.cs was disabled!");
        }
    }
    
    private static void OnGUI(int instanceID, Rect selectionRect)
    {
        // instanceID をオブジェクト参照に変換
        var go = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
        if (go == null)
        {
            return;
        }

        // オブジェクトが所持しているコンポーネント一覧を取得
        var components = go.GetComponents<Component>();
        if (components.Length == 0)
        {
            return;
        }

        selectionRect.x = selectionRect.xMax - ICON_SIZE * components.Length;
        selectionRect.width = ICON_SIZE;

        foreach (var component in components)
        {
            // コンポーネントのアイコン画像を取得
            var texture2D = AssetPreview.GetMiniThumbnail(component);

            GUI.DrawTexture(selectionRect, texture2D);
            selectionRect.x += ICON_SIZE;
        }
    }
}

