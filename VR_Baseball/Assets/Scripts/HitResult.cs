public enum HitGrade
{
    Miss,
    Foul,
    Out,
    Single,
    Double,
    Triple,
    HomeRun
}

public struct HitResult
{
    public HitGrade Grade;
    public float Speed;
    public float Angle;
    public float Distance;
    public int Score;
}
