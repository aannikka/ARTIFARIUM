using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    public GameObject[] rooms; 
    private int currentRoomIndex = 0; 

    public Button leftButton;
    public Button rightButton;

    void Start()
    {
        UpdateRooms(); 
    }

    public void NextRoom()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);

        if (currentRoomIndex < rooms.Length - 1)
        {
            currentRoomIndex++;
            UpdateRooms();
        }
    }

    public void PreviousRoom()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.clickSound);

        if (currentRoomIndex > 0)
        {
            currentRoomIndex--;
            UpdateRooms();
        }
    }

    void UpdateRooms()
    {
        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i].SetActive(i == currentRoomIndex);
        }

        leftButton.gameObject.SetActive(currentRoomIndex > 0);
        rightButton.gameObject.SetActive(currentRoomIndex < rooms.Length - 1);
    }
}