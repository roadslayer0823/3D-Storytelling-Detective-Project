using System.Collections.Generic;
using UnityEngine;

public class MaterialSpawnerManager : MonoBehaviour
{
    [Header("Material to Spawn ")]
    public List<MaterialData> materialToSpawn = new List<MaterialData>();

    [Header("Spawn Settings")]
    public int totalItemsToSpawn = 5;
    public float spawnRadiusMin = 8f;
    public float spawnRadiusMax = 25f;

    [Header("Rarity Settings")]
    public RarityWeightData rarityWeightData;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if(rarityWeightData == null)
        {
            Debug.LogWarning("No Weight Table assigned! Using default weights.");
        }

        SpawnInitialMaterials();
    }

    private void SpawnInitialMaterials()
    {
        for(int i = 0; i < totalItemsToSpawn; i++)
        {
            MaterialData selected = GetRandomMaterialByRarity();
            if(selected == null) continue;

            Vector3 spawnPos = GetRandomPositionNearPlayer();

            if(selected.pickupPrefab != null)
            {
                GameObject newItem = Instantiate(selected.pickupPrefab, spawnPos, Quaternion.identity);

                PickupItem pickup = newItem.GetComponent<PickupItem>();
                if(pickup != null) pickup.materialData = selected;

                newItem.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            }
        }
    }

    private MaterialData GetRandomMaterialByRarity()
    {
        if(materialToSpawn.Count == 0) return null;

        float totalWeight = 0f;
        Dictionary<MaterialData, float> weighted = new Dictionary<MaterialData, float>();
        
        foreach(var mat in materialToSpawn)
        {
            float weight = rarityWeightData != null ? rarityWeightData.GetWeight(mat.rarity) : 1f;
            weighted[mat] = weight;
            totalWeight += weight;
        }

        float roll = Random.Range(0f, totalWeight);
        float current = 0f;

        foreach(var kvp in weighted)
        {
            current += kvp.Value;
            if(roll <= current) return kvp.Key;
        }

        return materialToSpawn[0];
    }

    private Vector3 GetRandomPositionNearPlayer()
    {
        float angle = Random.Range(0f, Mathf.PI * 2);
        float distance = Random.Range(spawnRadiusMin, spawnRadiusMax);

        Vector3 offset = new Vector3(Mathf.Cos(angle) * distance, 5f, Mathf.Sin(angle) * distance);
        Vector3 spanwPos = player.position + offset;

        if(Physics.Raycast(spanwPos + Vector3.up * 10f, Vector3.down, out RaycastHit hit, 30f))
        {
            spanwPos = hit.point + Vector3.up * 0.5f;
        }

        return spanwPos;
    }
}
