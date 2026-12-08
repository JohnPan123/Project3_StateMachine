using UnityEngine;

public abstract class MonsterScript : StageEntityScript
{
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected BoxCollider2D attackCollider;
    [SerializeField] protected GameObject player;
    protected override void Start()
    {
        base.Start();
        player = GameObject.Find(PlayerScript.ObjectName);
    }
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    protected abstract void MonsterBaseMove();
    protected abstract void MonsterAttackMove();
    //--------------------------------------------------| MOVEMENT FUNCTIONS
    //--------------------------------------------------| ATTACKING FUNCTIONS
    protected abstract void MonsterDetectAttack();
    //--------------------------------------------------| ATTACKING FUNCTIONS
}
