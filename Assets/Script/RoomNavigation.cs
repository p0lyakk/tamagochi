using UnityEngine;

public class RoomNavigation : MonoBehaviour
{
    [Header("Настройки навигации")]
    public RectTransform container;   // Объект RoomContainer
    public float smoothSpeed = 10f;  // Скорость перемещения
    public int roomWidth = 1080;     // Ширина одной комнаты (проверь в инспекторе)
    public int totalRooms = 3;       // Всего комнат

    private int currentRoomIndex = 0;
    private Vector3 targetPosition;
    private float lastClickTime;     // Для защиты от двойного нажатия

    void Start()
    {
        // Если забыла перетащить контейнер, скрипт попытается найти его сам
        if (container == null)
            container = GetComponent<RectTransform>();

        targetPosition = container.anchoredPosition;
    }

    void Update()
    {
        // Плавное движение контейнера к цели
        container.anchoredPosition = Vector3.Lerp(container.anchoredPosition, targetPosition, Time.deltaTime * smoothSpeed);
    }

    // Метод для кнопки "Вправо"
    public void NextRoom()
    {
        // Защита: нельзя нажимать чаще чем раз в 0.3 секунды
        if (Time.time - lastClickTime < 0.3f) return;

        if (currentRoomIndex < totalRooms - 1)
        {
            currentRoomIndex++;
            lastClickTime = Time.time;
            UpdateTarget();
            Debug.Log("Переход в комнату №" + currentRoomIndex);
        }
    }

    // Метод для кнопки "Влево"
    public void PrevRoom()
    {
        if (Time.time - lastClickTime < 0.3f) return;

        if (currentRoomIndex > 0)
        {
            currentRoomIndex--;
            lastClickTime = Time.time;
            UpdateTarget();
            Debug.Log("Переход в комнату №" + currentRoomIndex);
        }
    }

    void UpdateTarget()
    {
        // Рассчитываем позицию: индекс умножаем на ширину (с минусом)
        targetPosition = new Vector2(-currentRoomIndex * roomWidth, 0);
    }
}