using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using Mirror;
using System;
using DG.Tweening;
public class WebcamPhotoTaskAdvanced : MonoBehaviour
{
     [Header("Превью камеры")]
    public RawImage previewImage;      // большое превью
    public Button captureButton;
    
    [Header("Снимок")]
    public RawImage snapshotImage;     // маленькое окошко с последним снимком
    public Text resultText;

    private WebCamTexture webcamTexture;
    private Texture2D capturedPhoto;
    public QuestTaker questTaker;
    public EnterBabaYaga enterBabaYaga;
    [Header("GiveCARD")]
    public PlayerMovement playerMovement;
    public CardData cardData;
    public Card CardPrefab;
    private float _growDuration = 0.5f;
    private float _finalCardScale = 0.75f;
    void Start()
    {
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("Нет камеры!");
            captureButton.interactable = false;
            return;
        }
        WebCamDevice[] devices = WebCamTexture.devices;
        string backCamName = null;

        foreach (WebCamDevice device in devices)
        {
            if (!device.isFrontFacing)
            {
                backCamName = device.name;
                break;
            }
        }

        // Если задняя камера не найдена, берём первую попавшуюся
        if (string.IsNullOrEmpty(backCamName) && devices.Length > 0)
            backCamName = devices[0].name;

        webcamTexture = new WebCamTexture(backCamName);
        previewImage.texture = webcamTexture;
        webcamTexture.Play();

        captureButton.onClick.AddListener(CapturePhoto);
    }
    void CapturePhoto()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying)
            return;

        capturedPhoto = new Texture2D(webcamTexture.width, webcamTexture.height, TextureFormat.RGB24, false);
        capturedPhoto.SetPixels(webcamTexture.GetPixels());
        capturedPhoto.Apply();

        // Показываем снимок
        snapshotImage.texture = capturedPhoto;
        snapshotImage.gameObject.SetActive(true);  // если изначально скрыт

        // Сохраняем (опционально)
        string path = Path.Combine(Application.temporaryCachePath, "snapshot.png");
        File.WriteAllBytes(path, capturedPhoto.EncodeToPNG());

        // Анализ
        Analyze(capturedPhoto);
    }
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
            //resultText.text = "Молодец! Это красный!";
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
    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
            webcamTexture.Stop();
    }
    public void GiveCard()
    {   
        //card = this.transform.parent.transform.parent.GetComponent<ShopCard>();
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
