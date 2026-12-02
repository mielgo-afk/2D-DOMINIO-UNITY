using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [SerializeField]
    float movemetSpeed = 5f;

    [SerializeField]
    private float damage = 20f;

    [SerializeField]
    Transform pointA;

    [SerializeField]
    Transform pointB;

    [SerializeField]
    Transform currentTarget;

    [SerializeField]
    float radioDistance;

    [SerializeField]
    float health = 5f;

    [SerializeField]
    SpriteRenderer enemySpriteRenderer;

    private void Start()
    {
        currentTarget = pointA;
        enemySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void ReduceHealth(float damageReceived)
    {
        health -= damageReceived;
        if (health < 0)
        {
            Destroy(gameObject);
        }
        else
        {
            enemySpriteRenderer.color = Color.red;
            StartCoroutine(ResetEnemyColor());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>().ReduceHealth(damage);
        }
    }
   

    private IEnumerator ResetEnemyColor()
    {
        yield return new WaitForSeconds(0.1f);
        enemySpriteRenderer.color = Color.white;
    }


    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, movemetSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget.position) < radioDistance)
        {
            if (currentTarget == pointA)
            {
                currentTarget = pointB;
            }
            else
            {
                currentTarget = pointA;
            }
        }
    }
}


