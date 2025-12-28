

using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderViewModel 
{
    private readonly ISceneLoader _sceneLoader;

    public float Progress { get; private set; }

    public event Action<float> OnProgressChanged;
    public event Action OnLoadingCompleted;

    public SceneLoaderViewModel(ISceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    public async Task LoadGameFlowAsync(EGameState targetScene)
    {
        Progress = 0;
        OnProgressChanged?.Invoke(Progress);

        // 1. Load Loading Scene
        await _sceneLoader.LoadSceneAsync(EGameState.Loading, LoadSceneMode.Additive);
        Progress = 0.2f;
        OnProgressChanged?.Invoke(Progress);

        // 2. Load target scene
        await _sceneLoader.LoadSceneAsync(targetScene, LoadSceneMode.Additive);
        Progress = 0.8f;
        OnProgressChanged?.Invoke(Progress);

        // 3. Unload Loading
        await _sceneLoader.UnloadSceneAsync(EGameState.Loading);
        Progress = 1f;
        OnProgressChanged?.Invoke(Progress);

        OnLoadingCompleted?.Invoke();
    }
}
