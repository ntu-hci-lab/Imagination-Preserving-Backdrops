using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneShotSwitcher : MonoBehaviour
{
    public sceneShotManager shotManager;               // 本 sceneShotManager
    public SceneTransitionManager transitionManager;   // 本 transition 北竟
    public KeyCode switchKey = KeyCode.T;              // 箇砞 T 牟祇ち传

    private int currentSceneIndex = 0;
    private bool isTransitioning = false;

    void Update()
    {
        if (!isTransitioning && Input.GetKeyDown(switchKey))
        {
            int nextSceneIndex = (currentSceneIndex + 1) % shotManager.shots.Count;

            if (shotManager.shots.Count < 2)
            {
                Debug.LogWarning("ゲ斗ミぶㄢ辊");
                return;
            }

            StartCoroutine(StartTransition(currentSceneIndex, nextSceneIndex));
            currentSceneIndex = nextSceneIndex;
        }
    }

    private IEnumerator StartTransition(int fromIndex, int toIndex)
    {
        isTransitioning = true;

        yield return transitionManager.Transition(
            shotManager.shots[fromIndex],
            shotManager.shots[toIndex],
            shotManager.lightsToRecord,
            shotManager.materialA
        );

        isTransitioning = false;
    }
}
