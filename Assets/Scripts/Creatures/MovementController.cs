using FoxAndChiks.Level.MovementZone;
using UnityEngine;
using UnityEngine.AI;

namespace FoxAndChiks.Creatures
{
    public class MovementController : MonoBehaviour
    {
        private Rigidbody2D rb;
        public bool IsFacingRight { get; private set; }

        [SerializeField]
        private Zone zone;
        private NavMeshAgent agent;
        private Transform transformToLookAt;
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (TryGetComponent<NavMeshAgent>(out agent))
            {
                agent.updateRotation = false;
                agent.updateUpAxis = false;
            }
        }
        private void Start()
        {
            InitZone();
        }
        private void Update()
        {
            if (transformToLookAt != null)
            {
                Vector2 dir = transformToLookAt.position - transform.position;
                CheckForFacing(dir);
            }
            else if (agent != null)
                CheckForFacing(agent.velocity);
        }
        #region NotNavMeshMovement
        // ��������� ��������� � ����������� �����������
        private void CheckForFacing(Vector2 velocity)
        {
            if (velocity == Vector2.zero)
                return;
            if (IsFacingRight && velocity.x < 0f)
            {
                Vector3 rotator = new Vector3(transform.rotation.x, 180f, transform.rotation.z);
                transform.rotation = Quaternion.Euler(rotator);
                IsFacingRight = false;
            }
            else if (!IsFacingRight && velocity.x > 0f)
            {
                Vector3 rotator = new Vector3(transform.rotation.x, 0f, transform.rotation.z);
                transform.rotation = Quaternion.Euler(rotator);
                IsFacingRight = true;
            }
        }
        public void SetTransformToLookAt(Transform target)
        {
            transformToLookAt = target;
        }
        public void StopMovement()
        {
            rb.linearVelocity = Vector2.zero;
        }
        public void SetRigidbodyVelocity(Vector2 velocty)
        {
            if (rb.linearVelocity == velocty)
                return;
            rb.linearVelocity = velocty;
            if (transformToLookAt == null)
                CheckForFacing(rb.linearVelocity);
        }
        public void AddRigidbodyForce(Vector2 force, ForceMode2D mode)
        {
            rb.AddForce(force, mode);
            CheckForFacing(rb.linearVelocity);
        }
        #endregion
        #region NavMeshMovement

        private void InitZone()
        {
            if (agent == null)
                return;
            if (zone != null)
                return;
            if (TryGetComponent<Creature>(out var creature))
                zone = ZoneManager.Instance.GetRandomZone(creature.GetType());
        }

        public void SetAgentSpeed(float speed)
        {
            if (agent == null)
                return;
            agent.speed = speed;
        }
        public Vector2 SetAgentDestination(Vector2 destination)
        {
            if (agent == null)
                return Vector2.zero;
            agent.SetDestination(destination);
            return agent.destination;
        }
        public void StopAgentMovement()
        {
            if (agent == null)
                return;
            agent.isStopped = true;
        }
        public void AllowAgentMovement()
        {
            if (agent == null)
                return;
            agent.isStopped = false;
        }
        public Vector2 GetRandomZonePosition()
        {
            if (zone == null)
                return transform.position;
            return zone.GetRandomPoint();
        }
        #endregion
    }
}