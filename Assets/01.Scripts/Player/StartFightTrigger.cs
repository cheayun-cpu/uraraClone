using UnityEngine;

public class StartFightTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Monster"))
        {
            GameManager.Instance.isFight = true;
        }
    }
}
