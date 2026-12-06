using UnityEngine;

public class GroundScript : StagePathScript
{
    [SerializeField] protected EdgeCollider2D platformBox;
    void Update() { LandingActivation(platformBox); }
}
