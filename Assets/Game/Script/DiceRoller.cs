using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceRoller : MonoBehaviour
{
    [SerializeField] private Dice[] _dices;

    public void OnRoll()
    {
        StartCoroutine(DieRoller());
    }

    private IEnumerator DieRoller()
    {
        yield return null;

        int count = 0;
        List<int> rolls = new();
        foreach (var dice in _dices)
        {
            StartCoroutine(dice.Roll(value =>
            {
                count++;
                rolls.Add(value);
            }));
        }
        
        yield return new WaitUntil(() => count == _dices.Length);
        
        Debug.Log(string.Join(", ", rolls));
    }
}
