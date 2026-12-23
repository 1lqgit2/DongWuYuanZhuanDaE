using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MapCharacterController : MonoBehaviour
{
    [SerializeField] NavMeshAgent navMeshAgent;
    public float speed;
    public float maxTimeDelay;
    public float minTimeDelay;
    public float minDistanceChangePos;
    public Vector3 _currentPosMove;
    private Coroutine _threadDelayToNextMove = null;
    public bool isMoving;
    private Animator animPlayer;
    public GameObject[] pets;
    public bool isBoy;
    public void Awake()
    {
        gameObject.transform.position = RandomPointMap.Instance.GetRandomPosition();
       
    }
    public void OnEnable()
    {
        animPlayer = this.gameObject.GetComponent<Animator>();
        navMeshAgent = this.gameObject.GetComponent<NavMeshAgent>();

    }

    public void Start()
    {
        animPlayer = this.gameObject.GetComponent<Animator>();
        navMeshAgent = this.gameObject.GetComponent<NavMeshAgent>();
        StartMove();
        if (isBoy)
        {
            pets[Random.Range(0, 5)].SetActive(true);
        }
       
    }

    public void StartMove()
    {
        isMoving = true;
        navMeshAgent.speed = speed;
        navMeshAgent.isStopped = false;
        ChangePosHide(true);

    }

    public void StopMove()
    {
        isMoving = false;
        navMeshAgent.isStopped = true;
        animPlayer.SetBool("Walk", false);
        StopDelayNextPointPublic();
    }

    void Update()
    {
        if (isMoving)
        {
            CheckDistanceCurrentPosHide();
            FaceTarget();
        }

    }

    private void CheckDistanceCurrentPosHide()
    {
        if (Vector3.Distance(navMeshAgent.transform.position, _currentPosMove) <= minDistanceChangePos && isMoving)
        {
            ChangePosHide();
        }

    }

    /// <summary>
    /// Change Pos Move 
    /// </summary>
    /// <param name="isStart"></param>
    private void ChangePosHide(bool isStart = false)
    {
        if (!isStart)
        {
            isMoving = false;
            navMeshAgent.isStopped = true;
            animPlayer.SetBool("Walk", false);
            StopDelayNextPoint();
            return;
        }
        SetPosHide();
    }

    private void StopDelayNextPoint()
    {
        if (_threadDelayToNextMove != null)
        {
            animPlayer.SetBool("Walk", false);
            StopCoroutine(_threadDelayToNextMove);
        }
        _threadDelayToNextMove = StartCoroutine(IEDelayNextPoint());
    }

    public void StopDelayNextPointPublic()
    {
        if (_threadDelayToNextMove != null)
        {
            StopCoroutine(_threadDelayToNextMove);
        }
    }


    /// <summary>
    /// Set Pos Change
    /// </summary>
    private void SetPosHide()
    {
        _currentPosMove = RandomPointMap.Instance.GetRandomPosition();
        navMeshAgent.SetDestination(_currentPosMove);
        animPlayer.SetBool("Walk", true);
        isMoving = true;
        navMeshAgent.isStopped = false;
    }



    private IEnumerator IEDelayNextPoint()
    {
        yield return new WaitForSeconds(Random.Range(minTimeDelay, maxTimeDelay));
        ChangePosHide(true);
        isMoving = true;
        navMeshAgent.isStopped = false;
    }



    private void FaceTarget()
    {
        Vector3 turnTowardNavSteeringTarget = navMeshAgent.steeringTarget;
        Vector3 direction = (turnTowardNavSteeringTarget - navMeshAgent.transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        navMeshAgent.transform.rotation = Quaternion.Slerp(navMeshAgent.transform.rotation, lookRotation, Time.deltaTime * 5);
    }
}
