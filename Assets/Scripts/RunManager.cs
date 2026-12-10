using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class RunManager : MonoBehaviour
{
    public static RunManager Instance;
    private bool runStarted;

    private bool isNewRun;

    private void Awake()
    {
        if(Instance == null)
            Instance = this;

        DontDestroyOnLoad(this);
    }

    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame && !runStarted)
        {
            StartRun();
            runStarted = true;
        }
    }

    public void StartRun()
    {
        SceneManager.LoadScene("Run");
    }

    public void StartNewRun()
    {
        isNewRun = true;
        StartRun();
        runStarted = true;
    }

    public void EndRun(Player player)
    {
        player.SavePlayer();

        isNewRun = true;
        SceneManager.LoadScene("Lobby");
        runStarted = false;
    }

    public bool IsNewRun()
    {
        return isNewRun;
    }
}
