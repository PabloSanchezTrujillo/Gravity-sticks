using System.IO;
using UnityEditor;
using UnityEngine;

public class SaveScoreManager : MonoBehaviour
{
    public static SaveScoreManager Instance { get; private set; }
    
    [SerializeField] private PlayerName playerName;
    [SerializeField] private TextAsset scoresFile;

    private void Awake()
    {
        // Si ya existe otra instancia, esta sobra: se destruye
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        // Limpia la referencia si se destruye la instancia activa
        if (Instance == this)
            Instance = null;
    }
    
    public void SaveScore()
    {
        ScoreEntry scoreEntry = new()
        {
            Player = playerName.PlayerNameString,
            Score = ScoreManager.Instance.TotalScore
        };
        
        // Leer el JSON y añadir un element a la lista
        string rawJson = scoresFile.text;
        ScoreListWrapper wrapper = JsonUtility.FromJson<ScoreListWrapper>(rawJson);
        wrapper.Scores.Add(scoreEntry);
        
        // Escribir en el JSON
        string json = JsonUtility.ToJson(wrapper, true);
        string filePath = AssetDatabase.GetAssetPath(scoresFile);
        File.WriteAllText(filePath, json);
        
        AssetDatabase.ImportAsset(filePath);
    }
}
