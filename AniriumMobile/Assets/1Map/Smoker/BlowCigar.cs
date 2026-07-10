using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class BlowCigar : MonoBehaviour
{

    [Header("⚙️ Настройки баланса")]
    [Range(0.01f, 1f)] public float candleThreshold = 0.12f;   // Порог для свечи
    [Range(0.01f, 1f)] public float failThreshold = 0.65f;     // Порог для проигрыша
    public float candleHoldTime = 0.6f;                         // Сколько держать громкость
    public float failHoldTime = 0.9f;                           // Сколько держать до "сдува"

    [Header("🔗 Ссылки")]
    //public Slider airSlider;
    //public Transform[] candles;
    //public GameObject character;
    //public GameObject winPanel, failPanel;

    private string micDevice;
    private AudioClip micClip;
    private float[] buffer;
    private float smoothVolume;
    public AudioSource audioSource;
    [SerializeField]private int blownCount;
    private float candleTimer, failTimer;
    public bool Makaka;
    //public Microphone.device
    /*private AudioClip micClip;
    private float[] waveData;
    private int sampleWindow = 128; // Размер окна для анализа
    public float currentVolume;     // Текущая громкость (от 0 до 1)

   /*IEnumerator Start()
    {
        // Даем игре 1 секунду на полную загрузку сцены перед запросом
        yield return new WaitForSeconds(3f);

        // Проверяем, есть ли уже авторизация
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Debug.Log("Запрашиваем доступ к микрофону...");
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
        }

        // Проверяем результат
        if (Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Debug.Log("Микрофон успешно доступен!");
        }
        else
        {
            Debug.LogError("Доступ к микрофону отклонен пользователем или ОС.");
        }
    }

    void Update()
    {
        currentVolume = GetMicVolume();
    }

    private float GetMicVolume()
    {
        int micPosition = Microphone.GetPosition(null) - sampleWindow + 1;
        if (micPosition < 0) return 0;

        // Получаем значения звуковой волны
        micClip.GetData(waveData, micPosition);

        float levelMax = 0;
        for (int i = 0; i < sampleWindow; i++)
        {
            // Берем абсолютное значение, так как волна колеблется от -1 до 1
            float wavePeak = Mathf.Abs(waveData[i]);
            if (wavePeak > levelMax)
            {
                levelMax = wavePeak;
            }
        }
        return levelMax;
    } */
   void Start()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("❌ Микрофон не найден! Проверь подключения или настройки ОС.");
            return;
        }
        else
        {   
            micDevice = Microphone.devices[1];
            // Буфер на 1 сек, looping, 44100 Гц
            micClip = Microphone.Start(micDevice, true, 100, 44100);
            while (Microphone.GetPosition(Microphone.devices[1]) > 0) 
            {
                
                    Debug.Log("Bananaananana");
                
                
                
            } 
            
            audioSource.Play();
            buffer = new float[1024];
            blownCount = 0;
            Debug.LogError("❌ Микрофонайден! Проверь подключения или настройки ОС.");
        }
        
    }

    void Update()
    {
        //if (!isPlaying) return;
        //Debug.Log(GetMicVolume());
       /* while (!(Microphone.GetPosition(Microphone.devices[0]) > 0)) 
            {
                Debug.Log("Bananaananana");
            } 
        while (!(Microphone.GetPosition(Microphone.devices[0]) < 0)) 
        {
            Debug.Log("AGAGAGAG");
        } */
        float rawVol = GetMicVolume();
        Debug.Log(rawVol);
        smoothVolume = Mathf.Lerp(smoothVolume, rawVol, 0.15f); // Сглаживание "шума"
       // airSlider.value = smoothVolume;

        // 🔥 Логика свечей
        if (smoothVolume >= candleThreshold)
        {
            candleTimer += Time.deltaTime;
            if (candleTimer >= candleHoldTime)
            {
                //ExtinguishCandle(blownCount);
                blownCount++;
                candleTimer = 0f;
            }
        }
        else candleTimer = 0f;

        // 🌪 Логика "не задув персонажа"
        if (smoothVolume >= failThreshold)
        {
            failTimer += Time.deltaTime;
            if (failTimer >= failHoldTime)
            {
                Debug.Log("Персонажа сдуло ветром! 🌬️");
                //TriggerFail("Персонажа сдуло ветром! 🌬️");
            }
        }
        else failTimer = 0f;
    }

    float GetMicVolume()
    {
        int pos = Microphone.GetPosition(micDevice);
        if (pos <= 0) return 0f;

        int start = Mathf.Max(0, pos - buffer.Length);
        micClip.GetData(buffer, start);

        float sum = 0f;
        foreach (float s in buffer) sum += s * s;
       
        return Mathf.Sqrt(sum / buffer.Length); // RMS громкость
    }

    /*void ExtinguishCandle(int index)
    {
        if (index >= candles.Length) return;
        // Отключаем пламя
        Transform flame = candles[index].Find("Flame");
        if (flame) flame.gameObject.SetActive(false);

        // Звук "пшш" (добавь AudioSource на свечу)
        AudioSource src = candles[index].GetComponent<AudioSource>();
        if (src) src.Play();

        // Проверка победы
        if (blownCount + 1 >= candles.Length) TriggerWin();
    }

    void TriggerWin()
    {
        isPlaying = false;
        Microphone.End(micDevice);
        winPanel.SetActive(true);
        // 🎉 Тут можно запустить конфетти, звуки, начислить очки
    }

    void TriggerFail(string reason)
    {
        isPlaying = false;
        Microphone.End(micDevice);
        Debug.Log(reason);
        failPanel.SetActive(true);
        // Анимация "сдувания" персонажа
        character.transform.Translate(Vector3.up * 2f);
        character.transform.Rotate(Vector3.forward * 180f);
    }

    void OnDestroy()
    {
        if (micDevice != null && Microphone.IsRecording(micDevice))
            Microphone.End(micDevice);
    }*/
}

