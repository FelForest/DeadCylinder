using System;
using UnityEngine;

public class MovementStat
{
    public float MoveDistance {get; private set;}
    public float MoveSpeed {get; private set;}

    public MovementStat(float moveDistance, float moveSpeed)
    {
        MoveDistance = moveDistance;
        MoveSpeed = moveSpeed;
    }
}
