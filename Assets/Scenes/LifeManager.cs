using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public GameObject gameOverText; // 유니티 Inspector에서 텍스트 오브젝트를 연결하기 위해 public으로 선언
    void Start()
    {
        gameOverText.SetActive(false);  // 게임 시작할 때 "Game Over" 텍스트 안 보이게 함
    }
    void GameOver()
    {
        Debug.Log("게임 오버!");
        Time.timeScale = 0f;  // 게임 정지
        gameOverText.SetActive(true);  // "Game Over" 텍스트 보여주기

    }
    public GameObject[] hearts; // 하트 이미지들 (3개 넣을 예정)
    public int life = 3;   // 시작 목숨 3개

    public void TakeDamage()
    {
        Debug.Log("TakeDamage 함수 호출됨! 현재 목숨: " + life);
        if (life > 0)
        {
            life--;
            hearts[life].SetActive(false); // 하트 하나 숨기기

            if (life <= 0)
            {
                GameOver();
            }
        }
    }







}
