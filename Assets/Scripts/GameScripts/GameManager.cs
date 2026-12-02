using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int QuotaScore = 0;
    public int Score = 0;
    public int ComboScore = 0;
    public int Speed = 0;
    public int HighestCombo = 0;
    public int HighestSpeed = 0;

    public TextMeshProUGUI QuotaScoreField;
    public TextMeshProUGUI ScoreField;
    public TextMeshProUGUI ComboScoreField;
    public TextMeshProUGUI SpeedField;

    public TextMeshProUGUI HighestComboField;
    public TextMeshProUGUI HighestSpeedField;



    public string rankText;
    public string commentText;
    public TextMeshProUGUI Rank;
    public TextMeshProUGUI Comment;

    bool pause = false;
    bool gameIsPaused = false;


    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        GetInput();
        //Keeps the highest Value
        if(ComboScore < HighestCombo)
        {
            HighestCombo = ComboScore;
        }
        if(Speed < HighestSpeed)
        {
            HighestSpeed = Speed;
        }

        //Gives the Comment and Rank
        if(QuotaScore > Score)
        {
            rankText = "L";
            commentText = "Yikes... Do better";
        }
        else
        {
            rankText = "W";
            commentText = "You have the skills to pay my bills (please do)";
        }
        //Pausing
        if(pause)
        {
            pauseTheGame();
        }

        UpdateUI();
    }

    public void GetInput()
    {
        Keyboard kb = Keyboard.current;

        pause = kb.pKey.wasPressedThisFrame;
    }
    public void getProjectileValues(int pTotal, int sped, int comb)
    {
        Score = pTotal;
        Speed = sped;
        ComboScore = comb;
    }
    
    public void UpdateUI()
    {
        QuotaScoreField.text = QuotaScore.ToString();
        ScoreField.text = Score.ToString();
        ComboScoreField.text = ComboScore.ToString();
        SpeedField.text = Speed.ToString();

        HighestComboField.text = HighestCombo.ToString();
        HighestSpeedField.text = HighestSpeed.ToString();
        rankText = Rank.ToString();
        commentText = Comment.ToString();
    }

    public void pauseTheGame()
    {
        //Unpause
        if (gameIsPaused)
        {
            Debug.Log("Unpaused");

            return;
        }

        Debug.Log("Paused");
        gameIsPaused = true;
    }
}
