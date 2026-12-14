
using UnityEngine;

[System.Serializable]
public class GameData
{
    public string gameType;
    public float jumpPower;
    public int coinCount;
    public string winCondition;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextAsset gameJson;
    public GameObject coinPrefab;
    public PlayerController player;

    private int totalCoins;
    private int collectedCoins;
    private float jumpPower;
    private bool validGame;
    private string message = "";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (gameJson == null ||
            coinPrefab == null ||
            player == null)
        {
            Reject("Missing Inspector settings");
            return;
        }

        GameData data;

        try
        {
            data = JsonUtility.FromJson<GameData>(
                gameJson.text);
        }
        catch
        {
            Reject("Invalid JSON format");
            return;
        }

        if (data == null ||
            data.coinCount < 1 ||
            data.coinCount > 10 ||
            data.jumpPower < 1 ||
            data.jumpPower > 15 ||
            data.gameType != "platformer" ||
            data.winCondition != "collect_all_coins")
        {
            Reject("VALIDATION ERROR");
            return;
        }

        totalCoins = data.coinCount;
        jumpPower = data.jumpPower;
        player.jumpPower = jumpPower;
        validGame = true;

        Vector3[] positions =
        {
            new Vector3(-2f, -0.5f, 0),
            new Vector3(3f, 1f, 0),
            new Vector3(6f, -1.9f, 0),
            new Vector3(-5f, -1.9f, 0),
            new Vector3(0f, -1.9f, 0),
            new Vector3(-3f, -0.5f, 0),
            new Vector3(2f, 1f, 0),
            new Vector3(7f, -1.9f, 0),
            new Vector3(4f, 1f, 0),
            new Vector3(1f, -1.9f, 0)
        };

        for (int i = 0; i < totalCoins; i++)
        {
            Instantiate(coinPrefab,
                positions[i],
                Quaternion.identity);
        }

        Debug.Log("Validation PASS");
        Debug.Log("Coin Count: " + totalCoins);
        Debug.Log("Jump Power: " + jumpPower);
    }

    void Reject(string error)
    {
        validGame = false;
        message = error;

        if (player != null)
            player.enabled = false;

        Debug.LogError(error);
    }

    public void CollectCoin()
    {
        if (!validGame)
            return;

        collectedCoins++;

        if (collectedCoins >= totalCoins)
        {
            message = "GAME CLEAR!";
            Debug.Log(message);
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 26;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 400, 40),
            "Coins: " + collectedCoins + " / "
            + totalCoins, style);

        GUI.Label(new Rect(20, 60, 400, 40),
            "Jump Power: " + jumpPower, style);

        style.fontSize = 36;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor =
            validGame ? Color.yellow : Color.red;

        GUI.Label(new Rect(0, Screen.height / 2 - 50,
            Screen.width, 100), message, style);
    }
}
