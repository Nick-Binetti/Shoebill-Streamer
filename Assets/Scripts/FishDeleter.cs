using UnityEngine;

public class FishDeleter : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fish"))
        {
            TrashToggleable script_trash;
            SmallFishToggleable script_smallFish;

            BigFishToggleable script_bigFish = collision.GetComponent<BigFishToggleable>();
            if (script_bigFish != null)
                script_bigFish.ShouldDespawn = true;
            else if ((script_smallFish = collision.GetComponent<SmallFishToggleable>()) != null)
            {
                script_smallFish.ShouldDespawn = true;
            }
            else if ((script_trash = collision.GetComponent<TrashToggleable>()) != null)
            {
                script_trash.ShouldDespawn = true;
            }

            Destroy(collision.gameObject);
        }
    }
}
