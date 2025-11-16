using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Charater Speed")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 360f;
    AudioSource audioSource;

    CharacterController charCtrl;
    Animator animator;

    public string nextSceneName;

    void Start()
    {
        charCtrl = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Vector3 dir = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        if (dir.sqrMagnitude > 0.01f)
        {
            Vector3 forward = Vector3.Slerp
                (transform.forward, dir, rotationSpeed * Time.deltaTime / Vector3.Angle(transform.forward, dir));
            transform.LookAt(transform.position + forward);
        }
        charCtrl.Move(dir * moveSpeed * Time.deltaTime);
        animator.SetFloat("Speed", charCtrl.velocity.magnitude);

        if (GameObject.FindGameObjectsWithTag("Dot").Length < 1 && !string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Dot":
                if(GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(100);
                }
                audioSource.Play(); 
                Destroy(other.gameObject);
                break;

            case "Enemy":
                SceneManager.LoadScene("GameOverScene");
                break;
        }
    }
}