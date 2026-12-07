using UnityEngine;

public class StagePathScript : StageMechanicsScript
{
    [SerializeField] protected GameObject player;
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected LayerMask noLayer;

                                protected const float playerIsHighEnoughFromLandingHeight = 0.83f;
                                protected const float deactivationHeight = 0.13f;
                                protected float collectiveHeight;
    protected virtual void LandingActivation(Collider2D platformBox)
    {
        collectiveHeight = transform.position.y + playerIsHighEnoughFromLandingHeight;

        //Exclude layers ovverides include layers so I do not need to handle that one.
        if (player.transform.position.y > collectiveHeight)
            platformBox.excludeLayers = noLayer;

        else if (player.transform.position.y < (collectiveHeight - deactivationHeight))
            platformBox.excludeLayers = playerLayer;
    }
}
