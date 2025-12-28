using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderService : ISceneLoader
{
    public async Task LoadSceneAsync(EGameState scene, LoadSceneMode mode)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(scene.ToString(), mode);

        while (!op.isDone)
            await Task.Yield();
    }

    public async Task UnloadSceneAsync(EGameState scene)
    {
        if (!SceneManager.GetSceneByName(scene.ToString()).isLoaded)
            return;

        AsyncOperation op = SceneManager.UnloadSceneAsync(scene.ToString());

        while (!op.isDone)
            await Task.Yield();
    }
    
    
    
    
}
