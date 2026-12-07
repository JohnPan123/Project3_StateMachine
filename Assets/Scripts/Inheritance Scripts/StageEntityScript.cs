using UnityEngine;

public abstract class StageEntityScript : GenericScript
{
    [SerializeField] protected Animator objectAR;
    [SerializeField] protected SpriteRenderer objectSR;

    [SerializeField] protected float health;
    
    //--------------------------------------------------| HEALTH FUNCTIONS
    public abstract void LoseHealth(float healthLost);

    protected abstract void Death();
    //--------------------------------------------------| HEALTH FUNCTIONS

    //--------------------------------------------------| STATE SETTING FUNCTIONS
    protected abstract void SetState();

    protected abstract void StateEffects();
    //--------------------------------------------------| STATE SETTING FUNCTIONS
}
