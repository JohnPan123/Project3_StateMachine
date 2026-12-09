using UnityEngine;

public class NightborneScript : MonsterScript
{
    private Rigidbody2D nightborneRB;
    private NightborneStates nightborneStates;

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
    }

    void Update()
    {
        
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    protected override void MonsterBaseMove()
    {

    }
    protected override void MonsterAttackMove()
    {

    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS
    protected override void MonsterDetectAttack()
    {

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
    
    }

    protected override void StateEffects()
    { 
    
    }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}
