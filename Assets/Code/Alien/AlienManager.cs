using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class AlienManager : MonoBehaviour
{
    private Controls _input;
    private GameManager _manager;
    [SerializeField]private Transform parent;
    [SerializeField]private Player _player;

    private GameObject world;
    private Collider2D worldCollier;

    [SerializeField]private float costMultiplier = 1.25f;
    
    [Header("Agent")]
    [SerializeField]private GameObject agentPrefab;
    [SerializeField]private int agentCost = 20;
    [SerializeField]private TextMeshProUGUI agentCostText;
    
    [Header("UFO")]
    [SerializeField]private GameObject UFOPrefab;
    [SerializeField]private int UFOCost = 50;
    [SerializeField]private TextMeshProUGUI UFOCostText;
    
    [Header("Player")]
    [SerializeField] private float radiusMultiplier;
    [SerializeField] private float radiusLimit;
    [SerializeField] private float scaleLimit;
    [SerializeField] private int radiusCost = 100;
    [SerializeField] private TextMeshProUGUI radiusCostText;

    private void Awake()
    {
        _input = new Controls();
        world = GameObject.FindWithTag("World");
        worldCollier = world.GetComponentInChildren<Collider2D>();
        
        UpdateCostText(agentCostText, agentCost);
        UpdateCostText(radiusCostText, radiusCost);
        UpdateCostText(UFOCostText, UFOCost);
    }

    private void OnEnable()
    {
        _input.Enable();
        _input.Cheats.GetAgent.performed += BuyAgent;
    }

    private void OnDisable()
    {
        _input.Disable();
        _input.Cheats.GetAgent.performed -= BuyAgent;
    }
    
    private bool CanAfford(int cost) => GameManager.Instance.abducted >= cost;
    private void Buy(int alienCost) => GameManager.Instance.RemoveAbducted(alienCost);

    private void BuyAgent(InputAction.CallbackContext context)
    {
        TryBuyAndSpawn(agentPrefab, ref agentCost, agentCostText);
    }
    public void BuyAgent()
    {
        TryBuyAndSpawn(agentPrefab, ref agentCost, agentCostText);
    }

    public void BuyRadius()
    {
        if (GameManager.Instance.abducted < radiusCost) return;
        _player.IncreaseRadius(radiusMultiplier, radiusLimit, scaleLimit);
        Buy(radiusCost);
        radiusCost = Inflate(radiusCost);
        UpdateCostText(radiusCostText, radiusCost);
    }

    public void BuyUFO()
    {
        TryBuyAndSpawn(UFOPrefab, ref UFOCost, UFOCostText);
    }

    private void TryBuyAndSpawn(GameObject prefab, ref int cost, TextMeshProUGUI costText)
    {
        if (!CanAfford(cost)) return;
        
        Buy(cost);
        Instantiate(prefab, RandomPointInBounds(worldCollier.bounds), quaternion.identity, parent);
        cost = Inflate(cost);
        UpdateCostText(costText, cost);
    }

    private int Inflate(int cost)
    {
        return (int)(cost * costMultiplier);
    }
    private Vector3 RandomPointInBounds(Bounds bounds)
    {
        float minX = bounds.size.x * -0.3f;
        float minY = bounds.size.y * -0.4f;

        return gameObject.transform.TransformPoint(
            new Vector2(
                Random.Range(minX, -minX),
                Random.Range(minY, -minY)
            )
        );
    }

    private void UpdateCostText(TextMeshProUGUI tmpCost, int actualCost)
    {
        tmpCost.text = $"{actualCost}";
    }
}
