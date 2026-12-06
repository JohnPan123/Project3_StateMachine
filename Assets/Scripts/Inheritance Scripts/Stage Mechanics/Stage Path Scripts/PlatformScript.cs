using UnityEngine;

public class PlatformScript : StagePathScript
{
    [SerializeField] protected BoxCollider2D platformBox;
    void Update() { LandingActivation(platformBox); }
}
