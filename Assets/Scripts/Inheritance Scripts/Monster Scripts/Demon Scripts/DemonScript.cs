using UnityEngine;

public class DemonScript : MonsterScript
{
    private DemonStates demonState;
    private enum DemonStates
    {
        Idle = 0,
        Move = 1,
        Death = 2,
        BreathAttack = 3
    }

    protected override void Start()
    {
        base.Start();

        player = GameObject.Find(PlayerScript.ObjectName);

        objectAR = GetComponent<Animator>();
        objectSR = GetComponent<SpriteRenderer>();

        demonState = DemonStates.Idle;

        health = 3;
    }

    void Update()
    {
        if (!dead)
        {
            DemonMove();

            if (!attacking)
                MonsterDetectAttack();

            DirectionSetting();
        }

        SetState();
        StateEffects();
    }

    //--------------------------------------------------| MOVEMENT FUNCTIONS
    private void DemonMove()
    {
        if (!attacking)
            MonsterBaseMove();

        else if (attacking)
            MonsterAttackMove();
    }


                                private Vector3 moveVector = new Vector3(demonSpeed, 0f, 0f);
                                private const float demonSpeed = 3.5f;
                                [SerializeField] private float timeToChangeMove = 1f;
                                private float timeTillMoveChange = 0f;
                                private int movePhase = 0;
    protected override void MonsterBaseMove()
    {
        if (attackCollider.enabled)
            attackCollider.enabled = false;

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
                break;
            case 1:
                transform.Translate(-moveVector * Time.deltaTime);
                break;
            case 2:
                break;
            case 3:
                transform.Translate(moveVector * Time.deltaTime);
                break;
        }
    }


                                private Vector3 leftAttackOffset = new Vector3(-horizontalOffset, verticalOffset, 0);
                                private Vector3 rightAttackOffset = new Vector3(horizontalOffset, verticalOffset, 0);
                                private const float verticalOffset = 0.4f;
                                private const float horizontalOffset = 0.5f;
                                private const float demonAttackSpeed = 4.5f;
    protected override void MonsterAttackMove()
    {
        if (!attackCollider.enabled && objectAR.GetCurrentAnimatorClipInfo(0)[0].clip.name == "Demon Attack Breath")
            attackCollider.enabled = true;

        if (transform.position.x < player.transform.position.x)
        {
            moveVector = (player.transform.position - transform.position + leftAttackOffset).normalized;
            movePhase = 3;
        }
        else
        {
            moveVector = (player.transform.position - transform.position + rightAttackOffset).normalized;
            movePhase = 1;
        }

        transform.Translate(moveVector * demonAttackSpeed * Time.deltaTime);
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS


                                private const float verticalViewRange = 1.2f;
                                private const float verticalViewIncr = verticalViewRange / 3f;
                                private const float horizontalViewRange = 3f;
                                private Vector2 rayDirection = new Vector2(0 , 0);
                                private bool attacking = false;
    protected override void MonsterDetectAttack()
    {
        for (float verticalComponenet = 0f ; verticalComponenet < verticalViewRange ; verticalComponenet += verticalViewIncr)
        {
            rayDirection.x = (objectSR.flipX ? 1 : -1) * horizontalViewRange;
            rayDirection.y = -verticalComponenet;

            Debug.DrawLine(transform.position, transform.position + (Vector3)rayDirection, Color.blue);

            if (Physics2D.Raycast(transform.position, rayDirection, rayDirection.magnitude, playerLayer))
            {
                attacking = true;
                break;
            }
        }
    }
    //--------------------------------------------------| ATTACKING FUNCTIONS
    //--------------------------------------------------| HEALTH FUNCTIONS
                                private bool dead = false;
                                private Vector2 deathSpriteOffset = new Vector2(0.7f , 0);
    public override void LoseHealth(float healthLost)
    {
        health -= healthLost;

        if (health <= 0)
        {
            if (movePhase == 1)
                transform.Translate(deathSpriteOffset);

            else if (movePhase == 3)
                transform.Translate(-deathSpriteOffset);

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
            demonState = DemonStates.Death;
        else if (attacking)
            demonState = DemonStates.BreathAttack;
    }

    protected override void StateEffects()
    {
        if (demonState == DemonStates.Death)
            objectAR.SetBool("Dead", true);
        
        else if (demonState == DemonStates.BreathAttack)
            objectAR.SetBool("Attacking" , true);
    }


                                    private Vector2 hitBoxLocation = new Vector2(0, hitBoxLocationY);
                                    private const float hitBoxLocationY = -0.53f;
    private void DirectionSetting()
    {
        if ((movePhase == 0) || (movePhase == 2))
            objectSR.flipX = objectSR.flipX;

        else if (movePhase == 1)
            objectSR.flipX = false;

        else
            objectSR.flipX = true;

        SetHitBoxBasedOnDirection();
    }

                                    private const float colliderXOffset = 0.72f;
    private void SetHitBoxBasedOnDirection()
    {
        hitBoxLocation.x = (objectSR.flipX ? colliderXOffset : -colliderXOffset);
        attackCollider.offset = hitBoxLocation;
    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}
