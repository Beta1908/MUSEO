using UnityEngine;

public class CloneLife : MonoBehaviour
{
    public int life = 100;

    void Start()
    {
        Debug.Log(gameObject.name + " tiene vida: " + life);
    }
}