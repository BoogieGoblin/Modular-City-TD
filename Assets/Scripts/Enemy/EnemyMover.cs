using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyMover : MonoBehaviour, IMovable, IDebuffable
{
    [SerializeField] EnemyData enemyData;
    [SerializeField] List<Waypoint> path = new List<Waypoint>();
    [SerializeField] Animator enemyAnimator;


    Enemy enemy;
    float currentSpeed;
    Coroutine debuffCoroutine;

    void OnEnable()
    {
        FindPath();
        ReturnToStart();
        Move();

        currentSpeed = enemyData.moveSpeed; // Initialize runtime speed per instance
    }

    private void Start()
    {
        enemy = GetComponent<Enemy>();
    }

    void FindPath()
    {
        path.Clear();
        GameObject parent = GameObject.FindGameObjectWithTag("Path");

        foreach (Transform child in parent.transform)
        {
            Waypoint waypoint = child.GetComponent<Waypoint>();
            if (waypoint != null)
            {
                path.Add(waypoint);
            }
        }
    }

    void ReturnToStart()
    {
        transform.position = path[0].transform.position;
    }

    public void Move()
    {
        StartCoroutine(FollowPath());
    }

    IEnumerator FollowPath()
    {
        foreach (Waypoint waypoint in path)
        {
            Vector3 startPoint = transform.position;
            Vector3 endPoint = waypoint.transform.position;
            float travelPercent = 0f;

            transform.LookAt(endPoint);
            transform.Rotate(0, 180, 0);

            while (travelPercent < 1f)
            {
                travelPercent += Time.deltaTime * currentSpeed;
                transform.position = Vector3.Lerp(startPoint, endPoint, travelPercent);
                yield return new WaitForEndOfFrame();
            }
        }

        enemyAnimator.SetBool("IsWalking", false);
        enemyAnimator.SetBool("IsAttacking", true);
    }

    public void ApplyDebuff(float slowAmount, float duration)
    {
        if (debuffCoroutine != null)
        {
            StopCoroutine(debuffCoroutine);
        }

        debuffCoroutine = StartCoroutine(SlowEnemyCoroutine(slowAmount, duration));
    }

    IEnumerator SlowEnemyCoroutine(float amount, float duration)
    {
        currentSpeed = amount;

        yield return new WaitForSeconds(duration);

        currentSpeed = enemyData.moveSpeed; // Restore original from ScriptableObject
    }
}
