using UnityEngine;

// Отчёт одновременно является пятой командой и финишной зоной.
public sealed class CommandZone : MonoBehaviour
{
    public GameManager Owner;
    public int Index;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null) Owner.Contact(Index);
    }
}
