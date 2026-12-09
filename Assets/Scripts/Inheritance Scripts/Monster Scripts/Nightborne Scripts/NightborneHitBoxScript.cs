using UnityEngine;

public class NightborneHitBoxScript : MonoBehaviour
{
    [SerializeField] private GameObject nightborne;
    private const float damageDone = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //This gameobject can only collide with the player. No need to check anything.
        collision.gameObject.GetComponent<PlayerScript>().LoseHealth(damageDone);
    }

    public GameObject GetParent => nightborne;
}
