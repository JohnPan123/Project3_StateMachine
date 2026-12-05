using UnityEngine;

public class StagePathScript : StageMechanicsScript
{
    [SerializeField] protected GameObject player;
    [SerializeField] protected Collider2D platformBox;

    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected LayerMask noLayer;

                                protected const float playerIsHighEnoughFromLandingHeight = 0.83f;
                                protected const float deactivationHeight = 0.01f;
    protected void LandingActivation()
    {
        //Exclude layers ovverides include layers so I do not need to handle that one.
        if (player.transform.position.y > (transform.position.y + playerIsHighEnoughFromLandingHeight))
            platformBox.excludeLayers = noLayer;

        else if (player.transform.position.y < (transform.position.y - deactivationHeight))
            platformBox.excludeLayers = playerLayer;
    }
}
