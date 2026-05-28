using UnityEngine;
using TMPro; // TextMeshProを使うために必要

public class TalkManager : MonoBehaviour
{
    public static TalkManager instance; // どこからでもこのスクリプトにアクセスできるようにする魔法の記述

    [Header("UIのパーツを入れる場所")]
    public GameObject talkPanel; // 背景のパネル
    public TextMeshProUGUI nameText; // 名前を表示するテキスト
    public TextMeshProUGUI messageText; // 話す内容を表示するテキスト

    private string[] currentMessages; // 今話している文章のリスト
    private int currentMessageIndex = 0; // 今何行目を読んでいるかのカウント
    public bool isTalking = false; // 今会話中かどうかを判定するスイッチ

    private void Awake()
    {
        // 起動時に自分自身を instance に登録する
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        // 最初は会話画面を見えないようにしておく
        talkPanel.SetActive(false);
    }

    private void Update()
    {
        // もし会話中なら
        if (isTalking)
        {
            // 「スペースキー」「左クリック」「Enterキー」のどれかを押したら次の文章へ進む
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))
            {
                ShowNextMessage();
            }
        }
    }

    // 会話をスタートする処理（PlayerTalk.csから呼ばれる）
    public void StartTalk(TeacherTalk teacher)
    {
        isTalking = true;
        talkPanel.SetActive(true); // 会話画面を表示！

        nameText.text = teacher.teacherName; // 先生の名前をセット
        currentMessages = teacher.messages; // 先生の持っている文章リストをセット
        currentMessageIndex = 0; // 最初の行からスタート

        ShowNextMessage(); // 1行目を表示する
    }

    // 次の文章を表示する処理
    public void ShowNextMessage()
    {
        // まだ読んでない文章が残っているかチェック
        if (currentMessageIndex < currentMessages.Length)
        {
            messageText.text = currentMessages[currentMessageIndex]; // 画面のテキストを書き換える
            currentMessageIndex++; // 次の行に進める
        }
        else
        {
            // 全ての文章を読み終わったら会話を終わらせる
            EndTalk();
        }
    }

    // 会話を終了する処理
    public void EndTalk()
    {
        isTalking = false;
        talkPanel.SetActive(false); // 会話画面を隠す
    }
}
