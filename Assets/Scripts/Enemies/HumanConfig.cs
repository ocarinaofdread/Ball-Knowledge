using UnityEngine;

[CreateAssetMenu()]
public class HumanConfig : ScriptableObject
{
    public float pathResetDelay = 0.5f;
    public float catchToDribbleDelay = 2.0f;
    public float ballStoppingDistance = 0.0f;
    public float humanStoppingDistance = 1.0f;
    public float hoopStoppingDistance = 2.0f;

    public float shootForceMultiplier = 5.0f;
    public float shootHeightMinAdd = 0.0f;
    public float shootHeightMaxAdd = 0.0f;
    public float shootHorizontalMinAdd = 0.0f;
    public float shootHorizontalMaxAdd = 0.0f;
}
