using UnityEngine;
using System.Collections.Generic;

public class CloneMachine : MonoBehaviour
{
    public GameObject myPrefab;
    public Vector3 spawnPosition;

    private List<GameObject> clones = new List<GameObject>();

    public float spacing = 2f;

    void Update()
    {

        if (Input.GetKeyUp(KeyCode.Space))
        {
            SpawnClones();
        }


        if (Input.GetKeyDown(KeyCode.T))
        {
            foreach (GameObject clone in clones)
            {
                clone.SetActive(false);
            }
        }


        if (Input.GetKeyDown(KeyCode.D))
        {
            foreach (GameObject clone in clones)
            {
                Destroy(clone.GetComponent<CloneLife>());
            }
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            foreach (GameObject clone in clones)
            {
                clone.SetActive(true);
            }
        }
    }

    void SpawnClones()
    {
        if (clones.Count > 0) return;

        int total = 6;
        int columns = 2;

        for (int i = 0; i < total; i++)
        {
            int row = i / columns;
            int col = i % columns;

            Vector3 position = spawnPosition + new Vector3(col * spacing, 0, row * spacing);

            GameObject clone = Instantiate(myPrefab, position, Quaternion.identity);
            clones.Add(clone);
        }
    }


    public void DestroyClones()
    {
        foreach (GameObject clone in clones)
        {
            Destroy(clone);
        }

        clones.Clear();
    }
}