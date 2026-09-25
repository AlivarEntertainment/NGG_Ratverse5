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
    // ===== ЦВЕТА ДЛЯ РАСПОЗНАВАНИЯ =====
    public enum TargetColor
    {
        Red,    // красный
        Blue,   // синий
        Green   // зелёный
    }

    [Header("Превью камеры")]
    public RawImage previewImage;
    public Button captureButton;

    [Header("Снимок")]
    public RawImage snapshotImage;
    public TextMeshProUGUI resultText;
    public QuestTaker questTaker;
    public EnterBabaYaga enterBabaYaga;

    [Header("GiveCARD")]
    public PlayerMovement playerMovement;
    public CardData cardData;
    public Card CardPrefab;
    private float _growDuration = 0.5f;
    private float _finalCardScale = 0.75f;

    // ===== ОБЛАСТЬ АНАЛИЗА (доли от размера previewImage) =====
    [Header("Область анализа (доли 0-1)")]
    [Tooltip("Левая граница (0 = левый край, 1 = правый)")]
    [Range(0f, 1f)]
    public float areaLeft = 0.25f;
    
    [Tooltip("Правая граница (0 = левый край, 1 = правый)")]
    [Range(0f, 1f)]
    public float areaRight = 0.75f;
    
    [Tooltip("Нижняя граница (0 = низ, 1 = верх)")]
    [Range(0f, 1f)]
    public float areaBottom = 0.25f;
    
    [Tooltip("Верхняя граница (0 = низ, 1 = верх)")]
    [Range(0f, 1f)]
    public float areaTop = 0.75f;
    
    // Порог — доля подходящих пикселей внутри рамки для успеха
    [Range(0f, 1f)]
    public float successThreshold = 0.3f;

    // ===== ВНУТРЕННИЕ ПЕРЕМЕННЫЕ =====
    private WebCamTexture webcamTexture;
    private Texture2D capturedPhoto;
    private bool isCameraReady = false;
    private bool isCapturing = false;
    private TargetColor currentTargetColor;

    void Start()
    {
        captureButton.onClick.AddListener(OnCaptureButton);
        ChooseRandomTargetColor();
        StartCoroutine(InitializeCamera());
    }

    // ========== СЛУЧАЙНЫЙ ВЫБОР ЦВЕТА ==========
    private void ChooseRandomTargetColor()
    {
        System.Array values = System.Enum.GetValues(typeof(TargetColor));
        currentTargetColor = (TargetColor)values.GetValue(Random.Range(0, values.Length));

        string colorName = currentTargetColor switch
        {
            TargetColor.Red => "красный",
            TargetColor.Blue => "синий",
            TargetColor.Green => "зелёный",
            _ => "цвет"
        };

        Debug.Log($"[WebcamTask] Цель: {colorName}");
        if (resultText != null)
            resultText.text = $"Сфотографируй <color={colorName.ToLower()}>{colorName}</color> цвет в центре!";
    }

    // ========== ИНИЦИАЛИЗАЦИЯ КАМЕРЫ ==========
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
        foreach (var res in GetSupportedResolutions())
        {
            webcamTexture = new WebCamTexture(backCamName, res.width, res.height, 30);
            previewImage.texture = webcamTexture;
            webcamTexture.Play();

            float waitTime = 0f;
            while (!webcamTexture.didUpdateThisFrame && waitTime < 3f)
            {
                yield return new WaitForEndOfFrame();
                waitTime += Time.deltaTime;
            }

            if (webcamTexture.didUpdateThisFrame && webcamTexture.width > 16 && webcamTexture.height > 16)
            {
                success = true;
                Debug.Log($"Камера запущена: {webcamTexture.width}x{webcamTexture.height}");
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
            Debug.LogError("Не удалось запустить камеру!");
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

    // ========== ЗАХВАТ ФОТО ==========
    IEnumerator CapturePhotoCoroutine()
    {
        isCapturing = true;
        captureButton.interactable = false;

        float timeout = 2f;
        while (!webcamTexture.didUpdateThisFrame && timeout > 0)
        {
            yield return new WaitForEndOfFrame();
            timeout -= Time.deltaTime;
        }

        bool captureSuccess = false;
        if (webcamTexture.didUpdateThisFrame)
        {
            try
            {
                // ===== АНАЛИЗ СЫРОГО КАДРА (до поворота) =====
                bool analysisSuccess = AnalyzeWebcamTexture();

                // Получаем сырые пиксели
                Color[] rawPixels = webcamTexture.GetPixels();
                Texture2D rawTex = new Texture2D(webcamTexture.width, webcamTexture.height, TextureFormat.RGB24, false);
                rawTex.SetPixels(rawPixels);
                rawTex.Apply();

                int rotation = webcamTexture.videoRotationAngle;
                bool mirrored = webcamTexture.videoVerticallyMirrored;

                capturedPhoto = ApplyRotationAndMirror(rawTex, rotation, mirrored);

                if (capturedPhoto != null && capturedPhoto.width > 0 && capturedPhoto.height > 0)
                {
                    captureSuccess = true;
                    Debug.Log($"Кадр захвачен. Поворот: {rotation}, зерк.: {mirrored}");

                    string path = Path.Combine(Application.persistentDataPath, "snapshot.png");
                    File.WriteAllBytes(path, capturedPhoto.EncodeToPNG());

                    // Показываем снимок
                    snapshotImage.texture = capturedPhoto;
                    snapshotImage.gameObject.SetActive(true);

                    if (analysisSuccess)
                    {
                        Debug.Log("Игрок молодец!");
                        GiveCard();
                        questTaker.OnMinigameDone(0);
                        enterBabaYaga.Invoke("ExitBabaYaga", 4);
                    }
                    else
                    {
                        Debug.Log("Игрок врун!");
                        if (resultText != null)
                            resultText.text = "Врун! Попробуй ещё раз.";
                    }

                    // Индикатор результата поверх снимка
                    Texture2D indicatorTex = new Texture2D(1, 1);
                    indicatorTex.SetPixel(0, 0, analysisSuccess ? Color.green : Color.red);
                    indicatorTex.Apply();
                    snapshotImage.texture = indicatorTex;
                }
                else
                {
                    Debug.LogError("Некорректное изображение после преобразования");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Ошибка при захвате: " + e.Message);
            }
        }
        else
        {
            Debug.LogError("Таймаут: камера не обновилась");
            if (resultText != null) resultText.text = "Ошибка камеры. Попробуйте снова.";
        }

        if (!captureSuccess)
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

    // ========== КОРРЕКЦИЯ ПОВОРОТА ==========
    private Texture2D ApplyRotationAndMirror(Texture2D source, int rotationAngle, bool verticallyMirrored)
    {
        int w = source.width;
        int h = source.height;
        Color[] pixels = source.GetPixels();

        int newW = (rotationAngle == 90 || rotationAngle == 270) ? h : w;
        int newH = (rotationAngle == 90 || rotationAngle == 270) ? w : h;

        Color[] rotatedPixels = new Color[newW * newH];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int srcIndex = y * w + x;
                Color color = pixels[srcIndex];

                int destX = x, destY = y;
                switch (rotationAngle)
                {
                    case 90:  destX = h - 1 - y; destY = x; break;
                    case 180: destX = w - 1 - x; destY = h - 1 - y; break;
                    case 270: destX = y; destY = w - 1 - x; break;
                }

                if (verticallyMirrored) destX = newW - 1 - destX;

                if (destX >= 0 && destX < newW && destY >= 0 && destY < newH)
                    rotatedPixels[destY * newW + destX] = color;
            }
        }

        Texture2D result = new Texture2D(newW, newH, TextureFormat.RGB24, false);
        result.SetPixels(rotatedPixels);
        result.Apply();
        return result;
    }

    // ========== АНАЛИЗ WEBCAMTEXTURE (ОТНОСИТЕЛЬНО PREVIEWIMAGE) ==========
    bool AnalyzeWebcamTexture()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying)
        {
            Debug.LogWarning("Камера не активна для анализа");
            return false;
        }

        int texWidth = webcamTexture.width;
        int texHeight = webcamTexture.height;

        // Переводим доли (0-1) в пиксели
        int xMin = Mathf.RoundToInt(areaLeft * texWidth);
        int xMax = Mathf.RoundToInt(areaRight * texWidth);
        int yMin = Mathf.RoundToInt(areaBottom * texHeight);
        int yMax = Mathf.RoundToInt(areaTop * texHeight);

        // Защита от выхода за границы
        xMin = Mathf.Clamp(xMin, 0, texWidth - 1);
        xMax = Mathf.Clamp(xMax, 0, texWidth - 1);
        yMin = Mathf.Clamp(yMin, 0, texHeight - 1);
        yMax = Mathf.Clamp(yMax, 0, texHeight - 1);

        // Гарантируем, что min <= max
        if (xMin > xMax) (xMin, xMax) = (xMax, xMin);
        if (yMin > yMax) (yMin, yMax) = (yMax, yMin);

        Debug.Log($"[Анализ] Область в пикселях: ({xMin},{yMin}) - ({xMax},{yMax}), " +
                  $"размер: {xMax - xMin + 1}x{yMax - yMin + 1}, фото: {texWidth}x{texHeight}");

        if (xMin >= xMax || yMin >= yMax)
        {
            Debug.LogWarning("Область анализа пустая!");
            return false;
        }

        Color[] pixels = webcamTexture.GetPixels();
        int total = 0;
        int matches = 0;

        for (int y = yMin; y <= yMax; y++)
        {
            for (int x = xMin; x <= xMax; x++)
            {
                Color c = pixels[y * texWidth + x];
                float h, s, v;
                Color.RGBToHSV(c, out h, out s, out v);

                bool isMatch = CheckColorMatch(h, s, v);
                total++;
                if (isMatch) matches++;
            }
        }

        float ratio = total > 0 ? (float)matches / total : 0f;
        string colorName = currentTargetColor.ToString();
        Debug.Log($"{colorName} ratio в области: {ratio:P2} ({matches}/{total})");

        return ratio >= successThreshold;
    }

    // Проверка одного пикселя на соответствие целевому цвету
    private bool CheckColorMatch(float h, float s, float v)
    {
        if (s < 0.4f || v < 0.2f) return false;

        switch (currentTargetColor)
        {
            case TargetColor.Red:
                return (h < 0.05f || h > 0.95f);
            case TargetColor.Blue:
                return (h > 0.55f && h < 0.72f);
            case TargetColor.Green:
                return (h > 0.25f && h < 0.42f);
            default:
                return false;
        }
    }

    // ========== GIZMOS ДЛЯ ВИЗУАЛИЗАЦИИ ОБЛАСТИ (ОТНОСИТЕЛЬНО PREVIEWIMAGE) ==========
#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (previewImage == null) return;

        RectTransform rectTransform = previewImage.GetComponent<RectTransform>();
        if (rectTransform == null) return;

        // Получаем углы RectTransform в мировых координатах
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        // corners: [0]=нижний левый, [1]=верхний левый, [2]=верхний правый, [3]=нижний правый
        Vector3 bottomLeft = corners[0];
        Vector3 topLeft = corners[1];
        Vector3 topRight = corners[2];
        Vector3 bottomRight = corners[3];

        // ПРАВИЛЬНАЯ БИЛИНЕЙНАЯ ИНТЕРПОЛЯЦИЯ
        // Нижняя сторона
        Vector3 bottomLeftPoint = Vector3.Lerp(bottomLeft, bottomRight, areaLeft);
        Vector3 bottomRightPoint = Vector3.Lerp(bottomLeft, bottomRight, areaRight);

        // Верхняя сторона
        Vector3 topLeftPoint = Vector3.Lerp(topLeft, topRight, areaLeft);
        Vector3 topRightPoint = Vector3.Lerp(topLeft, topRight, areaRight);

        // Теперь интерполируем по Y
        Vector3 bl = Vector3.Lerp(bottomLeftPoint, topLeftPoint, areaBottom);
        Vector3 br = Vector3.Lerp(bottomRightPoint, topRightPoint, areaBottom);
        Vector3 tl = Vector3.Lerp(bottomLeftPoint, topLeftPoint, areaTop);
        Vector3 tr = Vector3.Lerp(bottomRightPoint, topRightPoint, areaTop);

        // Рисуем рамку
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(bl, br);
        Gizmos.DrawLine(br, tr);
        Gizmos.DrawLine(tr, tl);
        Gizmos.DrawLine(tl, bl);

        // Рисуем центр
        Vector3 center = (bl + br + tl + tr) / 4f;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center, 0.05f);

        // Подпись
        UnityEditor.Handles.Label(center, $"Area: {areaLeft:F2}-{areaRight:F2}, {areaBottom:F2}-{areaTop:F2}");
    }
#endif

    // ========== ОЧИСТКА РЕСУРСОВ ==========
    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
            webcamTexture.Stop();
    }

    // ========== ВЫДАЧА КАРТЫ ==========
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