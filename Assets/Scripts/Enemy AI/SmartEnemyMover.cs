using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmartEnemyMover : MonoBehaviour, IDebuffable
{
    [SerializeField] Animator enemyAnimator;
    [SerializeField] EnemyData enemyData;

    private List<GridManager.Node> path;
    private float currentSpeed;
    private Coroutine debuffCoroutine;

    private void OnEnable()
    {
        currentSpeed = enemyData.moveSpeed;
        StartCoroutine(Initialize());
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsWalking", true);
            enemyAnimator.SetBool("IsAttacking", false);
        }

        transform.rotation = Quaternion.identity;
    }

    IEnumerator Initialize()
    {
        yield return new WaitUntil(() =>
            FindObjectOfType<GridManager>() != null &&
            GameObject.FindGameObjectWithTag("Base") != null
        );

        GridManager grid = FindObjectOfType<GridManager>();
        Transform baseTarget = GameObject.FindGameObjectWithTag("Base").transform;

        path = AStarPathfinder.FindPath(grid, transform.position, baseTarget.position);

        if (path == null || path.Count == 0)
        {
            Debug.LogWarning("Path not found!");
            yield break;
        }

        StartCoroutine(FollowPath());
    }

    IEnumerator FollowPath()
    {
        foreach (var node in path)
        {
            Vector3 startPoint = transform.position;
            Vector3 endPoint = node.worldPos;
            float travelPercent = 0f;

            if (enemyAnimator != null)
            {
                enemyAnimator.SetBool("IsWalking", true);
            }

            transform.LookAt(endPoint);
            transform.Rotate(0, 180, 0); // Adjust facing if needed

            while (travelPercent < 1f)
            {
                travelPercent += Time.deltaTime * currentSpeed;
                transform.position = Vector3.Lerp(startPoint, endPoint, travelPercent);
                yield return null;
            }
        }

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsWalking", false);
            enemyAnimator.SetBool("IsAttacking", true);
        }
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
        currentSpeed = enemyData.moveSpeed;
    }
}
