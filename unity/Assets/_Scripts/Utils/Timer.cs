using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.IO;
using System.Data;

public class Timer : MonoBehaviour
{
    // Existing variables
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI timerTextNetwork;
    public TextMeshProUGUI leaderBoard;
    public Image TCPserver;

    public Image Bluetooth;

    public Image Controller;
    public static float elapsedTime = 0f;
    public float elapsedTimeNetwork = 0f;
    private Coroutine timerCoroutine;
    private Coroutine timerCoroutineNetwork;
    public static int numberDroneDied = 0;

    public TMP_InputField nameInputField; // InputField for the player's name

    // Data structures for leaderboard
    [System.Serializable]
    public class LeaderboardEntry
    {
        public string name;
        public float time;
    }

    [System.Serializable]
    public class LeaderboardData
    {
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    }

    public List<LeaderboardEntry> leaderboardEntries = new List<LeaderboardEntry>();

    void Start()
    {
        numberDroneDied = 0;
        elapsedTime = 0;
        elapsedTimeNetwork = 0;
        
        // Load leaderboard from file
        LoadLeaderboardFromFile();
        UpdateLeaderboardDisplay();

        // Initialize the timer display
        UpdateTimerDisplay();
        UpdateTimerDisplayNetwork();

        // Hide status indicators and their parent objects
        if (TCPserver != null)
        {
            TCPserver.enabled = false;
            if (TCPserver.transform.parent != null)
                TCPserver.transform.parent.gameObject.SetActive(false);
            else
                TCPserver.gameObject.SetActive(false);
        }
        if (Bluetooth != null)
        {
            Bluetooth.enabled = false;
            if (Bluetooth.transform.parent != null)
                Bluetooth.transform.parent.gameObject.SetActive(false);
            else
                Bluetooth.gameObject.SetActive(false);
        }
        if (Controller != null)
        {
            Controller.enabled = false;
            if (Controller.transform.parent != null)
                Controller.transform.parent.gameObject.SetActive(false);
            else
                Controller.gameObject.SetActive(false);
        }

        StartCoroutine(updateStatus());
    }

    void HideLeaderboard()
    {
        leaderBoard.text = "";
        nameInputField.enabled = false;
    }

    void ShowLeaderboard()
    {
        UpdateLeaderboardDisplay();
        nameInputField.enabled = false;
    }

    public void Restart()
    {
        elapsedTime = 0;
        elapsedTimeNetwork = 0;
        numberDroneDied = 0;


        UpdateTimerDisplay();
        UpdateTimerDisplayNetwork();

        StopTimerNetwork();
        StopTimer();

        ShowLeaderboard();
    }

    public void StartTimer()
    {
        if (timerCoroutine == null)
        {
            elapsedTime = 0f;
            UpdateTimerDisplay();
            HideLeaderboard();
            timerCoroutine = StartCoroutine(TimerCoroutine());
        }
    }

    IEnumerator updateStatus()
    {
        // Hidden - TCP, Bluetooth, Controller status indicators disabled
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void DroneDiedCallback()
    {
        numberDroneDied++;
        elapsedTime += 5;
    }

    public void StopTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
            UpdateTimerDisplay();
          // SaveScore();
        }
    }

    public void SaveScore()
    {
        if (elapsedTime <= 10)
        {
            return;
        }
        // Get the player's name from the InputField
        string playerName = nameInputField.text;



        // Create a new leaderboard entry
        LeaderboardEntry newEntry = new LeaderboardEntry
        {
            name = playerName,
            time = elapsedTime + elapsedTimeNetwork
        };

        // Add the new entry to the list
        leaderboardEntries.Add(newEntry);

        // Sort the list by time (ascending)
        leaderboardEntries.Sort((x, y) => x.time.CompareTo(y.time));

        // Keep only the top 10 entries
        if (leaderboardEntries.Count > 10)
        {
            leaderboardEntries.RemoveRange(10, leaderboardEntries.Count - 10);
        }

        // Update the leaderboard display
        UpdateLeaderboardDisplay();

        // Save the leaderboard to file
        SaveLeaderboardToFile();
    }

    public void SaveLeaderboardToFile()
    {
        LeaderboardData leaderboardData = new LeaderboardData
        {
            entries = leaderboardEntries
        };

        string json = JsonUtility.ToJson(leaderboardData, true);
        string path = Path.Combine(Application.persistentDataPath, "leaderboard.json");
        File.WriteAllText(path, json);
    }

    public void LoadLeaderboardFromFile()
    {
        string path = Path.Combine(Application.persistentDataPath, "leaderboard.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            LeaderboardData leaderboardData = JsonUtility.FromJson<LeaderboardData>(json);
            leaderboardEntries = leaderboardData.entries;
        }
    }

    private void UpdateLeaderboardDisplay()
    {
        leaderBoard.text = "Leaderboard:\n";
        int rank = 1;
        foreach (var entry in leaderboardEntries)
        {
            leaderBoard.text += $"{rank}. {entry.name} : {entry.time:F2}\n";
            rank++;
        }
    }

    public void StartTimerNetwork()
    {
        if (elapsedTime == 0)
        {
            return;
        }
        if (timerCoroutineNetwork == null)
        {
            timerCoroutineNetwork = StartCoroutine(TimerCoroutineNetwork());
        }
    }

    public void StopTimerNetwork()
    {
        if (timerCoroutineNetwork != null)
        {
            StopCoroutine(timerCoroutineNetwork);
            timerCoroutineNetwork = null;
        }
    }

    private IEnumerator TimerCoroutine()
    {
        while (true)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
            yield return null;
        }
    }


    private IEnumerator TimerCoroutineNetwork()
    {
        while (true)
        {
            elapsedTimeNetwork += Time.deltaTime;
            UpdateTimerDisplayNetwork();
            yield return null;
        }
    }

    private void UpdateTimerDisplay()
    {
        // Run-timer HUD suppressed — elapsedTime is still tracked and saved to
        // the trajectory JSON. Restore the original lines below to re-enable.
        // string extra = LevelConfiguration._TimeSensitive ? " / "+LevelConfiguration._TimeToComplete : "";
        // timerText.text = elapsedTime.ToString("F2") + extra;
        if (timerText != null) timerText.text = "";
    }

    private void UpdateTimerDisplayNetwork()
    {
        // Network-timer HUD suppressed — see UpdateTimerDisplay() for rationale.
        // timerTextNetwork.text = elapsedTimeNetwork.ToString("F2");
        if (timerTextNetwork != null) timerTextNetwork.text = "";
    }

    public static bool isValidTime()
    {
        if(LevelConfiguration._TimeSensitive)
        {
            return elapsedTime <= LevelConfiguration._TimeToComplete;
        }
        return true;
    }
}
