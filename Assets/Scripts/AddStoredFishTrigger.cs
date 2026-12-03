using UnityEngine;

public class AddStoredFishTrigger : MonoBehaviour
{

    // when enabled, repopulates with stored fish
    private void OnEnable()
    {
        if (FishGridManager.Instance == null)
            return;

        FishGridManager.Instance.AddStoredFishToGrid();
    }
}
