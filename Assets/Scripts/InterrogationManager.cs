using UnityEngine;
using TMPro;
using UnityEngine.Serialization;
using UnityEngine.UI;

[System.Serializable]
public class Question
{
    public string questionText;
    public string answer;
    public string bodyLanguage;
    public bool isLie;
    public string reactionIfCalledLiar;
    public string reactionIfCalledTruth;
}
[System.Serializable]
public class Suspect
{
    public string name;
    [FormerlySerializedAs("questions")]
    public Question[] killerQuestions;
    public Question[] innocentQuestions;
}
public class InterrogationManager : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public TMP_Text bodyLanguageText;
    public TMP_Text[] questionButtons;
    public GameObject questionPanel;
    public GameObject judgePanel;
    public GameObject continuePanel;
    public GameObject suspectSelectPanel;
    public Suspect[] suspects;
    public int questionsPerSuspect = 3;
    int killerIndex;
    int currentSuspectIndex;
    int currentQuestionIndex;
    int score = 0;
    int[] questionsAsked;
    bool[][] asked;
    public GameObject accusationPanel;
    public GameObject winPanel;
    public GameObject losePanel;
    void Start()
    {
        killerIndex = Random.Range(0, suspects.Length);
        questionsAsked = new int[suspects.Length];
        asked = new bool[suspects.Length][];
        for (int i = 0; i < suspects.Length; i++)
        {
            asked[i] = new bool[questionButtons.Length];
        }
        ShowSuspectSelect();
    }
    public void ShowSuspectSelect()
    {
        bool everyoneDone = true;
        for (int i = 0; i < suspects.Length; i++)
        {
            if (questionsAsked[i] < questionsPerSuspect)
            {
                everyoneDone = false;
            }
        }
        if (everyoneDone)
        {
            EndInterrogation();
            return;
        }
        HideAllPanels();
        suspectSelectPanel.SetActive(true);
        nameText.text = "";
        bodyLanguageText.text = "";
        dialogueText.text = "who do you want to interrogate?";
    }
    public void SelectSuspect(int suspectIndex)
    {
        if (questionsAsked[suspectIndex] >= questionsPerSuspect)
        {
            dialogueText.text = "you already questiond " + suspects[suspectIndex].name + ".";
            return;
        }
        currentSuspectIndex = suspectIndex;
        ShowQuestionMenu("what is your question?");
    }
    public void ShowQuestionMenu(string question)
    {
        suspectSelectPanel.SetActive(false);
        questionPanel.SetActive(true);
        judgePanel.SetActive(false);
        continuePanel.SetActive(false);
        dialogueText.text = question;
        bodyLanguageText.text = "";
        Suspect currentSuspect = suspects[currentSuspectIndex];
        nameText.text = currentSuspect.name;
        Question[] currentQuestions = GetQuestions(currentSuspectIndex);
        for (int i = 0; i < questionButtons.Length; i++)
        {
            if (i < currentQuestions.Length)
            {
                questionButtons[i].text = currentQuestions[i].questionText;
                if (asked[currentSuspectIndex][i])
                {
                    questionButtons[i].text = questionButtons[i].text + " (asked)";
                }
            }
        }
    }
    public void AskQuestion(int questionIndex)
    {
        if (asked[currentSuspectIndex][questionIndex])
        {
            return;
        }
        currentQuestionIndex = questionIndex;
        asked[currentSuspectIndex][questionIndex] = true;
        questionsAsked[currentSuspectIndex] = questionsAsked[currentSuspectIndex] + 1;
        Question q = GetQuestions(currentSuspectIndex)[questionIndex];
        questionPanel.SetActive(false);
        judgePanel.SetActive(true);
        dialogueText.text = q.answer;
        bodyLanguageText.text = q.bodyLanguage;
    }
    public void AccuseLiar()
    {
        Judge(true);
    }
    public void AccuseTruthTeller()
    {
        Judge(false);
    }
    void Judge(bool playerSaysLying)
    {
        Question q = GetQuestions(currentSuspectIndex)[currentQuestionIndex];
        if (playerSaysLying == q.isLie)
        {
            score = score + 1;
        }
        judgePanel.SetActive(false);
        bodyLanguageText.text = "";

        if (playerSaysLying)
        {
            dialogueText.text = q.reactionIfCalledLiar;
        }
        else
        {
            dialogueText.text = q.reactionIfCalledTruth;
        }

        continuePanel.SetActive(true);
    }
    public void Continue()
    {
        continuePanel.SetActive(false);
        if (questionsAsked[currentSuspectIndex] >= questionsPerSuspect)
        {
            ShowSuspectSelect();
        }
        else
        {
            ShowQuestionMenu("Anything else?");
        }
    }
    void EndInterrogation()
    {
        HideAllPanels();
        accusationPanel.SetActive(true);
        nameText.text = "";
        bodyLanguageText.text = "";
        dialogueText.text = "You questioned everyone. Who is the killer?";
    }
    Question[] GetQuestions(int suspectIndex)
    {
        if (suspectIndex == killerIndex)
        {
            return suspects[suspectIndex].killerQuestions;
        }
        else
        {
            return suspects[suspectIndex].innocentQuestions;
        }
    }
    void HideAllPanels()
    {
        suspectSelectPanel.SetActive(false);
        questionPanel.SetActive(false);
        judgePanel.SetActive(false);
        continuePanel.SetActive(false);
        accusationPanel.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }
    public void Accuse(int suspectIndex)
    {
        HideAllPanels();

        if (suspectIndex == killerIndex)
        {
            winPanel.SetActive(true);
            dialogueText.text = "You caught the killer. It was " + suspects[killerIndex].name + ".";
        }
        else
        {
            losePanel.SetActive(true);
            dialogueText.text = "Wrong person. The killer was " + suspects[killerIndex].name + ".";
        }
    }

}