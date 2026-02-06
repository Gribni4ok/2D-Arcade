using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FoxAndChiks.DataManagament
{ 
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance;
        public GameObject loadingScreen;
        public Image loadingBarFill;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        public void LoadScene(int sceneId)
        {
            StartCoroutine(LoadSceneAsync(sceneId));
        }
        IEnumerator LoadSceneAsync(int sceneId)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
            //operation.allowSceneActivation= false;
            loadingScreen.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            while (!operation.isDone)
            {
                float prograssValue = Mathf.Clamp01(operation.progress / 0.9f);
                loadingBarFill.fillAmount = prograssValue;
                yield return new WaitForSeconds(0.01f);
            }
            yield return new WaitForSeconds(0.5f);
            //operation.allowSceneActivation = true;
            loadingScreen.SetActive(false);
            loadingBarFill.fillAmount = 0;
        }
    }
}
