using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementHelper : MonoBehaviour
{
    public List<Transform> positions;
    
    public float duration = 1.0f;

    private int _index = 0;
    private Coroutine _movementCoroutine;

    public void Start()
    {
        transform.position = positions[0].transform.position;
        NextIndex();
        _movementCoroutine = StartCoroutine(StartMovement());
    }

    public void StopMovement()
    {
        if (_movementCoroutine != null)
        {
            StopCoroutine(_movementCoroutine);
            _movementCoroutine = null;
        }
    }

    private void NextIndex()
    {
        _index++;

        if (_index >= positions.Count) _index = 0;
    }

    IEnumerator StartMovement()
    {
        float time = 0;

        while (true)
        {
            var currentPosition = transform.position;

            while (time < duration)
            {
                transform.position = Vector3.Lerp(
                    currentPosition,
                    positions[_index].position,
                    time / duration
                );

                time += Time.deltaTime;
                yield return null;
            }

            transform.position = positions[_index].position;

            NextIndex();
            time = 0;

            yield return null;
        }

    }

}
