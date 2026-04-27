using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Forces : MonoBehaviour
{
    public float forceAmount = 1000f;
    public float torqueAmount = 50f;

    public ForceMode forceMode = ForceMode.Force;

    Vector3 fDirection = new Vector3(1, 0, 0);

    Rigidbody rb;
    bool torqueZone = false;

    PauseSphere pauseScript;
    AudioSource audioSource;

    public TMP_Text forceModeText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        pauseScript = GetComponent<PauseSphere>();

        if (forceModeText != null)
        {
            forceModeText.text = "ForceMode: " + forceMode.ToString();
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            if (!torqueZone)
            {
                rb.AddForce(fDirection * forceAmount, forceMode);
            }
            else
            {
                rb.AddTorque(Vector3.up * torqueAmount);
            }

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }

            Debug.Log("La velocidad de la esfera es: " + rb.linearVelocity);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("StopZone"))
        {
            StartCoroutine(pauseScript.PauseElement(0f));
        }
    }
}