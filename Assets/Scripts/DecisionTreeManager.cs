using UnityEngine;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DecisionTreeManager : MonoBehaviour{

    [SerializeField] private TMP_InputField playerInput; //The input field where the player types; the AI judges this text
    private bool autoGuilty = false; //True once the player confesses, which makes the verdict guilty regardless of the other answers
    private int dupeChecker = 0; //The last random question number, so it isn't repeated in a row
    private int guiltyCount = 0; //How many answers the AI judged guilty
    private bool titleScreenNextFrame = false; //True after the verdict is shown, so the next right click goes to the main menu
    private bool endGame = false; //True once the third question is shown, so the next Enter gives the verdict
    private string decision; //Stores the output to be checked on whether the AI thought the user was suspicious or not

    
    public string examplesResource = "ai"; //Starting data
    public string toBeSaved = "ai.json"; //Save file
    

    public int question = 0; //Helps keep track of which question the player is on (1 to 3)
    public string theQuestion = " "; //The string value for the questions asked and for the end screen
    public TMP_Text questionText; //The on-screen text showing the questions and the verdict at the end

    private ExampleList data; //All the training examples the AI learns from
    private Node tree; //The decision tree the AI uses to make its guesses

    private readonly List<string> attributes = new List<string> {"contradicts", "detail", "selfMentioned", "confess"};
    private string SavePath => Path.Combine(Application.persistentDataPath,toBeSaved);

    
    void Start(){
        Debug.Log("Save file: " + SavePath);
        data = LoadExamples();
        RebuildTree();
        questionSelector();
    }
    
    //Loads the save file if one exists, otherwise the starting data from Resources
    ExampleList LoadExamples(){
        if (File.Exists(SavePath))
            return JsonUtility.FromJson<ExampleList>(File.ReadAllText(SavePath));

        TextAsset start = Resources.Load<TextAsset>(examplesResource);
        if (start != null){
            return JsonUtility.FromJson<ExampleList>(start.text);
        }

        Debug.LogWarning("No starting data found, so the AI starts empty.");
        return new ExampleList();
    }

    //Saves all examples (starting and learned) to the save file so learning carries over between play sessions
    void SaveExamples(){
        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
    }

    //Builds the decision tree from the current examples using ID3
    void RebuildTree(){
        tree = data.examples.Count > 0 ? ID3.Build(data.examples, attributes) : null;
    }

    SavedExample CurrentSituation(){
        string playerStatement = playerInput.text;
        string statement = " " + playerStatement.ToLower() + " ";
        statement = statement.Replace("-", " ");
        statement = statement.Replace(".", " ");
        statement = statement.Replace(",", " ");
        statement = statement.Replace("!", " ");
        statement = statement.Replace("?", " ");

        //Turns the player's typed statement into the four attributes the tree uses, and sets autoGuilty if they confess
        SavedExample situation = new SavedExample{
            contradicts = (statement.Contains(" actually ") || statement.Contains(" but ")) ? "yes" : "no",
            detail = statement.Length > 40 ? "high" : "low",
            selfMentioned = statement.Contains(" i ") || statement.Contains(" me ") || statement.Contains(" my ") ? "yes" : "no",
            confess = statement.Contains(" i did it ") || statement.Contains(" it was me ") || statement.Contains(" guilty ") && !statement.Contains(" not guilty ") || statement.Contains(" confess ") || statement.Contains(" kill ") && !statement.Contains(" not kill ") || statement.Contains(" killing ") && !statement.Contains(" no killing ") || statement.Contains(" killed ") && !statement.Contains(" no killed ") && !statement.Contains(" not killed ")? "yes" : "no"
        };
            if(situation.confess == "yes"){                    
                autoGuilty = true;
                }


        return situation;  
    }

    //Helps the AI decide if the user is innocent or guilty
    public string Decide(){
        return tree == null ? "innocent" : tree.Classify(CurrentSituation());
    }

    //Adds a labeled example to the dataset and rebuilds the tree so the AI uses it right away
    public void Learn(SavedExample situation, string resultSaved){
        situation.result = resultSaved;
        data.examples.Add(situation);
        RebuildTree();
    }


    //Update is called once per frame
    void Update(){
        if (Keyboard.current.enterKey.wasPressedThisFrame && endGame == false){
            decision = Decide();
            Debug.Log("AI decides: " + decision);
            if(decision == "suspicious" || decision == "lie"){
                guiltyCount++;
            }
            questionSelector();
            }
        else if(Keyboard.current.enterKey.wasPressedThisFrame && endGame == true && titleScreenNextFrame == false){
            decision = Decide();
            Debug.Log("AI decides: " + decision);
            if(decision == "suspicious" || decision == "lie"){
                guiltyCount++;
            }
            endGameMethod();
        }
        else if(Mouse.current.rightButton.wasPressedThisFrame  && endGame == true && titleScreenNextFrame == true){
                SceneManager.LoadScene("Main Menu");
            }
        }
    

    //Labels the current answer with the correct result, teaches it to the AI, then moves to the next question
    void Teach(string actionLearned){
        Learn(CurrentSituation(), actionLearned);
        Debug.Log($"Learned: {actionLearned} ({data.examples.Count} examples)");
        questionSelector();
    }

    //Saves the examples when the application quits.
    void OnApplicationQuit(){
        SaveExamples();
    }

    //Helps run through the logic of asking questions with a counter
    void questionSelector(){
        int theCount = 0;
        question += 1;
        theQuestion = " ";
        if(question==1){
            theQuestion = genRanQuestion();
        }
        else if(question==2){
            theQuestion = genRanQuestion();
        }
        else{
            theQuestion = "How do we know you're being honest?";
            theCount++;;
        }
        questionText.text = theQuestion;
        if(theCount ==1){
            endGame = true;
        }
        
    }

    //Generates a random question for the user during the first two questions.
    string genRanQuestion(){
        string returnThis = "Something not right btw";
        int whichOne = UnityEngine.Random.Range(1,7); //Returns a random number from 1 to 6
        if(dupeChecker == whichOne){  //Makes sure the same question isn't asked twice in a row
            while(dupeChecker == whichOne){
                whichOne = UnityEngine.Random.Range(1,7);
            }
        }
        dupeChecker = whichOne;
        if(whichOne == 1){
            returnThis = "Where were you when the crime happened?";
        }
        else if(whichOne == 2){
            returnThis = "How well did you know the victim?";
        }
        else if(whichOne == 3){
            returnThis = "When did you and the victim meet?";
        }
        else if(whichOne == 4){
            returnThis = "What were you doing when the crime happened?";
        }
        else if(whichOne==5){
            returnThis = "How did you and the victim first meet eachother?";
        }
        else{
            returnThis = "How did you feel about hearing the news for the first time?";
        }
        return returnThis;
    }

    //Runs after the last question to determine if the user is innocent or guilty.
    void endGameMethod(){
        Debug.Log(guiltyCount);
        if(guiltyCount >= 2 || autoGuilty == true){
                questionText.text = "I think you're guilty! \n YOU LOSE! \n Right click to go back to the main menu.";
            }
        else{
                questionText.text = "I think you're innocent! \n YOU WIN! \n Right click to go back to the main menu.";
            }
            titleScreenNextFrame = true; //After the verdict, the next right click returns the user to the main menu.
    }
}
