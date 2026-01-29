using UnityEngine;

[CreateAssetMenu(fileName = "LevelSetup", menuName = "Scriptable Objects/LevelSetup")]
public class LevelSetup : ScriptableObject
{
    public PathSegment[] pathSegments;
    public int levelLength;
}
