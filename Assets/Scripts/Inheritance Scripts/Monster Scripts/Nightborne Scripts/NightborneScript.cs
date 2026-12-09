using UnityEngine;

public class NightborneScript : MonsterScript
{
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
        NightborneMove();
    }
    void Update()
    {
        MonsterDetectAttack();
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
    protected override void MonsterAttackMove()
    {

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
                attackMove = true;
                break;
            }
        }
    }

    //--------------------------------------------------| ATTACKING FUNCTIONS
    //--------------------------------------------------| HEALTH FUNCTIONS
    public override void LoseHealth(float healthLost) 
    { 
    
    }

    protected override void Death() 
    { 
    
    }
    //--------------------------------------------------| HEALTH FUNCTIONS

    //--------------------------------------------------| STATE SETTING FUNCTIONS
    protected override void SetState() 
    {
        if (Mathf.Abs(nightborneRB.linearVelocityX) > 0)
            nightborneState = NightborneStates.Run;
        else
            nightborneState = NightborneStates.Idle;
    }

    protected override void StateEffects()
    {
        if (nightborneState == NightborneStates.Run)
            ;
        else if (nightborneState == NightborneStates.Idle)
            ;
    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}
