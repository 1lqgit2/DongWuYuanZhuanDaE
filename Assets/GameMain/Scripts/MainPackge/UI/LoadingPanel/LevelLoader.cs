using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TandTBrothers.Utils;
public class LevelLoader : SingletonMono<LevelLoader>
{
    [SerializeField] LoadingControll loadingControll;
    [Header("MODE DEVERLOPER")]
    public bool isModeTest;
    bool _isFirstTime;
    public void Start()
    {
        StartLoadOpenApp();
        IronSourceManager.Instance.Init();
    }

    public void StartLoadOpenApp()
    {
        if (ConstrainsProperty.Level <= 2)
        {
            LoadGamePlay(true);
            Debug.Log("KIEM TRA LAN 6");
        }
        else
        {
            LoadGameMenu(true);
        }
        if (isModeTest)
        {
            ConstrainsProperty.ModelTest = 1;
        }
        else
        {
            ConstrainsProperty.ModelTest = 0;
        }
    }

    // ConstrainsProperty.Level
    public void LoadGameMenu(bool isMenu = false)
    {
        loadingControll.gameObject.SetActive(true);
        if (isMenu)
        {
            SoundManager.Instance.StopBGM();
        }
        StartCoroutine(LoadYourAsyncSceneMainMenu(isMenu));

    }




    public void LoadGamePlay(bool isGamePlay = false)
    {
        Debug.Log("KIEM TRA LAN 4");
        loadingControll.gameObject.SetActive(true);
        if (isGamePlay)
        {
            SoundManager.Instance.StopBGM();
        }
        StartCoroutine(LoadYourAsyncSceneGamePlay(isGamePlay));

    }

    public void LoadGameZoo(bool isGameZoo = false)
    {
        // CommonUI.Instance.HideMainHomeUi();
        loadingControll.gameObject.SetActive(true);
        if (isGameZoo)
        {
            SoundManager.Instance.StopBGM();
        }
        StartCoroutine(LoadYourAsyncSceneZoo(isGameZoo));

    }

    public void RestartGame()
    {
        StartCoroutine(LoadYourAsyncSceneRestart());
    }

    IEnumerator LoadYourAsyncSceneRestart()
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            loadingControll.SetFillLoading(asyncLoad.progress);
            yield return null;
        }
        yield return new WaitForSeconds(.2f);
        loadingControll.gameObject.SetActive(false);

    }

    IEnumerator LoadYourAsyncSceneGamePlay(bool isGamePlay = false)
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.    
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Level" + ConstrainsProperty.Level);
        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            loadingControll.SetFillLoading(asyncLoad.progress);
            yield return null;
        }
        yield return new WaitForSeconds(.3f);
        loadingControll.gameObject.SetActive(false);

    }



    IEnumerator LoadYourAsyncSceneMainMenu(bool isMenu = false)
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.
        loadingControll.SetFillLoading(.2f);
        if (!_isFirstTime)
        {
            yield return new WaitForSeconds(RemoteConfig.Instance.TimeWaitLoadingFirstTime / 2f);
            loadingControll.SetFillLoading(.4f);
            yield return new WaitForSeconds(RemoteConfig.Instance.TimeWaitLoadingFirstTime / 2f);
            loadingControll.SetFillLoading(.5f);
        }

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("MainMenu");

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            loadingControll.SetFillLoading(asyncLoad.progress / 2f + .5f);
            yield return null;
        }
        yield return new WaitForSeconds(.5f);
        loadingControll.gameObject.SetActive(false);
        if (isMenu)
        {
            // CommonUI.Instance.SetupSceneMenu();
        }
        // 原 Google Mobile Ads 开屏广告（App Open）已随 AdMob 一起移除
        _isFirstTime = true;
    }

    IEnumerator LoadYourAsyncSceneZoo(bool isZoo = false)
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("ZooBuildScene");

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            loadingControll.SetFillLoading(asyncLoad.progress);
            yield return null;
        }
        yield return new WaitForSeconds(.2f);
        loadingControll.gameObject.SetActive(false);
        /*  if (isZoo)
          {            
              CommonUI.Instance.ShowMyInfo();
          }*/
    }



}
