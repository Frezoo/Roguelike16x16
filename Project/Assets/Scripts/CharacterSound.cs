using System.Collections;
using UnityEngine;


public class CharacterSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] swordAttackClips;
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip[] damageSounds;

    private bool isStep;

    public void PlayAttackSound()
    {
        int randomClip = Random.Range(0, swordAttackClips.Length);
        audioSource.PlayOneShot(swordAttackClips[randomClip]);

    }

    public void PlayDamageSound()
    {
        int randomClip = Random.Range(0, damageSounds.Length);
        audioSource.PlayOneShot(damageSounds[randomClip]);

    }

    public void PlayWalkSound()
    {
       if (!isStep)
        {
            StartCoroutine(PlaySoundAndWait(walkSound));
        }
        

    }

    IEnumerator PlaySoundAndWait(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
        isStep = true;
        yield return new WaitForSeconds(clip.length);
        isStep = false;
    }



}
