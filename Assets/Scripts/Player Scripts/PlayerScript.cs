using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : StageEntityScript
{
    private InputAction horizontalMovementInput;
    private InputAction jumpInput;
    private InputAction dashInput;
    private InputAction attackInput;

    private Rigidbody2D playerRB;

    private const float playerZeroSpeed = 0.05f;
    private const float entrySpeed = 7.77f;
    public new const string ObjectName = "Player";

    [SerializeField] private List<BoxCollider2D> attackHitBoxes;
    private static Dictionary<string, int> landingLayersDict = new Dictionary<string , int>();
    public LayerMask landingLayersMask;
    
    private PlayerState playerState;
    private enum PlayerState
    {
        Idle = 0,
        Sprint = 1,
        Jump = 2,
        Dash = 3,
        Attack = 4,
        ReceivedHit = 5,
        Dead = 6,
        Falling = 7
    }

    protected override void Start()
    {
        base.Start();
        landingLayersDict.Clear();

        horizontalMovementInput = InputSystem.actions.FindAction("Horizontal Movement");
        dashInput = InputSystem.actions.FindAction("Dash");
        jumpInput = InputSystem.actions.FindAction("Jumping");
        attackInput = InputSystem.actions.FindAction("Base Attack");

        landingLayersDict.Add("Ground Layer" , LayerMask.NameToLayer("Ground"));
        landingLayersDict.Add("Platform Layer" , LayerMask.NameToLayer("Platform"));

        playerRB = GetComponent<Rigidbody2D>();

        health = 100f;
        playerState = PlayerState.Idle;
        playerRB.linearVelocity = Vector2.down * entrySpeed;

        this.enabled = false; //Wait for first animation to finish
    }

    private void FixedUpdate()
    {
        ExecuteGravity();

        if (dead) { playerRB.linearVelocityX = 0f; }

        else { FixedUpdateGameplayLogic(); }
    }

    private void FixedUpdateGameplayLogic()
    {
        if (solidHitLanded)
            StaggerMovement();
        else
            HorizontalMovement();

        ExecuteJump();
        ExecuteFall();
        ExecuteDash();
        ExecuteAttack();
    }

    void Update()
    {
        if (!dead) { UpdateGameplayLogic(); }

        SetState();
        StateEffects();
    }

    private void UpdateGameplayLogic()
    {
        CheckForJump();
        CheckForFall();
        CheckForDash();
        CheckForAttack();
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
                                    private float sprintSpeed = 5f;
                                    private float horizontalMovement = 0f;
                                    private Vector2 velocity = new Vector2(0f , 0f);
    private void HorizontalMovement()
    {
        horizontalMovement = horizontalMovementInput.ReadValue<float>();

        if (Mathf.Abs(horizontalMovement) > 0)
            velocity.x = sprintSpeed * horizontalMovement;
        else
            velocity.x = 0f;

        velocity.y = playerRB.linearVelocityY;
        playerRB.linearVelocity = velocity;
    }


                                    private bool dashing = false;
                                    private const float timeBetweenDashes = 3f;
                                    private float dashTimeTracker = timeBetweenDashes;
    private void CheckForDash()
    {
        dashTimeTracker += Time.deltaTime;

        if (!DoingSomething() && (dashTimeTracker >= timeBetweenDashes) && dashInput.triggered)
        {
            direction = horizontalMovementInput.ReadValue<float>();
            dashing = true;
            dashTimeTracker = 0;
            
            currentDashSpeed = dashSpeedPeak * direction;
            sprintSpeedForDashing = sprintSpeed * direction;
        }
    }


                                    private Vector2 velocityForDashing = new Vector2();
                                    private const float dashSpeedPeak = 20f;
                                    private const float distanceToGroundFromPlayerHeight = 0.83f;

                                    private float sprintSpeedForDashing = 5f;
                                    private float currentDashSpeed;
                                    private float direction;
                                    private bool notOnGroundBecauseOfDash = false;
                                    public float DashBarPercentToFill => (dashTimeTracker / timeBetweenDashes);
    private void ExecuteDash()
    {
        if (dashing)
        {
            if (Mathf.Abs(currentDashSpeed) > 10f)
                currentDashSpeed = Mathf.Lerp(currentDashSpeed , sprintSpeedForDashing , 0.1f);
            else
                currentDashSpeed = Mathf.Lerp(currentDashSpeed, sprintSpeedForDashing , 0.3f);

            velocityForDashing.x = currentDashSpeed;
            velocityForDashing.y = 0;

            if (Physics2D.Raycast(transform.position, Vector2.down, distanceToGroundFromPlayerHeight , landingLayersMask) == false)
                notOnGroundBecauseOfDash = true;

            playerRB.linearVelocity = velocityForDashing;

            if (Mathf.Abs(playerRB.linearVelocityX) <= (sprintSpeed + 0.1f))
                dashing = false;
        }
    }


                                    private bool jumping = false;
                                    private bool stillJump = false;
                                    private bool animatorJumpTriggerSet = false;
                                    private const float initialJumpVel = 5f;
                                    private float currentJumpVal;
    private void CheckForJump()
    {
        if (!DoingSomething() && jumpInput.triggered)
        {            
            jumping = true;
            animatorJumpTriggerSet = false;
            
            if (Mathf.Abs(playerRB.linearVelocityX) <= playerZeroSpeed)
                stillJump = true;

            trackedRiseTime = 0f;
            currentJumpVal = initialJumpVel;
        }
    }


                                    private Vector2 velocityForJumping = new Vector2(0f , 0f);
                                    private const float allowedAdditionalRiseTime = 0.25f;
                                    private const float jumpIncr = .35f;
                                    private float trackedRiseTime;
    private void ExecuteJump()
    {
        if (jumping)
        {
            if ((trackedRiseTime < allowedAdditionalRiseTime) && (jumpInput.ReadValue<float>() == 1))
                trackedRiseTime += Time.deltaTime;
            else if ((trackedRiseTime < allowedAdditionalRiseTime) && (jumpInput.ReadValue<float>() == 0))
                trackedRiseTime = allowedAdditionalRiseTime + 1f;
            else
                currentJumpVal -= jumpIncr;

            if (currentJumpVal < 0f)
                jumping = false;

            velocityForJumping.x = (stillJump ? 0f : playerRB.linearVelocityX);
            velocityForJumping.y = currentJumpVal;
            
            playerRB.linearVelocity = velocityForJumping;
        }
    }

                                private bool falling = false;
                                private bool animatorFallTriggerSet = false;
    private void CheckForFall()
    {
        if (!DoingSomething() && playerRB.linearVelocityY < -playerZeroSpeed)
        {
            falling = true;
            animatorFallTriggerSet = false;
        }
    }

    private void ExecuteFall()
    {
        if (falling)
        {
            currentJumpVal -= jumpIncr;

            velocityForJumping.x = (stillJump || notOnGroundBecauseOfDash ? 0f : playerRB.linearVelocityX);
            velocityForJumping.y = currentJumpVal;

            playerRB.linearVelocity = velocityForJumping;
        }
    }


                                    private const float staggerMovementSpeed = 3f;
                                    private Vector2 staggerMovement = new Vector2(0 , 0);
    private void StaggerMovement()
    {
        staggerMovement.y = playerRB.linearVelocityY;
        playerRB.linearVelocity = staggerMovement;
    }


                                    private bool solidHitLanded = false;
                                    private bool sameDirection = false;
                                    private bool otherDirection = false;
                                    private GameObject onCollisionEnterGameObject;
    private void OnCollisionEnter2D(Collision2D collision) //Collision function here
    {
        onCollisionEnterGameObject = collision.gameObject;

        if (onCollisionEnterGameObject.layer == landingLayersDict["Ground Layer"] || 
            onCollisionEnterGameObject.layer == landingLayersDict["Platform Layer"])
            {
                notOnGroundBecauseOfDash = false;

                if (falling)
                //If I did not have the second check (currentJumpVal != initialJumpVel),
                //sometimes the game would have a collision the same frame jump began
                //and abruptly cut it off. This second check fixed it.
                    {
                        falling = stillJump = false;
                        currentJumpVal = 0f;
                        objectAR.SetTrigger("Just Landed");
                    }
            }
    }

                                private float colliderXPosition = 0;
                                private bool directionChoice = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        onCollisionEnterGameObject = collision.gameObject;

        if (onCollisionEnterGameObject.CompareTag("MushroomHitBox") || onCollisionEnterGameObject.CompareTag("SmasherHitBox") || onCollisionEnterGameObject.CompareTag("NightborneHitBox"))
        {
            solidHitLanded = animationDamageTrigger = true;
            attacking = jumping = dashing = false;

            foreach (Collider2D hitBox in attackHitBoxes)
                hitBox.enabled = false;


            if (onCollisionEnterGameObject.GetComponent<ALHBMushroomScript>() != null)
                colliderXPosition = onCollisionEnterGameObject.GetComponent<ALHBMushroomScript>().GetParent.transform.position.x;

            //This does not reach for the attack collider script of the object because there is none; the monster hit box is the attack hit box here.
            else if (onCollisionEnterGameObject.GetComponent<SmasherScript>() != null)
                colliderXPosition = onCollisionEnterGameObject.transform.position.x;

            else if (onCollisionEnterGameObject.GetComponent<NightborneHitBoxScript>() != null)
                colliderXPosition = onCollisionEnterGameObject.GetComponent<NightborneHitBoxScript>().GetParent.transform.position.x;

            directionChoice = colliderXPosition > transform.position.x;

            //Inverting the direction in case of nightborne; the directions reverse.
            if (onCollisionEnterGameObject.GetComponent<NightborneScript>() != null)
                directionChoice = !directionChoice;

            //Handles stagger movement and direction
            if (directionChoice) 
            {
                staggerMovement.x = -staggerMovementSpeed;

                if (objectSR.flipX)
                    sameDirection = true;
                else
                    otherDirection = true;
            }
            else
            {
                staggerMovement.x = staggerMovementSpeed;

                if (objectSR.flipX)
                    otherDirection = true;
                else
                    sameDirection = true;
            }

        }
    }
                                    private bool animationDamageTrigger = false;
    private void FinishedTakingDamage() //For animator
    {
        solidHitLanded = otherDirection = sameDirection = false;
    }

    private void JumpLandingDone() //For animator use only
    {
        objectAR.SetTrigger("Jump Landing Done");
    }


                                    [SerializeField] private float gravityMulitplier = 2.7f;
                                    private Vector2 velocityDueToGravity = new Vector2(0 , -9.81f  * (1f / 50f));
    private void ExecuteGravity()
    {
        playerRB.linearVelocity += (velocityDueToGravity * gravityMulitplier);
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS
                                    private bool attacking = false;
                                    private bool attackTriggerVariable = false;
                                    private bool nextAttackConfirmed = false;
    private void CheckForAttack()
    {
        if (!DoingSomething() && attackInput.triggered && !notOnGroundBecauseOfDash)
            attacking = attackTriggerVariable = true;

        else if (attacking && attackInput.triggered)
            nextAttackConfirmed = attackTriggerVariable = true;
        
    }

    private void CheckForNextAttack() //For use by animator
    {
        if (!nextAttackConfirmed)
            attacking = false;

        nextAttackConfirmed = false;
    }

    private void ExecuteAttack()
    {
        if (attacking)
            playerRB.linearVelocity = Vector2.zero;
    }
    //--------------------------------------------------| ATTACKING FUNCTIONS
    //--------------------------------------------------| ATTACKING HITBOX FUNCTIONS
                                    private const int locationOfHitBoxNumber = 12; //The names for the base attacks are all Base Attack n.
                                    private int hitBox = 0;
    private void BaseAttackHitBoxActivation()
    {
        hitBox = int.Parse(objectAR.GetCurrentAnimatorClipInfo(0)[0].clip.name.Substring(locationOfHitBoxNumber));
        //The minus one is needed for the array indexing which starts at zero. The first attack is base attack 1 and that
        //refers to the second hit box in array indexing.
        attackHitBoxes[hitBox - 1].enabled = true;
    }
    private void BaseAttackHitBoxDeactivation()
    {
        attackHitBoxes[hitBox - 1].enabled = false;
    }
    //--------------------------------------------------| ATTACKING HITBOX FUNCTIONS
    //--------------------------------------------------|  MISCELLANEOUS FUNCTIONS
    private bool DoingSomething()
    {
        if (solidHitLanded)
            return true;

        else if (falling)
            return true;

        else if (jumping)
            return true;

        else if (dashing)
            return true;

        else if (attacking)
            return true;

        else
            return false;
    }

    private void DebugFunction(bool logData , bool playerRayDraw , float raySize)
    {
        if (logData)
            Debug.Log($"Solid Hit: {solidHitLanded} || Jumping: {jumping} || Dashing: {dashing} || Attacking: {attacking}");
        
        if (playerRayDraw)
            Debug.DrawRay(transform.position , Vector2.down * raySize , Color.green);
    }

    private void EnableScript() //For animator use only
    {
        this.enabled = true;
        objectAR.SetBool("Entered Level" , true);
    }
    //--------------------------------------------------|  MISCELLANEOUS FUNCTIONS
    //--------------------------------------------------|  PLAYER HEALTH FUNCTIONS
                                        private bool dead = false;
    public override void LoseHealth(float healthLost)
    {
        health -= healthLost;
        
        if (health <= 0)
        {
            dead = true;
            GameOverTextScript.victory = false;
        }
    }

    protected override void Death() //For animator use only
    {
        ChangeScene.ChangeSceneFunction("Game End Scene");
    }

                                        public float GetPlayerHealth => health;
    //--------------------------------------------------| PLAYER HEALTH FUNCTIONS
    //--------------------------------------------------| STATE SETTING FUNCTIONS
    protected override void SetState()
    {
        if (dead)
            playerState = PlayerState.Dead;

        else if (solidHitLanded)
            playerState = PlayerState.ReceivedHit;

        else if (falling)
            playerState = PlayerState.Falling;

        else if (jumping)
            playerState = PlayerState.Jump;

        else if (dashing)
            playerState = PlayerState.Dash;

        else if (attacking)
            playerState = PlayerState.Attack;

        else if (Mathf.Abs(playerRB.linearVelocityX) > playerZeroSpeed)
            playerState = PlayerState.Sprint;

        else if (Mathf.Abs(playerRB.linearVelocityX) <= playerZeroSpeed)
            playerState = PlayerState.Idle;
    }

    protected override void StateEffects()
    {
        if (playerState == PlayerState.Idle)
        {
            objectAR.SetTrigger("Idle");
        }

        else if (playerState == PlayerState.Sprint)
        {
            objectAR.SetTrigger("Sprinting");
        }

        else if (playerState == PlayerState.Dash)
        {
            objectAR.SetTrigger("Dashing");
        }

        else if (playerState == PlayerState.Jump)
        {
            if (!animatorJumpTriggerSet)
            {
                objectAR.SetTrigger("Jumping");
                animatorJumpTriggerSet = true;
            }
        }

        else if (playerState == PlayerState.Falling)
        {
            if (!animatorFallTriggerSet)
            {
                objectAR.SetTrigger("Falling");
                animatorFallTriggerSet = true;

                if ((Mathf.Abs(playerRB.linearVelocityX) < playerZeroSpeed) || (notOnGroundBecauseOfDash))
                    objectAR.SetBool("Still Jump", true);
                else
                    objectAR.SetBool("Still Jump", false);
            }
        }

        else if (playerState == PlayerState.Attack)
        {
            if (attackTriggerVariable)
            {
                objectAR.SetTrigger("Attacking");
                attackTriggerVariable = false;
            }
        }

        else if (playerState == PlayerState.ReceivedHit)
        {
            if (animationDamageTrigger)
            {
                objectAR.SetTrigger("Received Hit");
                objectAR.SetBool("Jumping", false);

                if (sameDirection)
                    objectAR.SetBool("Hit Direction", true);

                else if (otherDirection)
                    objectAR.SetBool("Hit Direction", false);

                animationDamageTrigger = false;
            }
        }

        else if (playerState == PlayerState.Dead)
            objectAR.SetTrigger("Dead");

        DirectionSetting();
    }

                                private Vector2 attackHitBoxDirectioning = new Vector2(0 , 0);
    private void DirectionSetting()
    {
        if ((Mathf.Abs(playerRB.linearVelocityX) <= playerZeroSpeed) || 
            (horizontalMovementInput.ReadValue<float>() == 0) || solidHitLanded)
            objectSR.flipX = objectSR.flipX;

        else
        {
            objectSR.flipX = (playerRB.linearVelocityX < 0 ? true : false);

            if (objectSR.flipX)
            {
                foreach (BoxCollider2D box in attackHitBoxes)
                {
                    attackHitBoxDirectioning.x = -1 * Mathf.Abs(box.offset.x);
                    attackHitBoxDirectioning.y = -1 * Mathf.Abs(box.offset.y);

                    box.offset = attackHitBoxDirectioning;
                }
            }

            else
            {
                foreach (BoxCollider2D box in attackHitBoxes)
                {
                    attackHitBoxDirectioning.x = Mathf.Abs(box.offset.x);
                    attackHitBoxDirectioning.y = Mathf.Abs(box.offset.y);

                    box.offset = attackHitBoxDirectioning;
                }
            }
        }

    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}