using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    [SerializeField] MonsterData data;
    
    float MaxHp = 20;
    float CurHP;
    float MaxMp = 15;
    float CurMp;
    float nomalAttackPower = 1;
    [SerializeField] Image HpBar;

    private void Start()
    {
        CurHP = MaxHp;
    }

    private void Update()
    {
        HpBar.fillAmount = GetHpPercentage();
    }


    bool dmgCoroutineRunning = false;

       

    void TakeDamageCoroutine_Player()
    {
        if (dmgCoroutineRunning) return;

        dmgCoroutineRunning = true;

        StartCoroutine(TakeDamage_Player());
    }

    IEnumerator TakeDamage_Player()
    {
        while (GameManager.Instance.isFight == true)
        {
            yield return new WaitForSeconds(2f);

            CurHP -= data.attack;
           
            if( CurHP <= 0 )
            {
                CurHP = 0;
                Debug.Log($"{CurHP}");
                GameManager.Instance.playerIsDie = true;
                Debug.Log($"GameManager.Instance.playerIsDie=={GameManager.Instance.playerIsDie}");
                yield break;
            }
        }
        dmgCoroutineRunning = false;
    }

    float GetHpPercentage()
    {
        return (CurHP / MaxHp);
    }

    private void OnEnable()
    {
        GameManager.Instance.OnFightStart += TakeDamageCoroutine_Player;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnFightStart -= TakeDamageCoroutine_Player;
    }
}