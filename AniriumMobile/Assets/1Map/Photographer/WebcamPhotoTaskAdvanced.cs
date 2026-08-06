using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using Mirror;
using TMPro;
using DG.Tweening;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class WebcamPhotoTaskAdvanced : MonoBehaviour
{
    [Header("Превью камеры")]
    public RawImage previewImage;
    public Button captureButton;
    
    [Header("Снимок")]
    public RawImage snapshotImage;     // показывает последний снимок или индикатор
    public TextMeshProUGUI resultText;
    public QuestTaker questTaker;
    public EnterBabaYaga enterBabaYaga;
    [Header("GiveCARD")]
    public PlayerMovement playerMovement;
    public CardData cardData;
    public Card CardPrefab;
    private float _growDuration = 0.5f;
    private float _finalCardScale = 0.75f;

    private WebCamTexture webcamTexture;
    private Texture2D capturedPhoto;
    private bool isCameraReady = false;
    private bool isCapturing = false;

    void Start()
    {
        captureButton.onClick.AddListener(OnCaptureButton);
        StartCoroutine(InitializeCamera());
    }

    // ========== ИНИЦИАЛИЗАЦИЯ С ПЕРЕБОРОМ РАЗРЕШЕНИЙ ==========
    IEnumerator InitializeCamera()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Permission.RequestUserPermission(Permission.Camera);
            yield return new WaitForSeconds(0.5f);
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Debug.LogError("Нет разрешения на камеру!");
            captureButton.interactable = false;
            yield break;
        }
#endif

        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("Нет камеры!");
            captureButton.interactable = false;
            yield break;
        }

        // Выбираем заднюю камеру
        string backCamName = null;
        foreach (WebCamDevice device in WebCamTexture.devices)
        {
            if (!device.isFrontFacing)
            {
                backCamName = device.name;
                break;
            }
        }
        if (string.IsNullOrEmpty(backCamName) && WebCamTexture.devices.Length > 0)
            backCamName = WebCamTexture.devices[0].name;

        bool success = false;
        // Пробуем разрешения от большего к меньшему
        foreach (var res in GetSupportedResolutions())
        {
            webcamTexture = new WebCamTexture(backCamName, res.width, res.height, 30);
            previewImage.texture = webcamTexture;
            webcamTexture.Play();

            // Ждём первый кадр (до 3 сек)
            float waitTime = 0f;
            while (!webcamTexture.didUpdateThisFrame && waitTime < 3f)
            {
                yield return new WaitForEndOfFrame();
                waitTime += Time.deltaTime;
            }

            if (webcamTexture.didUpdateThisFrame && webcamTexture.width > 16 && webcamTexture.height > 16)
            {
                success = true;
                Debug.Log($"Камера запущена с разрешением {webcamTexture.width}x{webcamTexture.height}");
                break;
            }
            else
            {
                webcamTexture.Stop();
                webcamTexture = null;
            }
        }

        if (!success)
        {
            Debug.LogError("Не удалось запустить камеру ни с одним разрешением!");
            captureButton.interactable = false;
        }
        else
        {
            isCameraReady = true;
            captureButton.interactable = true;
        }
    }

    private List<(int width, int height)> GetSupportedResolutions()
    {
        // Список приоритетных разрешений (от большего к меньшему)
        return new List<(int, int)>
        {
            (1920, 1080), (1280, 720), (960, 540), (640, 480), (480, 320), (320, 240)
        };
    }

    // ========== ОБРАБОТЧИК КНОПКИ ==========
    private void OnCaptureButton()
    {
        if (isCapturing || !isCameraReady || webcamTexture == null || !webcamTexture.isPlaying)
        {
            Debug.LogWarning("Камера не готова или уже идёт съёмка");
            return;
        }
        StartCoroutine(CapturePhotoCoroutine());
    }

    // ========== АСИНХРОННЫЙ ЗАХВАТ С КОРРЕКЦИЕЙ ПОВОРОТА ==========
    IEnumerator CapturePhotoCoroutine()
    {
        isCapturing = true;
        captureButton.interactable = false;

        // Ждём свежий кадр (до 2 сек)
        float timeout = 2f;
        while (!webcamTexture.didUpdateThisFrame && timeout > 0)
        {
            yield return new WaitForEndOfFrame();
            timeout -= Time.deltaTime;
        }

        bool success = false;
        if (webcamTexture.didUpdateThisFrame)
        {
            try
            {
                // 1. Получаем сырые пиксели
                Color[] rawPixels = webcamTexture.GetPixels();
                Texture2D rawTex = new Texture2D(webcamTexture.width, webcamTexture.height, TextureFormat.RGB24, false);
                rawTex.SetPixels(rawPixels);
                rawTex.Apply();

                // 2. Узнаём ориентацию (поворот и зеркалирование)
                int rotation = webcamTexture.videoRotationAngle;       // 0, 90, 180, 270
                bool mirrored = webcamTexture.videoVerticallyMirrored; // true для фронтальной камеры

                // 3. Применяем коррекцию
                capturedPhoto = ApplyRotationAndMirror(rawTex, rotation, mirrored);

                // 4. Проверяем результат
                if (capturedPhoto != null && capturedPhoto.width > 0 && capturedPhoto.height > 0)
                {
                    success = true;
                    Debug.Log($"Кадр захвачен. Поворот: {rotation}, зеркалирование: {mirrored}");

                    // Сохраняем фото в постоянное хранилище
                    string path = Path.Combine(Application.persistentDataPath, "snapshot.png");
                    File.WriteAllBytes(path, capturedPhoto.EncodeToPNG());
                    Debug.Log("Фото сохранено: " + path);

                    // Показываем снимок в окошке
                    snapshotImage.texture = capturedPhoto;
                    snapshotImage.gameObject.SetActive(true);

                    // Зелёный индикатор успеха (поверх снимка или вместо него – по желанию)
                    Texture2D greenTex = new Texture2D(1, 1);
                    greenTex.SetPixel(0, 0, Color.green);
                    greenTex.Apply();
                    snapshotImage.texture = greenTex; // теперь окошко зелёное

                    // Анализ
                    Analyze(capturedPhoto);
                }
                else
                {
                    Debug.LogError("Некорректное изображение после преобразования");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Ошибка при захвате/преобразовании: " + e.Message);
            }
        }
        else
        {
            Debug.LogError("Таймаут: камера не обновилась");
            resultText.text = "Ошибка камеры. Попробуйте снова.";
        }

        // Если не удалось – красный индикатор
        if (!success)
        {
            Texture2D redTex = new Texture2D(1, 1);
            redTex.SetPixel(0, 0, Color.red);
            redTex.Apply();
            snapshotImage.texture = redTex;
            snapshotImage.gameObject.SetActive(true);
        }

        isCapturing = false;
        captureButton.interactable = true;
    }

    // ========== КОРРЕКЦИЯ ПОВОРОТА И ЗЕРКАЛИРОВАНИЯ ==========
    private Texture2D ApplyRotationAndMirror(Texture2D source, int rotationAngle, bool verticallyMirrored)
    {
        int w = source.width;
        int h = source.height;
        Color[] pixels = source.GetPixels();

        // Определяем новые размеры после поворота
        int newW = (rotationAngle == 90 || rotationAngle == 270) ? h : w;
        int newH = (rotationAngle == 90 || rotationAngle == 270) ? w : h;

        Color[] rotatedPixels = new Color[newW * newH];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int srcIndex = y * w + x;
                Color color = pixels[srcIndex];

                // Поворот
                int destX = x, destY = y;
                switch (rotationAngle)
                {
                    case 90:
                        destX = h - 1 - y;
                        destY = x;
                        break;
                    case 180:
                        destX = w - 1 - x;
                        destY = h - 1 - y;
                        break;
                    case 270:
                        destX = y;
                        destY = w - 1 - x;
                        break;
                    default: // 0°
                        break;
                }

                // Зеркалирование (для фронтальной камеры)
                if (verticallyMirrored)
                {
                    destX = newW - 1 - destX;
                }

                // Защита от выхода за границы
                if (destX >= 0 && destX < newW && destY >= 0 && destY < newH)
                {
                    rotatedPixels[destY * newW + destX] = color;
                }
            }
        }

        Texture2D result = new Texture2D(newW, newH, TextureFormat.RGB24, false);
        result.SetPixels(rotatedPixels);
        result.Apply();
        return result;
    }

    // ========== АНАЛИЗ (БЕЗ ИЗМЕНЕНИЙ) ==========
    void Analyze(Texture2D photo)
    {
        Color[] px = photo.GetPixels();
        int total = px.Length;
        int reds = 0;
        foreach (Color c in px)
        {
            float h, s, v;
            Color.RGBToHSV(c, out h, out s, out v);
            if ((h < 0.05f || h > 0.95f) && s > 0.4f && v > 0.2f)
                reds++;
        }
        float ratio = (float)reds / total;
        Debug.Log($"Red ratio: {ratio:P2}");
        if (ratio > 0.3f)
        {
            Debug.Log("игрок молодец");
            GiveCard();
            questTaker.OnMinigameDone(0);
            enterBabaYaga.Invoke("ExitBabaYaga", 4);
        }
        else
        {
            Debug.Log("игрок врун!");
            resultText.text = "Врун! Попробуй ещё раз.";
        }
    }

    // ========== ОЧИСТКА РЕСУРСОВ ==========
    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
            webcamTexture.Stop();
    }

    // ========== ВЫДАЧА КАРТЫ (ОРИГИНАЛ) ==========
    public void GiveCard()
    {
        playerMovement = NetworkClient.localPlayer.gameObject.GetComponent<PlayerMovement>();
        Card NewCard = Instantiate(CardPrefab);
        GameObject cardObj = NewCard.gameObject;
        GameObject Parent = playerMovement._hand.testSystem.deckLayer.gameObject;
        cardObj.transform.SetParent(Parent.transform);
        playerMovement._hand.testSystem.deckLayer.CardsInDeck.Add(NewCard);
        NewCard.transform.localScale = Vector2.zero;
        NewCard.transform.DOScale(Vector2.one * _finalCardScale, _growDuration);
        NewCard.Setup(cardData, null);
        StartCoroutine(playerMovement._hand.AddCard(NewCard));
    }
}