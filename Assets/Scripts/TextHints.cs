using UnityEngine;
using UnityEngine.UI;
public class TextHints : MonoBehaviour
{
    public static string message;

    static TextHints textHint;

    public static bool textOn = false;

    private float timer = 0.0f;

    [SerializeField] float textOnTime = 5.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textHint = GetComponent<UnityEngine.UI.Text>();

        timer = 0.0f;

        textOn = false;

        textHint.textOn = "";
    }

    // Update is called once per frame
    void Update()
    {
        if (textOn)
        {
            textHint.enabled = true;

            textHint.text = message;

            timer += Time.deltaTime;
        }
        if (timer >= textOnTime)
        {
            textHint.enabled = false;
            
            timer = 0.0f;
            
            textOn = false;
        }
    }
}
