using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBehaviour : MonoBehaviour
{
    public Sprite Six;
    public Sprite Five;
    public Sprite Four;
    public Sprite Three;
    public Sprite Two;
    public Sprite One;
    public Sprite Zero;

    public Image HealthImage;

    private SaveController SaveController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SaveController = FindFirstObjectByType<SaveController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            PlayerTakeDmg(1);
            Debug.Log(GameManager.gameManager._playerHealth.Health);
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            PlayerHeal(1);
            Debug.Log(GameManager.gameManager._playerHealth.Health);
        }


        HealthImageUpdate();

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "M_Hurtbox")
        {
            PlayerTakeDmg(1);
            Debug.Log(GameManager.gameManager._playerHealth.Health);
        }
    }

    private void HealthImageUpdate()
    {
        if (GameManager.gameManager._playerHealth.Health == 6)
        {
            HealthImage.sprite = Six;
        }
        if (GameManager.gameManager._playerHealth.Health == 5)
        {
            HealthImage.sprite = Five;
        }
        if (GameManager.gameManager._playerHealth.Health == 4)
        {
            HealthImage.sprite = Four;
        }
        if (GameManager.gameManager._playerHealth.Health == 3)
        {
            HealthImage.sprite= Three;
        }
        if (GameManager.gameManager._playerHealth.Health == 2)
        {
            HealthImage.sprite = Two;
        }
        if (GameManager.gameManager._playerHealth.Health == 1)
        {
            HealthImage.sprite = One;
        }
        if (GameManager.gameManager._playerHealth.Health == 0)
        {
            HealthImage.sprite = Zero;
            SaveController.LoadGame();
        }
    }

    private void PlayerTakeDmg(int dmg)
    {
        GameManager.gameManager._playerHealth.DmgUnit(dmg);
        Debug.Log(GameManager.gameManager._playerHealth.Health);
    }

    private void PlayerHeal(int healing)
    {
        GameManager.gameManager._playerHealth.HealUnit(healing);
    }

    
}
