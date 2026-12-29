using UnityEngine;

public class PlayerInputReader : MonoBehaviour
{
    public float playerDirection => Input.GetAxisRaw("Horizontal");

}
