using UnityEngine;

public class HiddenItem : MonoBehaviour
{
    public string itemName;
    [HideInInspector] public LevelManager manager;

    private void OnMouseDown()
    {
        if (manager != null)
        {
            manager.ItemFound(itemName, gameObject);
        }
    }
}