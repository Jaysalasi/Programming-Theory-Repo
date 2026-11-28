
using UnityEngine;

public class Arena : MonoBehaviour
{
    public const float GapMinX = 0f;
    public const float GapMaxX = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static bool IsOverGap(Vector3 position)
    {
        return position.x > GapMinX && position.x < GapMaxX;
    }
}
