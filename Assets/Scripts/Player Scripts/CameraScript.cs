using UnityEngine;

public class CameraScript : GenericScript
{
    private void Awake()
    {
        QualitySettings.vSyncCount = 1;
    }

    [SerializeField] private GameObject player;
    [SerializeField] private Vector3 nextPosition = new Vector2();

                                    private const float playerXCameraOffset = -7.78f / 2;
                                    private const float playerYCameraOffset = 2f;
                                    private const float leftBoundCameraMeasure = -7.87f;
                                    private const float rightBoundCameraMeasure = 54f;
                                    private const float bottomBoundCameraMeasure = playerYCameraOffset +  0.15f;
                                    private const float topBoundCameraMeasure = 5.3f;

                                    private float playerXPosition;
                                    private float playerYPosition;
    void Update()
    {
        if (player.GetComponent<PlayerScript>().enabled)
        {
            playerXPosition = player.transform.position.x;
            playerYPosition = player.transform.position.y;

            if ((playerXPosition >= leftBoundCameraMeasure) && (playerXPosition <= rightBoundCameraMeasure))
                nextPosition.x = (playerXPosition - playerXCameraOffset);

            if ((playerYPosition >= bottomBoundCameraMeasure) && (playerYPosition <= topBoundCameraMeasure))
                nextPosition.y = (playerYPosition - playerYCameraOffset);

            transform.position = nextPosition;
        }
    }
}
