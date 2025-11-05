using System.Data;
using UnityEngine;
using UnityEngine.UI;
public class SetDifficulty : MonoBehaviour
{

    public Button button;
    public GameManager gameManager;
    public int difficulty;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void SetDifficult()
    {
        gameManager.StartGame(difficulty);
    }
    void Start()
    {
        button = GetComponent<Button>();
        gameManager = GameObject.Find("gameManager").GetComponent<GameManager>();
        button.onClick.AddListener(SetDifficult);
        
    }

    // Update is called once per frame
    void Update()
    {

    }


}
