using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private SaveData currentSaveData; // Evitamos el conflicto de nombres con el método SaveData()
    private string filePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        filePath = Path.Combine(Application.persistentDataPath, "Save.data");
        
        // Cargamos los datos existentes al arrancar el juego
        LoadData();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SaveOnLoadScene;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SaveOnLoadScene;
    }

    public void SaveGame() // Cambiado de SaveData a SaveGame para evitar el solapamiento
    {
        if (currentSaveData == null)
            currentSaveData = new SaveData();

        int escenaActual = SceneManager.GetActiveScene().buildIndex;

        // Tu lógica personalizada de escenas
        if (escenaActual == 1)
            escenaActual = 2;

        currentSaveData.currentAct = escenaActual;
        WriteSave();
    }

    private void WriteSave()
    {
        string jsonSave = JsonUtility.ToJson(currentSaveData, true);
        File.WriteAllText(filePath, jsonSave);
    }

    public void SaveOnLoadScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Home")
            return;

        SaveGame();
        Debug.Log("Escena guardada: " + currentSaveData.currentAct);
    }

    public void LoadData()
    {
        if (!File.Exists(filePath))
        {
            currentSaveData = new SaveData();
            return;
        }

        string jsonSave = File.ReadAllText(filePath);
        currentSaveData = JsonUtility.FromJson<SaveData>(jsonSave);

        if (currentSaveData == null)
            currentSaveData = new SaveData();
    }

    public void LoadSave()
    {
        LoadData();
        SceneManager.LoadScene(currentSaveData.currentAct);
        Debug.Log("Se cargaron los datos y se cambió de escena.");
    }

    public int GetSavedAct()
    {
        return currentSaveData.currentAct; // Retorna directo de memoria para evitar lectura constante de disco
    }

    public void ResetProgress(int initialSceneIndex = 2)
    {
        currentSaveData = new SaveData();
        currentSaveData.currentAct = initialSceneIndex;

        WriteSave();

        Debug.Log("Progreso reseteado a la escena: " + initialSceneIndex);

        if (UIConitnueHandler.Instance != null)
            UIConitnueHandler.Instance.UpdateText();
    }
}