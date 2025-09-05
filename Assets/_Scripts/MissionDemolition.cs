using System.Collections;
using System.Collections.Generic;
using System.IO; // Required for file handling
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum GameMode {
    idle,
    playing,
    levelEnd
}

[System.Serializable]
public class GameData {
    public int bestShots;
}

public class MissionDemolition : MonoBehaviour {
    static private MissionDemolition S; // Singleton

    [Header("Inscribed")]
    public TMP_Text uitLevel; // The UIText_Level Text
    public TMP_Text uitShots; // The UIText_Shots Text
    public TMP_Text uitBestShots; // UI Text for Best Score
    public TMP_Text uitProjectileType; // UI Text for showing current projectile type
    public Vector3 castlePos; // Position for castles
    public GameObject[] castles; // Array of castles

    [Header("Dynamic")]
    public int level;
    public int levelMax;
    public int shotsTaken;
    public int bestShots = int.MaxValue; // Start with a high number
    public GameObject castle;
    public GameMode mode = GameMode.idle;
    public string showing = "Show Slingshot"; // FollowCam mode
    private string filePath;

    void Start() {
        S = this;
        level = 0;
        shotsTaken = 0;
        levelMax = castles.Length;

        filePath = Application.persistentDataPath + "/gameData.json";
        LoadBestScore(); // Load best score from file

        StartLevel();
    }

    void StartLevel() {
        // Destroy old castle if one exists
        if (castle != null) {
            Destroy(castle);
        }

        // Destroy old projectiles
        Projectile.DESTROY_PROJECTILES();

        // Instantiate the new castle
        castle = Instantiate<GameObject>(castles[level]);
        castle.transform.position = castlePos;

        // Reset the goal
        Goal.goalMet = false;

        UpdateGUI();
        mode = GameMode.playing;
    }

    void UpdateGUI() {
        uitLevel.text = "Level: " + (level + 1) + " of " + levelMax;
        uitShots.text = "Shots Taken: " + shotsTaken;
        uitBestShots.text = "Best Score: " + (bestShots == int.MaxValue ? "N/A" : bestShots.ToString());
    }

    public void SetProjectileTypeText(ProjectileType type) {
    if (uitProjectileType != null) {
        uitProjectileType.text = "Projectile Type: " + type.ToString();
    }
}

    void Update() {
        UpdateGUI();

        // Check for level completion
        if ((mode == GameMode.playing) && Goal.goalMet) {
            mode = GameMode.levelEnd;
            Invoke("NextLevel", 2f);
        }
    }

public void NextLevel() {
    // advance level index
    level++;

    // if we've gone past the last level…
    if (level >= levelMax) {
        // record best score
        CheckBestScore();

        // show the end‐of‐game screen
        GameManager.Instance.EndGame();

        // do not StartLevel() or wrap to 0
        return;
    }

    // otherwise start the next level as before
    StartLevel();
}

    public void ReplayLevel() {
        // Destroy current castle
        if (castle != null) {
            Destroy(castle);
        }

        // Destroy old projectiles
        Projectile.DESTROY_PROJECTILES();

        // Reset goal
        Goal.goalMet = false;

        // Reset shots taken
        shotsTaken = 0;

        // Restart current level
        StartLevel();
    }

    void CheckBestScore() {
        if (shotsTaken < bestShots) {
            bestShots = shotsTaken;
            SaveBestScore();
        }
    }

    void SaveBestScore() {
        GameData data = new GameData { bestShots = bestShots };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
        Debug.Log("Best score saved: " + bestShots);
    }

    void LoadBestScore() {
        if (File.Exists(filePath)) {
            string json = File.ReadAllText(filePath);
            GameData data = JsonUtility.FromJson<GameData>(json);
            bestShots = data.bestShots;
            Debug.Log("Best score loaded: " + bestShots);
        } else {
            bestShots = int.MaxValue;
        }
    }

    static public void SHOT_FIRED() {
        S.shotsTaken++;
    }

    static public GameObject GET_CASTLE() {
        return S.castle;
    }
}
