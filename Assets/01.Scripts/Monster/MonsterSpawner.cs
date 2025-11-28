using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [SerializeField] GameObject monterPrefab;
    Vector3 spawnPos = new Vector3(0f, 1.5f, 40f);
    GameObject instantiateObj;

    private void Start()
    {
        InstantiatePrefab();
    }

    private void Update()
    {
        if(GameManager.Instance.monsterIsDie==true)
        {
            MonsterRespawn();
        }
    }

    void InstantiatePrefab()
    {
        instantiateObj=Instantiate(monterPrefab, spawnPos, Quaternion.identity);
        instantiateObj.SetActive(true);
    }

    void MonsterRespawn()
    {
        instantiateObj.transform.position = spawnPos;
    }
}
