using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Характеристики")]
    public float range = 10f;           // Радиус атаки
    public float cooldown = 0.5f;       // Перезарядка 0.5 сек
    public int damage = 2;              // Урон: 2

    [Header("Ссылки")]
    public GameObject projectilePrefab; // Префаб снаряда
    public Transform firePoint;         // Точка вылета снаряда (пустышка на верхушке башни)

    private float fireTimer = 0f;

    void Update()
    {
        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            Transform nearestEnemy = FindNearestEnemy();
            if (nearestEnemy != null)
            {
                Shoot(nearestEnemy);
                fireTimer = cooldown; // Сброс таймера на 0.5 сек
            }
        }
    }

    Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float minDistance = range;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance <= minDistance)
            {
                minDistance = distance;
                nearest = enemy.transform;
            }
        }

        return nearest;
    }

    void Shoot(Transform target)
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        
        Projectile projectile = projObj.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Setup(target, damage);
        }
    }

    // Отрисовка радиуса атаки в окне Scene для удобства настройки
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
