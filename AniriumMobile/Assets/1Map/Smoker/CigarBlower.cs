using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CigarBlower : MonoBehaviour
{
    // Start is called before the first frame update
    [Header("ЗВУК и СМЕРТЬ")]
    public AudioClip micClip;
    public int sampleWindow = 64; // The size of the sample chunk to analyze
    private string _deviceName;
    public GameObject CigarFlame;
    public GameObject CigarSmoke;
    public int CigarHP = 90;



    [Header("Параметры покачивания")]
    [Tooltip("Максимальное смещение от начальной позиции (влево/вправо)")]
    public float swayAmplitude = 1.0f;

    [Tooltip("Время сглаживания движения к цели (чем больше, тем медленнее)")]
    public float smoothTime = 0.5f;

    [Tooltip("Минимальная задержка перед сменой направления")]
    public float minChangeDelay = 0.5f;

    [Tooltip("Максимальная задержка перед сменой направления")]
    public float maxChangeDelay = 2.0f;

    // Внутренние переменные
    private float startPosX;          // исходная X-координата
    private float targetX;            // целевая X-координата
    private float velocityX = 0f;     // текущая скорость для SmoothDamp

    [Header("Параметры вращения")]
    [Tooltip("Максимальный угол поворота в градусах (влево/вправо)")]
    public float maxAngle = 30f;

    private float currentTargetAngle;
    private float angularVelocity;
    private float currentAngularVelocity = 0f;


    void Start()
    {   
        //AudioSource audioSource = GetComponent<AudioSource>();
        micClip = Microphone.Start(Microphone.devices[0], true, 10, 44100);
        _deviceName = Microphone.devices[0];
        startPosX = CigarFlame.transform.localPosition.x;


        CigarFlame.transform.rotation = Quaternion.identity;
        // Устанавливаем первую случайную цель
        targetX = startPosX + Random.Range(-swayAmplitude, swayAmplitude);
        // Устанавливаем первый случайный угол
        currentTargetAngle = Random.Range(-maxAngle, maxAngle);
        // Запускаем корутину для периодической смены направления
        StartCoroutine(ChangeTargetRoutine());
        // Устанавливаем первый случайный угол
    }
    void FixedUpdate()
    {
            if (micClip == null) return;

        float currentLoudness = GetLoudnessFromMic();
            // Use this value to drive game mechanics (e.g., scale an object, update a UI slider)
        Debug.Log("Mic Volume: " + currentLoudness);
        if(currentLoudness >= 0.14f)
        {
            CigarHP -= 1;
        }
        if(CigarHP <= 50)
        {
            Destroy(CigarFlame);
        }
        if(CigarHP <= 0)
        {
            Destroy(CigarSmoke);
        }


        //пламя
        float newX = Mathf.SmoothDamp(CigarFlame.transform.localPosition.x, targetX, ref velocityX, smoothTime);
        CigarFlame.transform.localPosition = new Vector3(newX, CigarFlame.transform.localPosition.y, CigarFlame.transform.localPosition.z);


        float newAngle = Mathf.SmoothDampAngle(CigarFlame.transform.eulerAngles.z, currentTargetAngle, ref angularVelocity, smoothTime);
        CigarFlame.transform.rotation = Quaternion.Euler(0, 0, newAngle);
    }
    float GetLoudnessFromMic()
        {
            if (micClip == null) return 0f;

            // 1. Get the current write head position from hardware
            int micPosition = Microphone.GetPosition(_deviceName);
            
            // 2. Safely calculate the starting index 
            int startPosition = micPosition - sampleWindow;

            // FIX: If the microphone just started, we don't have enough samples yet. 
            // Wait until the buffer fills past our window size.
            if (startPosition < 0) return 0f;

            // FIX: Ensure the request doesn't overshoot the total sample length of the clip
            if (startPosition + sampleWindow > micClip.samples) return 0f;

            float[] waveData = new float[sampleWindow];
            
            try 
            {
                micClip.GetData(waveData, startPosition);
            }
            catch (System.ArgumentException ex)
            {
                // Catch-all to prevent native crashes if the hardware drops frames
                Debug.LogWarning("Microphone buffer out of sync. Skipping frame: " + ex.Message);
                return 0f;
            }

            // Compute the absolute average loudness safely
            float totalLoudness = 0f;
            for (int i = 0; i < sampleWindow; i++)
            {
                totalLoudness += Mathf.Abs(waveData[i]);
            }

            return totalLoudness / sampleWindow;
        }

        private IEnumerator ChangeTargetRoutine()
        {
            while (true)
            {
                // Ждём случайное время
                float delay = Random.Range(minChangeDelay, maxChangeDelay);
                yield return new WaitForSeconds(delay);

                // Выбираем новую случайную цель в пределах амплитуды
                targetX = startPosX + Random.Range(-swayAmplitude, swayAmplitude);
                currentTargetAngle = Random.Range(-maxAngle, maxAngle);
                
            }
        }

        // Опционально: можно обновить начальную позицию, если объект двигается извне
        public void UpdateStartPosition()
        {
            startPosX = CigarFlame.transform.localPosition.x;
        }
}