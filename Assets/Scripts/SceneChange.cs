using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public string nextSceneName;
    public bool resetScoreOnStart;
    AudioSource audioSource;    

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Submit"))
        {
            if (resetScoreOnStart && GameManager.Instance != null)
            {
                GameManager.Instance.ResetScore();
            }

            SceneManager.LoadScene(nextSceneName);
            audioSource.Play();
        }
    }
}
