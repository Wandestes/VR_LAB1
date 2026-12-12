using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AssemblyPartController : MonoBehaviour
{
    [Header("Assembly Settings")]
    [SerializeField] private Transform snapPoint;
    [SerializeField] private float snapDistance = 0.25f;

    [Header("Visual Feedback")]
    [SerializeField] private Renderer slotRenderer;
    [SerializeField] private Color placedColor = Color.green;

    [Header("Status")]
    [SerializeField] private TMP_Text statusText;

    private Rigidbody rb;
    private Material slotMaterial;
    private Color originalColor;

    private bool isPlaced;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (slotRenderer != null)
        {
            slotMaterial = slotRenderer.material;
            originalColor = slotMaterial.color;
        }
    }

    public void OnGrabbed()
    {
        // Завжди повертаємо нормальну фізику при захопленні
        rb.isKinematic = false;
        rb.useGravity = true;

        if (!isPlaced)
            return;

        isPlaced = false;

        transform.SetParent(null, true);

        if (slotMaterial != null)
            slotMaterial.color = originalColor;

        if (statusText != null)
            statusText.text = "Деталь демонтовано!";
    }

    public void OnReleased()
    {
        if (snapPoint == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            snapPoint.position
        );

        if (distance <= snapDistance)
        {
            PlacePart();
        }
        else
        {
            // Якщо не потрапили в зону снапу — деталь має вільно падати
            if (!isPlaced)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }

            if (statusText != null)
                statusText.text = "Розмістіть деталь ближче до паза.";
        }
    }

    private void PlacePart()
    {
        transform.SetParent(snapPoint.parent, true);

        transform.SetPositionAndRotation(
            snapPoint.position,
            snapPoint.rotation
        );

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.Sleep();

        isPlaced = true;

        if (slotMaterial != null)
            slotMaterial.color = placedColor;

        if (statusText != null)
            statusText.text = "Деталь успішно встановлена!";
    }
}