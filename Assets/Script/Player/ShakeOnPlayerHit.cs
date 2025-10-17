using UnityEngine;
using Unity.Cinemachine;

public class ShakeOnPlayerHit : MonoBehaviour
{
    public static ShakeOnPlayerHit Instance { get; private set; }
    private CinemachineCamera _cinemachineCamera;
    private CinemachineBasicMultiChannelPerlin _perlin;
    private float _shakeTimer;

    private void Awake()
    {
        Instance = this;
        _cinemachineCamera = GetComponent<CinemachineCamera>();

        // Получаем компонент Noise
        _perlin = _cinemachineCamera.GetCinemachineComponent(CinemachineCore.Stage.Noise)
                  as CinemachineBasicMultiChannelPerlin;

        if (_perlin == null)
        {
            Debug.LogError("CinemachineBasicMultiChannelPerlin component is missing!");
        }
    }

    private void Update()
    {
        if (_shakeTimer > 0)
        {
            _shakeTimer -= Time.deltaTime;
            if (_shakeTimer <= 0f)
            {
                StopShake();
            }
        }
    }

    public void ShakeIfPlayer(float intensity, float time)
    {
        if (_perlin != null)
        {
            _perlin.AmplitudeGain = intensity;
            _shakeTimer = time;
        }
    }

    private void StopShake()
    {
        if (_perlin != null)
        {
            _perlin.AmplitudeGain = 0f;
        }
    }
}
