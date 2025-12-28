

using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public interface ISceneLoader 
{
    Task LoadSceneAsync(EGameState scene, LoadSceneMode mode);
    Task UnloadSceneAsync(EGameState scene);
}
