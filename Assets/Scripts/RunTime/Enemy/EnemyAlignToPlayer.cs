using Damage;
using System.Collections;
using UnityEngine;

public class EnemyAlignToPlayer : MonoBehaviour
{
    private EnemyGridMovement enemyGridMovement;
    [SerializeField] private float rotationAngleTarget = 5f;
    [SerializeField] private float rotationSpeed = 180f;
    private void OnEnable()
    {
        enemyGridMovement = GetComponent<EnemyGridMovement>();
        enemyGridMovement.onNearPlayer.AddListener(Align);
    }

    private void OnDisable()
    {
        enemyGridMovement.onNearPlayer.RemoveListener(Align);
    }

    private void Align(PlayerGridMovement player)
    {
        Vector3 delta = player.gameObject.transform.position - transform.position;
        delta.y = 0;
        StartCoroutine(Animate(Quaternion.LookRotation(delta, Vector3.up)));
    }

    private IEnumerator Animate(Quaternion lookRotation)
    {
        float time = 0;
        while(Quaternion.Angle(transform.rotation, lookRotation) > rotationAngleTarget || time > 1.0f)
        {
            yield return new WaitForFixedUpdate();
            time += Time.fixedDeltaTime;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }
}
