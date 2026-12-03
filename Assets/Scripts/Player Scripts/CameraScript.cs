using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Vector3 nextPosition = new Vector2();

                                    private const float playerXCameraOffset = -7.78f / 2;
                                    [SerializeField] private float playerYCameraOffset = 0;
                                    private const float leftBoundCameraMeasure = -7.87f;
                                    private const float rightBoundCameraMeasure = 47f;
                                    private const float bottomBoundCameraMeasure = 0.15f;
                                    private const float topBoundCameraMeasure = 4.3f;

                                    private float playerXPosition;
                                    private float playerYPosition;
    void Update()
    {
        playerXPosition = player.transform.position.x;
        playerYPosition = player.transform.position.y;

        if ((playerXPosition >= leftBoundCameraMeasure) && (playerXPosition <= rightBoundCameraMeasure))
            nextPosition.x = (player.transform.position.x - playerXCameraOffset);

        if ((playerYPosition >= bottomBoundCameraMeasure) && (playerYPosition <= topBoundCameraMeasure))
            nextPosition.y = (player.transform.position.y - playerYCameraOffset);

        transform.position = nextPosition;
    }
}
