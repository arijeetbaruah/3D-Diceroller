using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = System.Random;

public class Dice : MonoBehaviour
{
    [SerializeField] private List<Vector3> _diceFaceDirections = new();
    [SerializeField] private LayerMask _boardMask = default;

    private Rigidbody _rigidBody;

    private void Start()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }

    public IEnumerator Roll(System.Action<int> callback)
    {
        _rigidBody.AddForce(Vector3.up * 10, ForceMode.Impulse);
        _rigidBody.AddTorque(Vector3.forward * UnityEngine.Random.Range(2, 10), ForceMode.Impulse);
        _rigidBody.AddTorque(Vector3.up * UnityEngine.Random.Range(2, 10), ForceMode.Impulse);
        _rigidBody.AddTorque(Vector3.right * UnityEngine.Random.Range(2, 10), ForceMode.Impulse);

        yield return null;

        float timer = 0;
        while (!_rigidBody.IsSleeping() && timer < 10)
        {
            yield return new WaitForEndOfFrame();
            timer += Time.deltaTime;
        }

        yield return null;

        callback.Invoke(GetDiceValue());
    }

    private int GetDiceValue()
    {
        for (int index = 0; index < _diceFaceDirections.Count; index++)
        {
            Vector3 dir = transform.TransformDirection(_diceFaceDirections[index]).normalized;

            // Offset origin slightly to avoid starting inside collider
            Vector3 origin = transform.position + dir * 0.01f;

            if (Physics.Raycast(origin, dir, out RaycastHit hit, 10f, _boardMask))
            {
                // Optionally check if the hit normal is downward (ensure ray hit ground)
                if (Vector3.Dot(hit.normal, Vector3.up) > 0.5f)
                {
                    return index + 1;
                }
            }
        }

        Debug.LogError("Invalid Die Config");
        return 0;
    }
}
