using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;

    private int currentWaypointIndex = 0;
    // Порог достижения точки (квадрат расстояния 0.05 * 0.05 = 0.0025f)
    private const float ReachThresholdSqr = 0.0025f;

    void Update()
    {
        // Проверяем, что массив не пуст и мы не вышли за его пределы
        if (waypoints == null || waypoints.Length == 0 || currentWaypointIndex >= waypoints.Length)
            return;

        Transform targetWaypoint = waypoints[currentWaypointIndex];

        // Защита от пустого слота в инспекторе
        if (targetWaypoint == null)
        {
            Debug.LogWarning($"Waypoint под индексом {currentWaypointIndex} не назначен на объекте {gameObject.name}!", this);
            currentWaypointIndex++;
            return;
        }

        // Двигаем врага к следующей точке
        transform.position = Vector3.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);

        // Быстрая проверка достижения точки без квадратного корня и риска "проскочить"
        Vector3 offset = targetWaypoint.position - transform.position;
        if (offset.sqrMagnitude <= ReachThresholdSqr)
        {
            // Точно ставим в координаты точки, чтобы не накапливалась погрешность
            transform.position = targetWaypoint.position;
            currentWaypointIndex++;

            // Проверяем, достиг ли враг конца маршрута
            if (currentWaypointIndex >= waypoints.Length)
            {
                ReachEnd();
            }
        }
    }

    private void ReachEnd()
    {
        // Здесь можно добавить урон базе, например:
        // BaseHealth.Instance.TakeDamage(1);
        Destroy(gameObject);
    }
}
