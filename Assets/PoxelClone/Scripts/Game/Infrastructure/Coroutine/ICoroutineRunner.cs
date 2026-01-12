using System.Collections;
using UnityEngine;


public interface ICoroutineRunner
{
    void StartCoroutine(IEnumerator coroutine);
}

