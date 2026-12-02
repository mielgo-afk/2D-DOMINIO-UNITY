using UnityEngine;

public class AttackProjectile : MonoBehaviour
{
    [SerializeField]
    private float speed;

    [SerializeField]
    private float damage;

    [SerializeField]
    private float lifeTime;

    [SerializeField]
    private LookDirection movingDirection;


    public void InitProjectile(LookDirection movingDirection)
    {
        this.movingDirection = movingDirection;
    }


    private void Update()
    {
        if (movingDirection == LookDirection.Left)
        {
            transform.position -= Vector3.left * speed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {   
            EnemyController component = collision.GetComponentInParent<EnemyController>();
            if (component != null)
            { 
                component.ReduceHealth(damage);
                Destroy(gameObject);
            }

            
        }
    }
}
