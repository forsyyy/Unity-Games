using UnityEngine;
using UnityEngine.SceneManagement;

public partial class GameManager : MonoBehaviour
{
    public AudioClip pickup, hit, victory;
    public int health = 3;
    public int count;
    int total;
    string menu;
    public bool Playing => menu == null;
    AudioSource music;

    const string Home = "Меню";
    static bool showHome = true;

    int Level => SceneManager.GetActiveScene().buildIndex + 1;
    bool NextLevel => count == total && health > 0 && Level < SceneManager.sceneCountInBuildSettings;

    void Start()
    {
        total = FindObjectsByType<Battery>(FindObjectsSortMode.None).Length;
        music = GetComponent<AudioSource>();
        Application.targetFrameRate = 60;
        if (showHome) SetMenu(Home);
        showHome = true;
    }

    public void Collect()
    {
        if (!Playing) return;
        count++;
        if (count == total) SetMenu("Місто заряджено!");
        music.PlayOneShot(Playing ? pickup : victory);
    }

    public void Damage()
    {
        if (!Playing) return;
        if (--health == 0) SetMenu("Гру завершено");
        music.PlayOneShot(hit);
    }

    public void SetMenu(string title)
    {
        menu = title;
        Time.timeScale = Playing ? 1 : 0;
        if (Playing) music.UnPause();
        else music.Pause();
    }

    public void Restart(bool home = false, bool advance = false)
    {
        showHome = home;
        Time.timeScale = 1;
        SceneManager.LoadScene(home ? 0 : advance ? Level % SceneManager.sceneCountInBuildSettings : Level - 1);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && !Playing) { Primary(); return; }
        if (menu == Home) return;
        if (Input.GetKeyDown(KeyCode.R)) { Restart(); return; }
        if (Input.GetKeyDown(KeyCode.Escape) && (Playing || menu == "Пауза"))
            SetMenu(Playing ? "Пауза" : null);
    }

}
