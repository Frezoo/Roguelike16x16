using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public CinemachineBasicMultiChannelPerlin CinemachineNoise;
    public float ShakeAmplitude;
    public float ShakeFrequency;


    public IEnumerator ShakeCamera(float Duration)
    {
        CinemachineNoise.AmplitudeGain = ShakeAmplitude;
        CinemachineNoise.FrequencyGain = ShakeFrequency;
        yield return new WaitForSeconds(Duration);
        CinemachineNoise.AmplitudeGain = 0;
        CinemachineNoise.FrequencyGain = 0;
    }
}
