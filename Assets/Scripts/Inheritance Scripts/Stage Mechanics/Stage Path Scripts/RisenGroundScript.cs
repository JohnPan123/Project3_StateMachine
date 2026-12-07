using UnityEngine;

public class GroundScript : StagePathScript
{
    [SerializeField] protected EdgeCollider2D platformBox;
    void Update() { LandingActivation(platformBox); }

                                private new const float playerIsHighEnoughFromLandingHeight = 0.27f;
                                private const float accountForEdgeColliderHeight = 0.5f;
    protected override void LandingActivation(Collider2D platformBox)
    {
        collectiveHeight = transform.position.y + accountForEdgeColliderHeight + playerIsHighEnoughFromLandingHeight;

        //Exclude layers ovverides include layers so I do not need to handle that one.
        if (player.transform.position.y > collectiveHeight)
            platformBox.excludeLayers = noLayer;

        else if (player.transform.position.y < (collectiveHeight - deactivationHeight))
            platformBox.excludeLayers = playerLayer;
    }
}
