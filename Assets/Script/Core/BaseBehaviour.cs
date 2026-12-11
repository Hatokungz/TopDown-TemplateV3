using System;
using UnityEngine;

public class BaseBehaviour : MonoBehaviour
{

    protected EntityComponent Entity { get; private set; }

    protected virtual void Awake()
    {
        Entity = GetComponentInParent<EntityComponent>();
    }

    protected void ResetEntity()
    {
        Entity = GetComponentInParent<EntityComponent>();
    }

}