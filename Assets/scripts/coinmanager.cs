
using UnityEngine;

public class coinmanager : MonoBehaviour
{
    public int count = 0;

    public int totalCoins = 5;
    public bool gameWon = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        

        if (count >= totalCoins)
        {
            gameWon = true;
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 35;
        style.normal.textColor = Color.black;

        GUI.Label(
            new Rect(20, 20, 300, 40),
            "Coins: " + count + "/" + totalCoins,
            style
        );

        if (gameWon)
        {
            GUI.Label(
                new Rect(20, 65, 300, 40),
                "YOU WIN!",
                style
            );
        }
    }
}
