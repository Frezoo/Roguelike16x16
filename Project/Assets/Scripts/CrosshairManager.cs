using UnityEngine;

public class CrosshairManager : MonoBehaviour
{
    private Vector2 cursorPosition;
    [SerializeField] private Transform crosshair; // Сам объект прицела

    // Настройки покачивания (вращение)
    [SerializeField] private float wobbleAngle = 2f;        // Максимальный угол поворота (в градусах)
    [SerializeField] private float wobbleSpeed = 2f;        // Скорость покачивания

    // Настройки масштаба при ПКМ
    [SerializeField] private float attackScale = 1.4f;
    [SerializeField] private float returnSpeed = 10f;

    private float currentScale = 1f;
    private bool isAttacking = false;

    void Start()
    {
        Cursor.visible = false;
        currentScale = 0.55f;
    }

    void Update()
    {
        // Обновляем позицию прицела под курсор
        cursorPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        crosshair.position = Vector2.Lerp(crosshair.position,cursorPosition,Time.deltaTime * 30);

        // === Покачивание ВОКРУГ ОСИ (вращение по Z) ===
        float wobble = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAngle;
        crosshair.localRotation = Quaternion.Euler(0, 0, wobble);

        // === Обработка ПКМ — увеличение масштаба ===
        if (Input.GetMouseButtonDown(0))
        {
            isAttacking = true;
            currentScale = attackScale;
        }

        // Плавное возвращение масштаба
        if (isAttacking)
        {
            currentScale = Mathf.Lerp(currentScale, 0.55f, returnSpeed * Time.deltaTime);
            if (Mathf.Approximately(currentScale, 0.55f))
            {
                isAttacking = false;
            }
        }

        crosshair.localScale = Vector3.one * currentScale;
    }
}