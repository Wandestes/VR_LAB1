using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public class TableObjectPlacer : MonoBehaviour
{
    private const string AnchorKey =
        "Lab6_SpatialAnchorUuid";

    [Header("Object Settings")]
    [SerializeField]
    private GameObject objectPrefab;

    [SerializeField]
    private float surfaceOffset = 0.05f;

    [Header("Status")]
    [SerializeField]
    private TMP_Text statusText;

    private GameObject spawnedObject;
    private OVRSpatialAnchor currentAnchor;

    private void Start()
    {
        StartCoroutine(Initialize());
    }

    private IEnumerator Initialize()
    {
        while (MRUK.Instance == null)
        {
            yield return null;
        }

        MRUK.Instance.RegisterSceneLoadedCallback(
            OnSceneLoaded
        );
    }

    private void OnSceneLoaded()
    {
        if (PlayerPrefs.HasKey(AnchorKey))
        {
            RestoreSavedAnchor();
        }
        else
        {
            PlaceObjectOnTable();
        }
    }


    private async void PlaceObjectOnTable()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        if (room == null)
        {
            SetStatus("Кімната не знайдена.");
            return;
        }

        MRUKAnchor table = room.FindLargestSurface(
            MRUKAnchor.SceneLabels.TABLE
        );

        if (table == null)
        {
            SetStatus("Не знайдено поверхню столу.");
            return;
        }

        Vector3 normal =
            table.transform.forward.normalized;

        Vector3 position =
            table.transform.position +
            normal * surfaceOffset;

        Quaternion rotation =
            Quaternion.FromToRotation(
                Vector3.up,
                normal
            );

        spawnedObject = Instantiate(
            objectPrefab,
            position,
            rotation
        );

        currentAnchor =
            spawnedObject.GetComponent<OVRSpatialAnchor>();

        if (currentAnchor == null)
        {
            SetStatus(
                "ПОМИЛКА: OVRSpatialAnchor відсутній у Prefab!"
            );
            return;
        }

        SetStatus("Створення просторового якоря...");

        Debug.Log("Anchor creation started.");

        bool created =
            await currentAnchor.WhenCreatedAsync();

        if (currentAnchor == null)
        {
            SetStatus("Компонент якоря було видалено!");
            Debug.LogError("OVRSpatialAnchor was destroyed.");
            return;
        }

        if (!created)
        {
            SetStatus("Не вдалося створити просторовий якір!");

            Debug.LogError(
                "Spatial Anchor creation failed."
            );

            return;
        }

        SetStatus(
            "ЯКІР СТВОРЕНО!\n" +
            "Очікування локалізації..."
        );

        Debug.Log(
            "Anchor created: " + currentAnchor.Uuid
        );

        bool localized =
            await currentAnchor.WhenLocalizedAsync();

        if (currentAnchor == null)
            return;

        if (!localized)
        {
            SetStatus("Якір створено, але локалізація не вдалася.");
            return;
        }

        SetStatus(
            "ЯКІР СТВОРЕНО ТА ЛОКАЛІЗОВАНО!\n" +
            "UUID: " + currentAnchor.Uuid +
            "\nМожна зберігати."
        );

        Debug.Log("Anchor localized successfully.");
    }



    public async void SaveCurrentAnchor()
    {
        if (currentAnchor == null)
        {
            SetStatus("Якір ще не створений!");
            return;
        }

        SetStatus("Перевірка створення якоря...");

        if (!currentAnchor.Created)
        {
            bool created =
                await currentAnchor.WhenCreatedAsync();

            if (currentAnchor == null || !created)
            {
                SetStatus("Помилка створення якоря!");
                return;
            }
        }

        SetStatus("Очікування локалізації...");

        bool localized =
            await currentAnchor.WhenLocalizedAsync();

        if (currentAnchor == null || !localized)
        {
            SetStatus("Якір не вдалося локалізувати!");
            return;
        }

        SetStatus("Збереження якоря...");

        var result =
            await currentAnchor.SaveAnchorAsync();

        if (result.Success)
        {
            PlayerPrefs.SetString(
                AnchorKey,
                currentAnchor.Uuid.ToString()
            );

            PlayerPrefs.Save();

            SetStatus(
                "ЯКІР УСПІШНО ЗБЕРЕЖЕНО!\n" +
                currentAnchor.Uuid
            );

            Debug.Log(
                "Anchor saved: " + currentAnchor.Uuid
            );
        }
        else
        {
            SetStatus(
                "Помилка збереження: " + result.Status
            );

            Debug.LogError(
                "Anchor save failed: " + result.Status
            );
        }
    }


    public async void RestoreSavedAnchor()
    {
        string savedUuid =
            PlayerPrefs.GetString(AnchorKey, "");

        if (!Guid.TryParse(savedUuid, out Guid uuid))
        {
            SetStatus("Збережений UUID не знайдено.");
            return;
        }

        SetStatus("Завантаження просторового якоря...");

        List<OVRSpatialAnchor.UnboundAnchor> anchors =
            new List<OVRSpatialAnchor.UnboundAnchor>();

        var result =
            await OVRSpatialAnchor.LoadUnboundAnchorsAsync(
                new[] { uuid },
                anchors
            );

        if (!result.Success || result.Value.Count == 0)
        {
            SetStatus(
                "Не вдалося знайти збережений якір."
            );

            Debug.LogError(
                "Anchor loading failed: " + result.Status
            );

            return;
        }

        OVRSpatialAnchor.UnboundAnchor unboundAnchor =
            result.Value[0];

        bool localized = unboundAnchor.Localized;

        if (!localized)
        {
            localized =
                await unboundAnchor.LocalizeAsync();
        }

        if (!localized)
        {
            SetStatus("Не вдалося локалізувати якір.");
            return;
        }

        if (!unboundAnchor.TryGetPose(out Pose pose))
        {
            SetStatus("Не вдалося отримати координати.");
            return;
        }

        spawnedObject = Instantiate(
            objectPrefab,
            pose.position,
            pose.rotation
        );

        currentAnchor =
            spawnedObject.GetComponent<OVRSpatialAnchor>();

        if (currentAnchor == null)
        {
            SetStatus("Prefab не містить OVRSpatialAnchor.");
            return;
        }

        unboundAnchor.BindTo(currentAnchor);

        SetStatus(
            "Об'єкт успішно відновлено!\nUUID: " +
            uuid
        );

        Debug.Log(
            "Anchor restored: " + uuid
        );
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log(message);
    }
}