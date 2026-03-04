using System.Collections.Generic;

public class FSM 
{
    Dictionary<FSMStates, IState> _allStates = new();
    IState _currentState;
    public FSMStates CurrentState
    {
        get
        {
            foreach (var state in _allStates)
            {
                if (state.Value == _currentState)
                {
                    return state.Key;
                }
            }
            return FSMStates.Idle;
        }
    }
    public void AddState(FSMStates newState,IState state, bool initialState = false)
    {
        if (!_allStates.ContainsKey(newState))
            _allStates.Add(newState, state);

        if (initialState)
        {
            _currentState = state;
            _currentState.OnEnter();
        }

    }

    public void Excecute()
    {
        if (_currentState != null) _currentState.OnUpdate();
    }
    
    public IState GetState(FSMStates stateType)
    {
        if (_allStates.TryGetValue(stateType, out var state))
        {
            return state;
        }

        UnityEngine.Debug.LogError($"State {stateType} not found in FSM.");
        return null;
    }

    public void ChangeState(FSMStates newState)
    {
        if (_currentState != null) _currentState.OnExit();
        _currentState = _allStates[newState];
        _currentState.OnEnter();
    }
    
}