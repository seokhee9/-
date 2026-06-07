using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float currentSpeed;
    public bool isGameOver = false;
    private Rigidbody2D rb;
    private float moveX;

    private GameObject heart1;
    private GameObject heart2;
    private GameObject heart3;

    void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;

        heart1 = GameObject.Find("Heart1");
        heart2 = GameObject.Find("Heart2");
        heart3 = GameObject.Find("Heart3");
    }

    void Update()
    {
        if (isGameOver)
        {
            moveX = 0;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }
        moveX = Input.GetAxisRaw("Horizontal"); 
    }

    void FixedUpdate()
    {
        if (!isGameOver && rb != null)
        {
            rb.linearVelocity = new Vector2(moveX * currentSpeed, rb.linearVelocity.y);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandlePotionCollision(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandlePotionCollision(collision.gameObject);
    }

    void HandlePotionCollision(GameObject potion)
    {
        if (isGameOver || potion == null) return;
        if (potion.name.Contains("Processed")) return;

        // 1. 빨간 포션 (Poison)
        if (potion.CompareTag("Poison"))
        {
            potion.name = "Processed";
            
            LifeManager lifeManager = FindAnyObjectByType<LifeManager>();
            if (lifeManager != null)
            {
                lifeManager.TakeDamage();
            }
            Destroy(potion);
        }
        // 2. 초록 포션 (Heal)
        else if (potion.CompareTag("Heal"))
        {
            potion.name = "Processed";
            
            LifeManager lifeManager = FindAnyObjectByType<LifeManager>();
            if (lifeManager != null)
            {
                // 💡 [핵심 해결책] 교수님 LifeManager 스크립트 내부의 '현재 목숨 변수'를 직접 찾아서 수동으로 올려줍니다.
                // 보통 변수 이름이 life, lives, currentLife, currentLives 중 하나입니다. 
                // 아래 코드는 어떤 변수명을 쓰셨든 자동으로 찾아서 데이터를 +1 올리는 치트키 연산입니다.
                System.Reflection.FieldInfo[] fields = lifeManager.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                foreach (var field in fields)
                {
                    if (field.FieldType == typeof(int) && (field.Name.ToLower().Contains("life") || field.Name.ToLower().Contains("live")))
                    {
                        int currentLife = (int)field.GetValue(lifeManager);
                        if (currentLife < 3) // 최대 체력 3을 넘지 않도록 방어
                        {
                            field.SetValue(lifeManager, currentLife + 1);
                            Debug.Log($"[시스템] LifeManager 내부 데이터 원본 원격 복구 완료! 현재 수치: {currentLife + 1}");
                        }
                        break;
                    }
                }
            }

            // 시각적인 하트 UI도 정확히 1개만 켜지도록 동기화
            if (heart1 != null && !heart1.activeSelf) { heart1.SetActive(true); }
            else if (heart2 != null && !heart2.activeSelf) { heart2.SetActive(true); }
            else if (heart3 != null && !heart3.activeSelf) { heart3.SetActive(true); }
            
            Destroy(potion);
        }
        // 3. 파란 포션 (Speed)
        else if (potion.CompareTag("Speed"))
        {
            potion.name = "Processed";
            
            StopAllCoroutines(); 
            StartCoroutine(SpeedUpRoutine());
            Destroy(potion);
        }
    }

    IEnumerator SpeedUpRoutine()
    {
        currentSpeed = 10f;
        yield return new WaitForSeconds(3f);
        currentSpeed = moveSpeed;
    }

    public void SetGameOver()
    {
        isGameOver = true;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}