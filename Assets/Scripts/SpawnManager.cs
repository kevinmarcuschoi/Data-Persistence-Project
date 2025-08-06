using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject normalPickup;
    private float xLimit = 7;
    private float zLimit = 7;
    private GameManager gm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gm = GameObject.Find("Game Manager").GetComponent<GameManager>();
        InvokeRepeating("GeneratePickup", 0.1f, 1.3f);
    }

    // Update is called once per frame
    void Update()
    {
        if (!gm.isGameActive)
        {
            CancelInvoke("GeneratePickup");
        }
    }

    private void GeneratePickup()
    {
        float randomX = Random.Range(-xLimit, xLimit);
        float randomZ = Random.Range(-zLimit, zLimit);
        Vector3 randomPos = new Vector3(randomX, 0, randomZ);

        Instantiate(normalPickup, randomPos, new Quaternion(0, 0, 0, 0));
    }
}
