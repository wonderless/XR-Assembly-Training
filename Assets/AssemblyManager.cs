using UnityEngine;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.UI;

public class AssemblyManager : MonoBehaviour
{
    public AssemblyZone[] zones;
    public GameObject[] pieces;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
    public Button restartButton;

    private float startTime;
    private bool finished = false;
    private int attempt = 1;
    private int errors = 0;
    private List<string> sessionData = new List<string>();
    private Vector3[] pieceStartPositions;

    void Start()
    {
        startTime = Time.time;
        sessionData.Add("attempt,time,errors,completed");
        restartButton.gameObject.SetActive(false);

        pieceStartPositions = new Vector3[pieces.Length];
        for (int i = 0; i < pieces.Length; i++)
            pieceStartPositions[i] = pieces[i].transform.position;

        restartButton.onClick.AddListener(Restart);
    }

    void Update()
    {
        if (finished) return;

        float elapsed = Time.time - startTime;
        timerText.text = "Time: " + elapsed.ToString("F1") + "s";

        int completed = 0;
        foreach (AssemblyZone zone in zones)
            if (zone.isCompleted) completed++;

        scoreText.text = "Pieces: " + completed + "/3";

        if (completed == 3)
        {
            finished = true;
            feedbackText.text = "Completed in " + elapsed.ToString("F1") + "s!";
            feedbackText.color = Color.green;
            restartButton.gameObject.SetActive(true);
            sessionData.Add(attempt + "," + elapsed.ToString("F2") + "," + errors + ",true");
            SaveData();
        }
    }

    public void RegisterError()
    {
        errors++;
        feedbackText.text = "Wrong piece!";
        feedbackText.color = Color.red;
        Invoke("ResetFeedback", 1.5f);
    }

    void ResetFeedback()
    {
        feedbackText.text = "Assemble the pieces!";
        feedbackText.color = Color.white;
    }

    void Restart()
    {
        attempt++;
        errors = 0;
        finished = false;
        startTime = Time.time;
        restartButton.gameObject.SetActive(false);
        feedbackText.text = "Assemble the pieces!";
        feedbackText.color = Color.white;

        for (int i = 0; i < pieces.Length; i++)
        {
            pieces[i].transform.position = pieceStartPositions[i];
            pieces[i].GetComponent<DraggablePiece>().isPlaced = false;
        }

        foreach (AssemblyZone zone in zones)
            zone.Reset();
    }

    void SaveData()
    {
        string path = Application.persistentDataPath + "/assembly_data.csv";
        File.WriteAllLines(path, sessionData);
        Debug.Log("Data saved to: " + path);
    }
}