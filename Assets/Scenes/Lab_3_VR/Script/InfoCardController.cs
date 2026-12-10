using TMPro;
using UnityEngine;

public class InfoCardController : MonoBehaviour
{
    [SerializeField] private GameObject cardRoot;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;

    public void ShowInfo(string title, string description)
    {
        titleText.text = title;
        descriptionText.text = description;

        cardRoot.SetActive(true);
    }

    public void HideInfo()
    {
        cardRoot.SetActive(false);
    }
}