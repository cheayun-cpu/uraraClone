using UnityEngine;

public class MoveMonster : MonoBehaviour
{
    private MapManager mapManager;

    private void Start()
    {
         mapManager = FindAnyObjectByType<MapManager>();
    }

    private void Update()
    {
        transform.Translate(Vector3.back * mapManager.moveSpeed * Time.deltaTime);
    }
}
