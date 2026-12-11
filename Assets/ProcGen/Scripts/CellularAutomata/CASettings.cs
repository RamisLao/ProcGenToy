using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// The chance of starting a cell in a given state
[System.Serializable]
public struct CellStateProbability
{
    public CellStateData State;
    [Range(0f, 1f)] public float Probability;
}

/// <summary>
/// Settings for the Cellular Automata
/// </summary>
[CreateAssetMenu(menuName = "Settings/Cellular Automata")]
public class CASettings : ScriptableObject
{
    [Tooltip("All Cell State Data available")]
    public List<CellStateData> CellStatesData;
    [Tooltip("At initialization, the probability of getting one of the following Cell States. They should add up to 1")]
    public List<CellStateProbability> InitStateProba;
    // If true, use a fixed number of iterations. If false, run indefinitely
    public bool UseFixedIterations = true;
    [Tooltip("Only used if UseFixedIterations is true")]
    public int NumOfIterations = 50;

    // Get a CellStateData object that has the same ECellState as eCellState
    public CellStateData GetCellStateDataFromECellState(ECellState eCellState)
    {
        CellStateData d = CellStatesData.Where(data => data.ECellState.Name == eCellState.Name).ToArray()[0];
        return d;
    }

    // Using InitStateProba, get a state from the (0, 1) random number num
    public CellStateData GetStateFromRandomNum(float num)
    {
        float currentMin = 0;
        foreach (CellStateProbability p in InitStateProba)
        {
            if (num > currentMin && num <= currentMin + p.Probability) return p.State;
            currentMin += p.Probability;
        }

        return CellStatesData[Random.Range(0, CellStatesData.Count)];
    }

}
