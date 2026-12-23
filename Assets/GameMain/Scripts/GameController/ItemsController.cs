using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ItemsController : MonoBehaviour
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
    public bool isItemsToturial;
    public bool isCollectItems;
    public void Awake()
    {
        maxTimeDelay = Random.Range(0.3f, 0.9f);
        minTimeDelay = Random.Range(0.1f, 0.3f);
        if (isItemsToturial || isCollectItems)
        {
            speed = Random.Range(9, 15);
        }
        else
        {
            speed = Random.Range(LevelManager.instance.currentDataLevel.speedItems.minSpeed, LevelManager.instance.currentDataLevel.speedItems.maxSpeed);
        }
     
        
                     
    }

    public void OnEnable()
    {
        animPlayer = this.gameObject.GetComponent<Animator>();
        navMeshAgent = this.gameObject.GetComponent<NavMeshAgent>();
        // StartMove();
    }

    public void Start()
    {
        animPlayer = this.gameObject.GetComponent<Animator>();
        navMeshAgent = this.gameObject.GetComponent<NavMeshAgent>();
        StartMove();
    }

    public void StartMove()
    {        
        isMoving = true;
        navMeshAgent.speed = speed;
        navMeshAgent.isStopped = false;
        ChangePosHide(true);

    }

    public void DisEnableNavemesh()
    {
        navMeshAgent.enabled = false;
    }

    public void EnableNavemesh()
    {
        navMeshAgent.enabled = true;
    }

    public void StopMove()
    {
        isMoving = false;
        navMeshAgent.isStopped = true;
        animPlayer.SetBool("Walk", false);
        StopDelayNextPointPublic();
    }

    public void StopTouchCatch()
    {
        isMoving = false;
        navMeshAgent.isStopped = true;
        animPlayer.SetTrigger("Hit");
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
        _currentPosMove = RandomPointOnMesh.Instance.GetRandomPosition();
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

    public void RestartMove()
    {
        if(this.gameObject.GetComponent<ItemId>().isInTileBar == false)
        {
            isMoving = true;
            navMeshAgent.speed = speed;
            navMeshAgent.isStopped = false;
            ChangePosHide(true);
        }
    }

    public void SetFreeze()
    {
        StopMove();
        StartCoroutine(IEWaitTimeFreeze());
    }

    private IEnumerator IEWaitTimeFreeze()
    {
        yield return new WaitForSeconds(15f);
        SupportButtonsManager.instance.ResetStopItemsVfx();
        RestartMove();
    }


}
