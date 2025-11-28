using System.Collections.Generic;
using UnityEngine;

public class MapManager: MonoBehaviour
{
    [SerializeField] GameObject groundPrefab;
    [SerializeField] int startObjectCount = 10;// 초기 생성할 오브젝트 개수
    float spacing = 20f;  // Z 간격
    public float moveSpeed = 8f; // 이동 속도
    float screenOutPosZ = -20f;//위치초기화기준점
    float lastObjectPosZ=100;

    List<GameObject> objects = new List<GameObject>();

    private void Start()
    {
        CreateLineObjects();
    }

    private void Update()
    {
        MoveObjects();
        RecycleObjects();
    }

    // 20 간격으로 줄 세우기
    void CreateLineObjects()
    {
        float spawnPosZ = 0f;

        for (int i = 0; i < startObjectCount; i++)
        {
            GameObject obj = Instantiate(groundPrefab);
            obj.transform.position = new Vector3(0, 0, spawnPosZ);
            obj.SetActive(true);

            objects.Add(obj);
            spawnPosZ += spacing;//spacing간격을 두고 스폰하기
        }
    }

    // Z축 -방향으로 이동
    void MoveObjects()
    {
        foreach (GameObject obj in objects)
        {
            obj.transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);
        }
    }

    // 화면 아래로 사라지면 다시 뒤로 보내기
    void RecycleObjects()
    {
        foreach (GameObject anyObject in objects)
        {
            if (anyObject.transform.position.z < screenOutPosZ)
            {
                Vector3 pos = anyObject.transform.position;
                pos.z = lastObjectPosZ;
                anyObject.transform.position = pos;
            }
        }
    }

    private void OnEnable()
    {
        GameManager.Instance.OnFightStart += StatFightMap;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnFightStart -= StatFightMap;
    }

    void StatFightMap()
    {
        moveSpeed = 0f;
    }
}
