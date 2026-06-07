using UnityEngine;

public class FireGenerator : MonoBehaviour
{
    public GameObject[] potionPrefabs;
    public float spawnInterval = 1.5f;
    public float fallSpeed = 5f;
    public float minX = -6f;
    public float maxX = 6f;

    // 💡 한 번에 동시에 떨어뜨릴 포션의 개수 (유니티 인스펙터에서 수정 가능)
    [Header("포션 동시 생성 개수")]
    public int spawnCountAtOnce = 3; 

    void Start()
    {
        InvokeRepeating("SpawnPotion", 1f, spawnInterval);
    }

    void SpawnPotion()
    {
        if (potionPrefabs == null || potionPrefabs.Length < 3) return;

        // 💡 지정한 개수(spawnCountAtOnce)만큼 반복문을 돌려 동시에 생성합니다.
        for (int i = 0; i < spawnCountAtOnce; i++)
        {
            // 각각 다른 무작위 X 위치를 잡아서 겹치지 않게 떨어뜨림
            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPosition = new Vector3(randomX, 6f, 0f); 

            int randomIndex = 0; 
            int chance = Random.Range(0, 100);

            // 빨간색 60%, 초록색 20%, 파란색 20% 확률 유지
            if (chance < 60)
            {
                randomIndex = 0; 
            }
            else if (chance < 80)
            {
                randomIndex = 1; 
            }
            else
            {
                randomIndex = 2; 
            }

            GameObject potion = Instantiate(potionPrefabs[randomIndex], spawnPosition, Quaternion.identity);
            
            SimplePotionMover mover = potion.AddComponent<SimplePotionMover>();
            mover.speed = fallSpeed;
        }
    }
}

public class SimplePotionMover : MonoBehaviour
{
    public float speed;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
}