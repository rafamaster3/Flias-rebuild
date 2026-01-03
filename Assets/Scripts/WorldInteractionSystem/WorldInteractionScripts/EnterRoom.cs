using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterRoom : InteractionScript
{
    [SerializeField] public string destinationSceneName;

    public override void Interact()
    {
        SceneManager.LoadScene(destinationSceneName) ;
    }

    

}
