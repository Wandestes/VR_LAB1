using UnityEngine;

public class EquipmentHoverInfo : MonoBehaviour
{
    [SerializeField] private InfoCardController infoCard;

    [SerializeField] private string objectTitle;

    [TextArea]
    [SerializeField] private string objectDescription;

    public void ShowCard()
    {
        infoCard.ShowInfo(objectTitle, objectDescription);
    }

    public void HideCard()
    {
        infoCard.HideInfo();
    }
}
