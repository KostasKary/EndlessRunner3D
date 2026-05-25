using UnityEngine;

public class LevelBoundaries : MonoBehaviour
{
    public static float leftSide = -5f;
    public static float rightSide = 5.5f;
    public float internalLeft;
    public float internalRight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        internalLeft = leftSide;
        internalRight = rightSide;
    }
}
