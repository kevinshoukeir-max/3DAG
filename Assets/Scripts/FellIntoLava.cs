using UnityEngine;
using UnityEngine.SceneManagement;
public class FellIntoLava : MonoBehaviour
{
    [SerializeField] private string gameOver = "GameOver";
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(gameOver);
        }
    }
}
