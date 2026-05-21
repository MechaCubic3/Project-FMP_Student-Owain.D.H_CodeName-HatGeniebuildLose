using UnityEngine;

public class GameManager : MonoBehaviour
{
    

    public static GameManager gameManager {  get; private set; }

    public PlayerHealth _playerHealth = new PlayerHealth(6, 6);

    void Awake()
    {
        if (gameManager != null && gameManager != this)
        {
            Destroy(this);
        }
        else
        {
            gameManager = this;
        }
    }


}
