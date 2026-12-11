using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class is responsible for receiving input from keyboard and raising events
/// </summary>
public class Controller : MonoBehaviour
{
    [Header("Broadcasting on")]
    [Tooltip("KeyCode: Q")]
    [SerializeField] private EventChannelVoid _eventCreateGrid;
    [Tooltip("KeyCode: W")]
    [SerializeField] private EventChannelVoid _eventResetGrid;
    [Tooltip("KeyCode: A")]
    [SerializeField] private EventChannelVoid _eventInitializeStates;
    [Tooltip("KeyCode: S")]
    [SerializeField] private EventChannelVoid _eventRunCellularAutomata;
    [Tooltip("KeyCode: D")]
    [SerializeField] private EventChannelVoid _eventStopCellularAutomata;
    [Tooltip("KeyCode: Z")]
    [SerializeField] private EventChannelVoid _eventFillHoles;
    [Tooltip("KeyCode: X")]
    [SerializeField] private EventChannelVoid _eventDeleteSmallIslands;
    [Tooltip("KeyCode: C")]
    [SerializeField] private EventChannelVoid _eventRunFloodFill;
    [Tooltip("KeyCode: V")]
    [SerializeField] private EventChannelVoid _eventAddEdgesToIslands;

    void Update() 
    {
        if (Input.GetKey(KeyCode.Q))
        {
            _eventCreateGrid.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.W)) 
        {
            _eventResetGrid.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.A))
        {
            _eventInitializeStates.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.S)) 
        {
            _eventRunCellularAutomata.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.D)) 
        {
            _eventStopCellularAutomata.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.Z))
        {
            _eventFillHoles.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.X))
        {
            _eventDeleteSmallIslands.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.C)) 
        {
            _eventRunFloodFill.RaiseEvent();
        }
        if (Input.GetKey(KeyCode.V))
        {
            _eventAddEdgesToIslands.RaiseEvent();
        }
    }
}
