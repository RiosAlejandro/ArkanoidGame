using UnityEngine;
using UnityEngine.Audio;

public class BallAudio : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource platformHit;
    public AudioSource blockHit;

    public AudioMixerSnapshot background;
    public AudioMixerSnapshot effect;

    [SerializeField] private float snapshotReturnTime = 0.1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Platform"))
        {
            //Debug.Log("Funciona plataforma!!!!");
            platformHit.pitch = Random.Range(0.95f, 1.05f);
            platformHit.Play();
            //Debug.Log(effect);
            TriggerEffectSnapshots();
        }
        else if(collision.gameObject.CompareTag("Block"))
        {
            //Debug.Log("Funciona bloque!!!!");
            blockHit.pitch = Random.Range(0.9f, 1.1f);
            blockHit.Play();
            //Debug.Log(blockHit);
            TriggerEffectSnapshots();
        }
    }

    void TriggerEffectSnapshots()
    {
        effect.TransitionTo(0.01f);
        background.TransitionTo(snapshotReturnTime);
    }
}
