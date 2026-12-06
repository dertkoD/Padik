using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class SceneRestartOnDepletion : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;

        private bool restartQueued;

        private void OnEnable() => energy.OnEnergyDepleted += QueueRestart;
        private void OnDisable() => energy.OnEnergyDepleted -= QueueRestart;

        private void QueueRestart()
        {
            if (restartQueued)
                return;

            restartQueued = true;
            StartCoroutine(RestartAfterDefeat(gameObject.scene));
        }

        private IEnumerator RestartAfterDefeat(Scene scene)
        {
            // Let all defeat listeners finish before unloading their objects.
            yield return null;
            if (!scene.isLoaded)
                yield break;

#if UNITY_EDITOR
            if (scene.buildIndex < 0)
            {
                Time.timeScale = 1f;
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                    scene.path, new LoadSceneParameters(LoadSceneMode.Single));
                yield break;
            }
#endif
            if (scene.buildIndex < 0)
            {
                Debug.LogError($"Cannot restart scene '{scene.path}' without a build index.", this);
                yield break;
            }

            Time.timeScale = 1f;
            SceneManager.LoadSceneAsync(scene.buildIndex, LoadSceneMode.Single);
        }
    }
}
