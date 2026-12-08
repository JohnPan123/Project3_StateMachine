using UnityEngine;

public class StageEntityScript : GenericScript
{
    [SerializeField] protected Animator objectAR;
    [SerializeField] protected SpriteRenderer objectSR;

    [SerializeField] protected float health;

    protected override void Start()
    {
        base.Start();

        objectAR = GetComponent<Animator>();
        objectSR = GetComponent<SpriteRenderer>();
    }

    //--------------------------------------------------| HEALTH FUNCTIONS
    public virtual void LoseHealth(float healthLost) { }

    protected virtual void Death() { }
    //--------------------------------------------------| HEALTH FUNCTIONS

    //--------------------------------------------------| STATE SETTING FUNCTIONS
    protected virtual void SetState() { }

    protected virtual void StateEffects() { }
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}
