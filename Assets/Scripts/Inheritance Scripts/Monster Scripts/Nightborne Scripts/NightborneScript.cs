using UnityEngine;

public class NightborneScript : MonsterScript
{
    [SerializeField] private GameObject tempTeleportBlock;
    private Rigidbody2D nightborneRB;
    private NightborneStates nightborneState;

    private enum NightborneStates
    {
        Idle = 0,
        Run = 1,
        Attack = 2,
        Tookhit = 3,
        Death = 4
    }
    protected override void Start()
    {
        base.Start();

        nightborneRB = GetComponent<Rigidbody2D>();
        nightborneState = NightborneStates.Idle;
    }
    private void FixedUpdate()
    {
        if (!doAttack && !dead)
            NightborneMove();
    }
    void Update()
    {
        if (!attackMove && !dead)
            MonsterDetectAttack();

        DirectionSetting();
        SetState();
        StateEffects();
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    private void NightborneMove()
    {
        if (attackMove)
            MonsterAttackMove();
        else
            MonsterBaseMove();
    }

                                private const float smasherSpeed = 3.5f;
                                [SerializeField] private float timeToChangeMove = 1f;
                                private float timeTillMoveChange = 0f;
                                private int movePhase = 0;
    protected override void MonsterBaseMove()
    {
        timeTillMoveChange += Time.deltaTime;

        if (timeTillMoveChange >= timeToChangeMove)
        {
            if ((movePhase + 1) == 4)
                movePhase = 0;
            else
                movePhase++;

            timeTillMoveChange = 0f;
        }

        switch (movePhase)
        {
            case 0:
                nightborneRB.linearVelocityX = 0f;
                break;
            case 1:
                nightborneRB.linearVelocityX = -smasherSpeed;
                break;
            case 2:
                nightborneRB.linearVelocityX = 0f;
                break;
            case 3:
                nightborneRB.linearVelocityX = smasherSpeed;
                break;
        }
    }
                                
                                private const float horizontalOffset = 1f;
                                private float timeToTeleport = 2f;
                                private float timeTrackerForTeleport = 0f;
                                private bool doAttack = false;
                                private bool attackAnimationTrigger = false;

    protected override void MonsterAttackMove()
    {
        timeTrackerForTeleport += Time.deltaTime;

        if (timeTrackerForTeleport >= timeToTeleport)
        {
            transform.position = player.transform.position + (horizontalOffset * -Vector3.right);
            objectSR.flipX = false;

            doAttack = attackAnimationTrigger = true;
            timeTrackerForTeleport = 0f;
        }
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS
                                private const float verticalViewRange = 0.3f;
                                private const float horizontalViewRange = 3f;
                                private Vector3 heightOffset = new Vector3(0, 0.3f, 0);
                                private Vector2 rayDirection = new Vector2(0, 0);
                                private bool attackMove = false;
    protected override void MonsterDetectAttack()
    {
        for (float verticalComponenet = (-verticalViewRange); verticalComponenet <= verticalViewRange; verticalComponenet += (verticalViewRange))
        {
            rayDirection.x = (objectSR.flipX ? -1 : 1) * horizontalViewRange;
            rayDirection.y = verticalComponenet;

            Debug.DrawLine(transform.position - heightOffset, transform.position - heightOffset + (Vector3)rayDirection, Color.red);

            if (Physics2D.Raycast(transform.position - heightOffset, rayDirection, rayDirection.magnitude, playerLayer))
            {
                transform.position = tempTeleportBlock.transform.position + (Vector3.up * 2f);
                nightborneRB.gravityScale = 0f;
                nightborneRB.linearVelocityX = 0f;
                attackMove = true;
                break;
            }
        }
    }

    private void FinishedAttackOrTakingHit()
    {
        transform.position = tempTeleportBlock.transform.position + (Vector3.up * 2f);
        timeToTeleport = 7f * Random.Range(0.1f , 1f);

        nightborneRB.linearVelocityX = 0f;
        nightborneRB.gravityScale = 0f;
        
        attackMove = true;
        doAttack = attackAnimationTrigger = tookHit = false;
    }
    //--------------------------------------------------| ATTACKING FUNCTIONS
    //--------------------------------------------------| HEALTH FUNCTIONS
                                
                                private bool dead = false;
                                private const float deathSpeed = 2f;
    public override void LoseHealth(float healthLost) 
    { 
        health -= healthLost;

        if (health <= 0)
        {
            objectSR.flipX = (player.transform.position.x >= transform.position.x) ? true : false;

            attackCollider.enabled = false;
            dead = true;
        }
    }

                                private GameObject collidedWith;
                                private bool tookHit = false;
                                private bool tookHitAnimationTrigger;
    private void OnTriggerEnter2D(Collider2D other)
    {
        collidedWith = other.gameObject;

        if (collidedWith.layer == LayerMask.NameToLayer("PlayerAttackHitBox"))
            tookHit = tookHitAnimationTrigger = true;
    }
    //--------------------------------------------------| HEALTH FUNCTIONS

    //--------------------------------------------------| STATE SETTING FUNCTIONS
    protected override void SetState() 
    {
        if (dead)
            nightborneState = NightborneStates.Death;
        else if (tookHit)
            nightborneState = NightborneStates.Tookhit;
        else if (doAttack)
            nightborneState = NightborneStates.Attack;
        else if (Mathf.Abs(nightborneRB.linearVelocityX) > 0)
            nightborneState = NightborneStates.Run;
        else
            nightborneState = NightborneStates.Idle;
    }

    protected override void StateEffects()
    {
        if (nightborneState == NightborneStates.Death)
            objectAR.SetTrigger("Death");

        else if (nightborneState == NightborneStates.Tookhit)
        {
            if (tookHitAnimationTrigger)
            {
                objectAR.SetTrigger("TookHit");
                tookHitAnimationTrigger = false;
                timeTrackerForTeleport = 0f;
            }

        }

        else if (nightborneState == NightborneStates.Attack)
        {
            if (attackAnimationTrigger)
            {
                objectAR.SetTrigger("Attack");
                attackAnimationTrigger = false;
            }
        }

        else if (nightborneState == NightborneStates.Run)
            objectAR.SetTrigger("Run");

        else if (nightborneState == NightborneStates.Idle)
            objectAR.SetTrigger("Idle");
    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
    private void DirectionSetting()
    {
        if (Mathf.Abs(nightborneRB.linearVelocityX) <= 0.01f)
            objectSR.flipX = objectSR.flipX;

        else
            objectSR.flipX = (nightborneRB.linearVelocityX < 0 ? true : false);
    }
}
