using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;

namespace StateMachine
{
    public class EnemyMoveState : State
    {
        private NavMeshAgent navMeshAgent;
        private EnemyRoomIdentifier roomIdentifier;
        private System.Random random;
        private bool hasPath;

        public EnemyMoveState(Blackboard pBlackboard, NavMeshAgent pNavMeshAgent = null, EnemyRoomIdentifier pRoomIdentifier = null, int seed = 0)
        {
            blackBoard = pBlackboard;
            if (pNavMeshAgent != null)
            {
                navMeshAgent = pNavMeshAgent;
            }
            else
            {
                navMeshAgent = GetComponent<NavMeshAgent>();
            }
            if (pRoomIdentifier != null)
            {
                roomIdentifier = pRoomIdentifier;
            }
            else
            {
                roomIdentifier = GetComponent<EnemyRoomIdentifier>();
            }
            random = new System.Random(seed);
        }

        private void Start()
        {
            random = new System.Random(0);
        }

        public override void Enter()
        {
            base.Enter();
            navMeshAgent.enabled = true;
            navMeshAgent.speed = blackBoard.moveSpeed;
        }

        public override void Exit()
        {
            base.Exit();
            navMeshAgent.enabled = false;
        }

        public override IEnumerator Step()
        {
            float randomFollowPlayer = (float)random.NextDouble();
            Vector3 direction = (blackBoard.playerMovement.gameObject.transform.position - transform.position);
            if (direction.magnitude > blackBoard.minimumDistanceToMove)
            {
                if (randomFollowPlayer < blackBoard.randomMoveChance)
                {
                    if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.z))
                    {
                        if (direction.x > 0)
                        {
                            direction = Vector3.right;
                        }
                        else
                        {
                            direction = -Vector3.right;
                        }
                    }
                    else
                    {
                        if (direction.z > 0)
                        {
                            direction = Vector3.forward;
                        }
                        else
                        {
                            direction = -Vector3.forward;
                        }
                    }
                }
                else
                {
                    float randomDirection = (float)random.NextDouble();
                    if (randomDirection <= 0.25f)
                    {
                        direction = Vector3.forward;
                    }
                    else if (randomDirection <= 0.50f)
                    {
                        direction = -Vector3.forward;
                    }
                    else if (randomDirection <= 0.75f)
                    {
                        direction = Vector3.right;
                    }
                    else
                    {
                        direction = -Vector3.right;
                    }
                }
                direction += transform.position;
                direction = new Vector3(Mathf.Round(direction.x), Mathf.Round(direction.y), Mathf.Round(direction.z));
                navMeshAgent.SetDestination(direction);
                hasPath = true;
                while (hasPath)
                {
                    yield return new WaitForSeconds(0.25f);
                    hasPath |= navMeshAgent.hasPath;
                    if (!hasPath)
                    {
                        continue;
                    }
                    if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance + blackBoard.pathEndTreshold)
                    {
                        hasPath = false;
                    }
                }
            }
            yield return base.Step();
        }
    }
}
