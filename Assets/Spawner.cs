using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float interval = 1.5f;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, interval);
    }

    void Spawn()
    {
        float x = Random.Range(-7f, 7f);

        Instantiate(enemyPrefab,
            new Vector3(x, 6, 0),
            Quaternion.identity);
    }
}