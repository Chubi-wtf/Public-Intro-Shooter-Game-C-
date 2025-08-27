using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Text;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    private class HighscoreData { public List<float> bestTimes = new List<float>(); }
    public static GameManager Instance;
    public bool IsGameActive => !isGameOver && !ElJuegoEstaPausado;

    [Header("Referencias de UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI targetsText;
    public GameObject recordsPanel;
    public TextMeshProUGUI recordsText;
    public GameObject introPanel;

    [Header("Configuración del Juego")]
    public float timeLimit = 30f;

    private float currentTime;
    private int totalTargets;
    private int targetsDestroyed = 0;
    private bool isGameOver = false;
    private bool ElJuegoEstaPausado = true;

    void Awake()
    {
        if (Instance == null) { Instance = this; } else { Destroy(gameObject); }
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0;
        ElJuegoEstaPausado = true;
        introPanel.SetActive(true);
        currentTime = timeLimit;
        totalTargets = GameObject.FindGameObjectsWithTag("Target").Length;
        UpdateandoTargets();
        int minutazo = Mathf.FloorToInt(currentTime / 60);
        int segundazo = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("Tiempo: {0:00}:{1:00}", minutazo, segundazo);
    }

    void Update()
    {
        if (isGameOver || ElJuegoEstaPausado)
        {
            PausaInput();
            return;
        }
        RunGameTimer();
    }

    void RunGameTimer()
    {
        currentTime -= Time.deltaTime;
        if (currentTime <= 0)
        {
            currentTime = 0;
            LoseGame();
        }
        int minutazo = Mathf.FloorToInt(currentTime / 60);
        int segundazo = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("Tiempo: {0:00}:{1:00}", minutazo, segundazo);
    }

    void PausaInput()
    {
        if (Input.GetKey(KeyCode.R))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            UpdateaRecords();
            recordsPanel.SetActive(true);
        }
        if (Input.GetKeyUp(KeyCode.Tab))
        {
            recordsPanel.SetActive(false);
        }
    }

    public void TargetDestroyed()
    {
        if (isGameOver) return;
        targetsDestroyed++;
        UpdateandoTargets();
        if (targetsDestroyed >= totalTargets)
        {
            WinGame();
        }
    }

    void UpdateandoTargets()
    {
        if (targetsText != null)
        {
            targetsText.text = "Blancos: " + targetsDestroyed + " / " + totalTargets;
        }
    }

    void WinGame()
    {
        isGameOver = true;
        Time.timeScale = 0;
        timerText.text = "¡VICTORIA!";

        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        float timeTaken = timeLimit - currentTime;
        GuardaLosTiempos(timeTaken);
    }

    void LoseGame()
    {
        isGameOver = true;
        Time.timeScale = 0;
        timerText.text = "DERROTA";
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void GuardaLosTiempos(float newTime)
    {
        string json = PlayerPrefs.GetString("BestTimes", "{}");
        HighscoreData data = JsonUtility.FromJson<HighscoreData>(json);
        data.bestTimes.Add(newTime);
        data.bestTimes.Sort();
        if (data.bestTimes.Count > 5)
        {
            data.bestTimes.RemoveRange(5, data.bestTimes.Count - 5);
        }
        string updatedJson = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("BestTimes", updatedJson);
        PlayerPrefs.Save();
    }

    private void UpdateaRecords()
    {
        string json = PlayerPrefs.GetString("BestTimes", "{}");
        HighscoreData data = JsonUtility.FromJson<HighscoreData>(json);
        if (data.bestTimes.Count == 0)
        {
            recordsText.text = "Aún no hay récords.";
            return;
        }
        StringBuilder builder = new StringBuilder();
        builder.AppendLine("--- Mejores Tiempos ---");
        for (int i = 0; i < data.bestTimes.Count; i++)
        {
            builder.AppendLine((i + 1) + ". " + data.bestTimes[i].ToString("F2") + "s");
        }
        recordsText.text = builder.ToString();
    }

    public void StartJueguito()
    {
        ElJuegoEstaPausado = false;
        Time.timeScale = 1;
        introPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}