using UnityEngine;

public abstract class MonsterScript : StageEntityScript
{
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected BoxCollider2D attackCollider;
    [SerializeField] protected GameObject player;

    //--------------------------------------------------| MOVEMENT FUNCTIONS
    protected abstract void MonsterBaseMove();
    protected abstract void MonsterAttackMove();
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS
    protected abstract void MonsterDetectAttack();
    //--------------------------------------------------| ATTACKING FUNCTIONS
}
