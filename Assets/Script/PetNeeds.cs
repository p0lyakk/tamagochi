using UnityEngine;
using UnityEngine.UI;

public class PetNeeds : MonoBehaviour
{
    public Slider hungerSlider;
    public float hunger = 100f;

    [Header("Спрайты")]
    public Sprite happySprite;
    public Sprite sadSprite;
    public Sprite mouthOpenSprite;

    private Image petImage;
    private bool isMouthOpen = false;

    void Start()
    {
        petImage = GetComponent<Image>();
    }

    void Update()
    {
        hunger -= 0.5f * Time.deltaTime;
        hunger = Mathf.Clamp(hunger, 0, 100);
        if (hungerSlider != null) hungerSlider.value = hunger;

        // Принудительно ставим спрайт в зависимости от состояния
        if (isMouthOpen)
        {
            petImage.sprite = mouthOpenSprite;
        }
        else
        {
            petImage.sprite = (hunger < 50) ? sadSprite : happySprite;
        }
    }

    public void SetMouthState(bool open)
    {
        isMouthOpen = open;
    }

    public void Feed(float amount)
    {
        hunger = Mathf.Min(hunger + amount, 100);
        SetMouthState(false); // Закрываем рот после еды
    }
}