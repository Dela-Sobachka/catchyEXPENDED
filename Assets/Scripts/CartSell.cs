using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CartSell : MonoBehaviour
{
    public int currentCartValue = 0;
    public int maxCapacity = 8;
    public bool isShielded = false;

    private SpriteRenderer spriteRenderer;

    void Start()
    {

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ActivateShield(float duration)
    {
        if (!isShielded)
        {
            StartCoroutine(ShieldRoutine(duration));
        }
    }

    IEnumerator ShieldRoutine(float duration)
    {
        isShielded = true;
        if (spriteRenderer != null) spriteRenderer.color = Color.cyan;

        Debug.Log("Щит активирован на " + duration + " сек!");

        yield return new WaitForSeconds(duration);

        isShielded = false;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;

        Debug.Log("Щит пропал.");
    }

    [Header("Настройки визуала")]
    public GameObject visualCratePrefab; 
    public Transform cargoStackPoint;

    private List<GameObject> visualCrates = new List<GameObject>();

    public void AddValue(int amount)
    {
        currentCartValue += amount;

        if (visualCratePrefab != null && cargoStackPoint != null)
        {
            GameObject newCrate = Instantiate(visualCratePrefab, cargoStackPoint);
            newCrate.transform.localPosition = new Vector3(0, visualCrates.Count * 0.4f, 0);
            visualCrates.Add(newCrate);

            if (visualCrates.Count > maxCapacity)
            {
                Destroy(visualCrates[0]);
                visualCrates.RemoveAt(0);
                UpdateVisualPositions();
                Debug.Log("Вагонетка переполнена! Ящик выпал.");
            }
        }
    }

    public void DestroyCargo(float percentage)
    {
        int toDestroy = Mathf.Max(1, Mathf.RoundToInt(visualCrates.Count * percentage));

        for (int i = 0; i < toDestroy; i++)
        {
            if (visualCrates.Count > 0)
            {
                Destroy(visualCrates[0]);
                visualCrates.RemoveAt(0);
            }
        }
        currentCartValue = Mathf.Max(0, currentCartValue - (toDestroy * 10));
        UpdateVisualPositions();
    }

    public void ClearCart()
    {
        foreach (var crate in visualCrates) Destroy(crate);
        visualCrates.Clear();
        currentCartValue = 0;
    }

    void UpdateVisualPositions()
    {
        for (int i = 0; i < visualCrates.Count; i++)
        {
            visualCrates[i].transform.localPosition = new Vector3(0, i * 0.4f, 0);
        }
    }

    void Update()
    {
        if (!GameManager.instance.isPlaying) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentCartValue > 0)
            {
                GameManager.instance.AddCoins(currentCartValue);
                ClearCart();
            }
        }
    }
}