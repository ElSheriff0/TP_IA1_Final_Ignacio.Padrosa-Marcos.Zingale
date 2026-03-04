using System.Collections;
using UnityEngine;

public interface IState 
{
    abstract void OnEnter();

    abstract void OnUpdate();
    abstract void OnExit();
}