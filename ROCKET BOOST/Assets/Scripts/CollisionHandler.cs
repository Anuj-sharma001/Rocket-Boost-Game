using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float LevelloadDelay = 2f;
    [SerializeField] AudioClip collisonSound;
    [SerializeField] AudioClip finishSound;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] ParticleSystem sucessParticles;
    AudioSource audioSource;
    bool isControlable = true;
    bool iscollidable = true;
    private void Start() 
    {
        audioSource = GetComponent<AudioSource>();   
    }
        
    private void OnCollisionEnter(Collision other) 
    {
        if (!isControlable || !iscollidable) { return; }
       switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("This is a friendly thing");
                break;
            case "Finish":
                nextlevelload();
                break;
            default:
                collisionhappens();
                break;
        }
        
        
    }
    void collisionhappens()
    {
        isControlable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(collisonSound);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel",LevelloadDelay);
        crashParticles.Play();
        
    }
    
    void nextlevelload()
    {
        isControlable = false;
        audioSource.Stop();
        //add the sfx and particle effect here
        audioSource.PlayOneShot(finishSound);
        GetComponent<Movement>().enabled = false;
        Invoke("nextLevel",LevelloadDelay);
        sucessParticles.Play();
    }
    void ReloadLevel()
        {
            int currentscene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentscene);
        }
    
    void nextLevel()
    {
        int currentscene = SceneManager.GetActiveScene().buildIndex;
        int nextscence = currentscene +1;
        if (nextscence == SceneManager.sceneCountInBuildSettings)
        {
            nextscence=0;
        }
        SceneManager.LoadScene(nextscence);

        
    }
}
