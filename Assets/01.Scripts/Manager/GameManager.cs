using System;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : SingletonManager<GameManager>
{
    public bool isFight = false;
    public bool monsterIsDie=false;
    public bool playerIsDie=false;

    public event Action OnFightStart;
    public event Action OnFightEnd;
   


    private void Start()
    {
       
    }

    private void Update()
    {
        if (isFight)
        {
            OnFightStart?.Invoke();//전투시작 시 필요한 함수들 호출

            if(monsterIsDie)//몬스터 죽을 때
            {
                isFight = false;
                OnFightEnd?.Invoke();//전투종료 후 필요한 함수 호출
            }
            else if(playerIsDie)//플레이어가 죽을 때
            {
                GameOver();//게임오버
            }
        }
    }

    void GameOver()
    {
        UIManager.Instance.ShowGameOverUI();
    }
 
}

