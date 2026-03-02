using UnityEngine;

public class ResetButton : MonoBehaviour, IKeypadManager
{
    public GameTimer gameTimer;

    public void OnKeyPressed()
    {
        gameTimer.ResetGame();
        
    }
}