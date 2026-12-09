using UnityEngine;

public class SmasherScript : MonsterScript
{
    [SerializeField] private Rigidbody2D smasherRB;
    private PlayerScript playerScript;
    private SmasherStates smasherState;
    private enum SmasherStates
    {
        Idle = 0,
        Move = 1,
        Death = 2,
        Attack = 3,
        TookHit = 4
    }
    protected override void Start()
    {
        base.Start();

        playerScript = player.GetComponent<PlayerScript>();
        smasherState = SmasherStates.Idle;
    }

    private void FixedUpdate()
    {
        if (!(pauseAfterAttack || pauseAfterTookHit || doAttack || tookHit))
            SmasherMove();
        
        ExecuteAttack();
    }

    void Update()
    {
        if (!dead && !tookHit) { UpdateAliveGameplayLogic(); }

        SetState();
        StateEffects();
    }

    private void UpdateAliveGameplayLogic()
    {
        if (pauseAfterAttack)
            WaitAfterAttack();

        else if (pauseAfterTookHit)
            WaitAfterTookHit();
        
        else if (!attacking)
            MonsterDetectAttack();
        
        DirectionSetting();
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    private void SmasherMove()
    {
       
        {
            if (!attacking)
                MonsterBaseMove();
            else if (attacking)
                MonsterAttackMove();
        }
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
                smasherRB.linearVelocityX = 0f;
                break;
            case 1:
                smasherRB.linearVelocityX = -smasherSpeed;
                break;
            case 2:
                smasherRB.linearVelocityX = 0f;
                break;
            case 3:
                smasherRB.linearVelocityX = smasherSpeed;
                break;
        }
    }

                                private const float verticalOffset = 1.7f;
                                private float timeToTeleport = 2f;
                                private float timeTrackerForTeleport = 0f;
                                private bool doAttack = false;
                                private bool attackAnimationTrigger = false;
                                private float distanceToLanding = 0f;
                                private float timeToLanding = 0f;
    protected override void MonsterAttackMove()
    {
        timeTrackerForTeleport += Time.deltaTime;

        if (timeTrackerForTeleport >= timeToTeleport)
        {
            transform.position = player.transform.position + (Vector3.up * verticalOffset);
            distanceToLanding = Physics2D.Raycast(transform.position, Vector2.down, 10f, playerScript.landingLayersMask).distance;
            timeToLanding = distanceToLanding / descendingAttackSpeed;
            
            objectAR.speed = Mathf.Abs(1 / timeToLanding);

            doAttack = attackAnimationTrigger = true;
            timeTrackerForTeleport = 0f;
        }
    }

                                private bool pauseAfterAttack = false;
                                private float timeToWaitAfterAttack = 1f;
                                private float timeTrackerForAfterAttackWait = 0f;
                                private float ascendingSpeed = 2f;
    private void WaitAfterAttack()
    {
        timeTrackerForAfterAttackWait += Time.deltaTime;

        transform.Translate(Vector2.up * Time.deltaTime * ascendingSpeed);

        if (timeTrackerForAfterAttackWait >= timeToWaitAfterAttack)
        {
            pauseAfterAttack = false;
            timeTrackerForAfterAttackWait = 0f;
        }
    }

                                private bool pauseAfterTookHit = false;
                                private float timeToWaitAfterTookHit = 1f;
                                private float timeTrackerForAfterTookHitWait = 0f;
    private void WaitAfterTookHit()
    {
        timeTrackerForAfterTookHitWait += Time.deltaTime;

        if (timeTrackerForAfterTookHitWait >= timeToWaitAfterTookHit)
        {
            pauseAfterTookHit = false;
            timeTrackerForAfterTookHitWait = 0f;
        }
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS

    private const float verticalViewRange = 2.7f;
                                private const float verticalViewIncr = verticalViewRange / 5f;
                                private const float horizontalViewRange = 3f;
                                private Vector2 rayDirection = new Vector2(0, 0);
                                private bool attacking = false;
    protected override void MonsterDetectAttack()
    {
        for (float verticalComponenet = 0f; verticalComponenet < verticalViewRange; verticalComponenet += verticalViewIncr)
        {
            rayDirection.x = (objectSR.flipX ? 1 : -1) * horizontalViewRange;
            rayDirection.y = -verticalComponenet;

            Debug.DrawLine(transform.position, transform.position + (Vector3)rayDirection, Color.blue);

            if (Physics2D.Raycast(transform.position, rayDirection, rayDirection.magnitude, playerLayer))
            {
                smasherRB.linearVelocityX = 0f;
                attacking = true;
                break;
            }
        }
    }

                                private float descendingAttackSpeed = -7f;
    private void ExecuteAttack()
    {
        if (doAttack) 
        {
            smasherRB.linearVelocityY = descendingAttackSpeed;
            attackCollider.excludeLayers = LayerMask.GetMask();
        }
    }

                                private GameObject collisionObject;
                                private bool tookHit = false;
                                private bool tookHitAnimationTrigger = false;
                                private const float hitSpeed = 3f;
    private void OnTriggerEnter2D(Collider2D other)
    {
        collisionObject = other.gameObject;

        if (collisionObject.layer == LayerMask.NameToLayer("Default"))
            playerScript.LoseHealth(5f);

        else if (collisionObject.layer == LayerMask.NameToLayer("PlayerAttackHitBox"))
        {
            tookHit = tookHitAnimationTrigger = true;
            attacking = doAttack = pauseAfterAttack = pauseAfterTookHit = false;
            timeTrackerForAfterAttackWait = timeTrackerForAfterTookHitWait = 0f;
            objectAR.speed = 1;

            if (player.transform.position.x >= transform.position.x)
            {
                smasherRB.linearVelocityX = -hitSpeed;
                objectSR.flipX = true;
            }
            else
            {
                smasherRB.linearVelocityX = hitSpeed;
                objectSR.flipX = false;
            }
        }

        else if ((smasherRB.linearVelocityY < 0) && (collisionObject.layer == LayerMask.NameToLayer("Ground") || collisionObject.layer == LayerMask.NameToLayer("Platform")))
        {
            smasherRB.linearVelocityY = 0f;
            objectAR.speed = 1;
            FinishedDoingAttack();
        }
    }

    private void FinishedDoingAttack()
    {
        doAttack = attacking = false;
        pauseAfterAttack = true;
        attackCollider.excludeLayers = playerLayer;
    }

    private void FinishedTakingHit()
    {
        tookHit = doAttack = attacking = false;
        smasherRB.linearVelocityX = 0f;
        pauseAfterTookHit = true;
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
            attacking = false;
        }
    }
    protected override void Death()
    {
        Destroy(gameObject);
    }
    //--------------------------------------------------| HEALTH FUNCTIONS

    //--------------------------------------------------| STATE SETTING FUNCTIONS
    protected override void SetState()
    {
        if (dead)
            smasherState = SmasherStates.Death;

        else if (tookHit)
            smasherState = SmasherStates.TookHit;

        else if (pauseAfterAttack)
            smasherState = SmasherStates.Idle;

        else if (doAttack)
            smasherState = SmasherStates.Attack;

        else if (Mathf.Abs(smasherRB.linearVelocityX) > 0)
            smasherState = SmasherStates.Move;

        else
            smasherState = SmasherStates.Idle;
    }

    protected override void StateEffects()
    {
        if (smasherState == SmasherStates.Death)
            objectAR.SetTrigger("Dead");

        else if (smasherState == SmasherStates.TookHit)
        {
            if (tookHitAnimationTrigger)
            {
                objectAR.SetTrigger("Struck");
                tookHitAnimationTrigger = false;
            }
        }

        else if (smasherState == SmasherStates.Attack)
        {
            if (attackAnimationTrigger)
            {
                objectAR.SetTrigger("Attack");
                attackAnimationTrigger = false;
            }
        }

        else if (smasherState == SmasherStates.Move)
            objectAR.SetTrigger("Move");

        else
            objectAR.SetTrigger("Idle");
    }
    private void DirectionSetting()
    {
        if (Mathf.Abs(smasherRB.linearVelocityX) <= 0.01f)
            objectSR.flipX = objectSR.flipX;

        else 
            objectSR.flipX = (smasherRB.linearVelocityX < 0f) ? false : true;

    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}