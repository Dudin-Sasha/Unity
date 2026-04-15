using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogSc : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialogPanel;
    public TMP_Text speakerText;
    public TMP_Text dialogText;
    public Button[] answerButtons;          // 4 кнопки
    public TMP_Text[] answerTexts;          // подписи к кнопкам

    private DialogAsset currentDialog;
    private int currentLineId = 0;

    public void StartDialog(DialogAsset dialog)
    {
        //Debug.Log("dialog is started with "+dialog.name);
        currentDialog = dialog;
        currentLineId = 0;
        dialogPanel.SetActive(true);

        Time.timeScale = 0f;               // пауза, если нужно
        ShowLine();
    }

    private void ShowLine()
    {
        Debug.Log("showline is started");

        var line = currentDialog.lines[currentLineId];
        speakerText.text = line.speaker;

        dialogText.text  = line.text;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            bool hasAnswer = i < line.answers.Length && !string.IsNullOrEmpty(line.answers[i]);
            answerButtons[i].gameObject.SetActive(hasAnswer);
            if (hasAnswer)
            {
                int idx = i;                // захватываем индекс для замыкания
                answerTexts[i].text = line.answers[i];
                answerButtons[i].onClick.RemoveAllListeners();
                answerButtons[i].onClick.AddListener(() => OnAnswerSelected(idx));
            }
        }
    }

    private void OnAnswerSelected(int answerIndex)
    {
        Debug.Log("answer selected");

        var line = currentDialog.lines[currentLineId];
        int nextId = line.nextLineIds[answerIndex];

        if (nextId < 0)          // конец диалога
        {
            EndDialog();
            return;
        }

        currentLineId = nextId;
        ShowLine();
    }



    public void EndDialog()
    {
        dialogPanel.SetActive(false);
        Time.timeScale = 1f;
        // сюда можно добавить дополнительные действия (изменить отношение, открыть квест и т.д.)
    }
}
