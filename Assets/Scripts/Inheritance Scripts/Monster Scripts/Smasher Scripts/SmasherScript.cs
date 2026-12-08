using UnityEngine;

public class SmasherScript : MonsterScript
{
    [SerializeField] private Rigidbody2D smasherRB;
    private SmasherStates smasherState;
    private enum SmasherStates
    {
        Idle = 0,
        Move = 1,
        Death = 2,
        Attack = 3
    }
    protected override void Start()
    {
        base.Start();

        smasherState = SmasherStates.Idle;
    }

    private void FixedUpdate()
    {
        ExecuteAttack();
    }

    void Update()
    {
        if (!dead) { UpdateAliveGameplayLogic(); }

        SetState();
        StateEffects();
    }

    private void UpdateAliveGameplayLogic()
    {
        SmasherMove();

        if (!attacking)
            MonsterDetectAttack();

        DirectionSetting();
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    private void SmasherMove()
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


                                private const float verticalOffset = 1.3f;
                                private const float demonAttackSpeed = 4.5f;
                                private const float activationDistance = 0.1f;
                                private bool doAttack = false;
    protected override void MonsterAttackMove()
    {
        moveVector = ((player.transform.position + (Vector3)(Vector2.up * verticalOffset)) - transform.position).normalized;

        if (Mathf.Abs(transform.position.x - player.transform.position.x) < activationDistance)
            doAttack = true;
        else
            transform.Translate(moveVector * demonAttackSpeed * Time.deltaTime);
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
                attacking = true;
                break;
            }
        }
    }

                                private float descendingAttackSpeed = -1f;
    private void ExecuteAttack()
    {
        if (doAttack)
        {
            smasherRB.linearVelocityY = descendingAttackSpeed;
        }
    }

                                private GameObject collisionObject;
    private void OnTriggerEnter2D(Collider2D other)
    {
        collisionObject = other.gameObject;

        if (collisionObject.layer == (int)playerLayer)
            player.GetComponent<PlayerScript>().LoseHealth(5f);
        else if (collisionObject.layer == PlayerScript.landingLayersDict["Ground Layer"] || collisionObject.layer == PlayerScript.landingLayersDict["Platform Layer"])
        {
            smasherRB.linearVelocityY = -descendingAttackSpeed;
        }

    }
    //--------------------------------------------------| ATTACKING FUNCTIONS

    //--------------------------------------------------| HEALTH FUNCTIONS
                                private bool dead = false;
                                private Vector2 deathSpriteOffset = new Vector2(0.7f, 0);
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
            smasherState = SmasherStates.Death;

        else if (attacking)
            smasherState = SmasherStates.Attack;
        
        else if (movePhase == 1 || movePhase == 3)
            smasherState = SmasherStates.Move;
        
        else
            smasherState = SmasherStates.Idle;
    }

    protected override void StateEffects()
    {
        if (smasherState == SmasherStates.Death)
            objectAR.SetTrigger("Dead");

        else if (smasherState == SmasherStates.Attack)
            objectAR.SetTrigger("Attack");

        else if (smasherState == SmasherStates.Move)
            objectAR.SetTrigger("Move");

        else
            objectAR.SetTrigger("Idle");
    }
    private void DirectionSetting()
    {
        if ((movePhase == 0) || (movePhase == 2))
            objectSR.flipX = objectSR.flipX;

        else if (movePhase == 1)
            objectSR.flipX = false;

        else
            objectSR.flipX = true;
    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}