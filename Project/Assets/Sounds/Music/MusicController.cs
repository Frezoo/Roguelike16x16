using UnityEngine;

public class MusicController : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip regularMusic;
    [SerializeField] private AudioClip battleMusic;
    void Start()
    {
        musicSource.clip = regularMusic;
    }
    public void SetBattleMusic()
    {
        musicSource.clip = battleMusic;
    }
    public void SetRegularMusic()
    {
        musicSource.clip = regularMusic;
    }

}
