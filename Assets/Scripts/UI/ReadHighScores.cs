using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ReadHighScores : MonoBehaviour
{
    [SerializeField] private TextAsset scoresFile;
    [SerializeField] private TextMeshProUGUI scoresText;
    
    private List<ScoreEntry> Top10HighScores = new List<ScoreEntry>();

    private void OnEnable()
    {
        if (scoresFile != null)
        {
            string rawJson = scoresFile.text;
            ScoreListWrapper wrapper = JsonUtility.FromJson<ScoreListWrapper>(rawJson);
            
            if (wrapper?.Scores != null)
            {
                Top10HighScores = wrapper.Scores
                    .OrderByDescending(s => s.Score)
                    .Take(10)
                    .ToList();

                string highscoresText = string.Empty;
                
                foreach (ScoreEntry entry in Top10HighScores)
                {
                    highscoresText += $"{entry.Player} - {entry.Score} \n";
                }

                scoresText.text = highscoresText;
            }
        }
    }
}

[Serializable]
public class ScoreListWrapper
{
    public List<ScoreEntry> Scores;
}

[Serializable]
public class ScoreEntry
{
    public string Player;
    public long Score;
}
