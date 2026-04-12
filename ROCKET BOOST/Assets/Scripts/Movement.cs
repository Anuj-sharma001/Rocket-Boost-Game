using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
public class Movement : MonoBehaviour
{
    [SerializeField] float rotation_strength = 100f;
    [SerializeField] InputAction thurst;
    [SerializeField] InputAction rotate;
    [SerializeField] float thurst_strength;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem boostParticles;
    [SerializeField] ParticleSystem RightParticles;
    [SerializeField] ParticleSystem LeftParticles;
    AudioSource audioSource;

    Rigidbody rb;
    private void Start() 
    {
        rb = GetComponent<Rigidbody>();   
        audioSource = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        thurst.Enable();
        rotate.Enable();
    }
    private void FixedUpdate(){
        Thurstpress();
        Rotationpress();
    }

    private void Thurstpress() 
    {
        if (thurst.IsPressed())
        {
            StartThurst();
        }
        else
        {
            audioSource.Stop();
            boostParticles.Stop();
        }
    }

    private void StartThurst()
    {
        rb.AddRelativeForce(Vector3.up * thurst_strength * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngine);
        }
        if (!boostParticles.isPlaying)
        {
            boostParticles.Play();
        }
    }

    private void Rotationpress()
    {
        float rotationInput = rotate.ReadValue<float>();
        if (rotationInput < 0)
        {
            LeftRotation();
        }
        else if (rotationInput > 0)
        {
            RightRotation();
        }
        else
        {
            RightParticles.Stop();
            LeftParticles.Stop();
        }
    }

    private void RightRotation()
    {
        ApplyRotation(-rotation_strength);
        if (!RightParticles.isPlaying)
        {
            RightParticles.Play();
            LeftParticles.Stop();
        }
    }

    private void LeftRotation()
    {
        ApplyRotation(rotation_strength);
        if (!LeftParticles.isPlaying)
        {
            LeftParticles.Play();
            RightParticles.Stop();
        }
    }

    private void ApplyRotation(float rotationInput)
    {
        rb.freezeRotation = true; // freezing rotation so we can manually rotate
        transform.Rotate(Vector3.forward * rotationInput * Time.fixedDeltaTime);
        rb.freezeRotation = false; // unfreezing rotation so the physics system can take over
    }
}
