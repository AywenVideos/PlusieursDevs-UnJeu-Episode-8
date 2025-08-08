using System;
using UnityEngine;
using UnityEngine.UI;

public class GameboyBattery : GameEventManager
{
    [Header("GameEvents")]
    [SerializeField] private GameEvent Gameboy_OnBatteryFull;

    [SerializeField] private GameEvent Gameboy_OnBatteryNull;


    [Header("Sprites")]
    [SerializeField] private Sprite BatteryFull;

    [SerializeField] private Sprite BatteryMid;
    [SerializeField] private Sprite BatteryLow;

    [Header("ImageRenderer")]
    [SerializeField] private Image BatteryRenderer;

    [SerializeField] private Image      BatteryShadowRenderer;
    [SerializeField] private GameObject BatteryNullObject;


    [Header("Settings")]
    [SerializeField] private float batteryDiminuationFactor = 80.0f;

    [SerializeField] private GameboySelection GameboySelection;
    [SerializeField] private float            _batteryLevel = 1000;

    private bool _batteryEnabled = true;

    //GAME EVENTS
    private Action<GameEventParam> ActionOnBatteryFull => OnBatteryFull;

    private void OnBatteryFull(GameEventParam param)
    {
        RestartGameBoy();
    }

    protected override void InitEvents()
    {
        Events.Add(Gameboy_OnBatteryFull, ActionOnBatteryFull);
    }

    private void Update()
    {
        UpdateBatteryDiminution();
        UpdateBatteryLevel();
    }

    private void UpdateBatteryDiminution()
    {
        if (PlayerInventory.Instance.ItemIndex == 0) return;
        if (_batteryLevel <= 0) return;
        
        _batteryLevel -= Time.deltaTime * batteryDiminuationFactor;
        if (_batteryLevel > 0) return;
        
        _batteryLevel   = 0;
        _batteryEnabled = false;
        ShutdownGameBoy();
    }

    private void UpdateBatteryLevel()
    {
        switch (_batteryLevel)
        {
            case > 600 when BatteryRenderer.sprite == BatteryFull:
                return;
            case > 600:
                SetBatteryIcon(BatteryFull);
                break;
            case < 600 and > 300 when BatteryRenderer.sprite == BatteryMid:
                return;
            case < 600 and > 300:
                SetBatteryIcon(BatteryMid);
                break;
            default:
            {
                if (BatteryRenderer.sprite == BatteryLow) return;
                SetBatteryIcon(BatteryLow);
                break;
            }
        }
    }


    private void SetBatteryIcon(Sprite batterySprite)
    {
        if (batterySprite == null) return;
        BatteryRenderer.sprite       = batterySprite;
        BatteryShadowRenderer.sprite = batterySprite;
    }


    public void ShutdownGameBoy()
    {
        GameboySelection.GetBackToMenu(false);
        SetBatteryIcon(null);
        BatteryNullObject.SetActive(true);
        foreach (var icon in GameboySelection.Icons)
        {
            icon.gameObject.SetActive(false);
        }

        Gameboy_OnBatteryNull.Invoke(null);
    }


    private void RestartGameBoy()
    {
        SetBatteryIcon(BatteryFull);
        _batteryEnabled = true;
        _batteryLevel   = 1000;
        BatteryNullObject.SetActive(false);
        GameboySelection.CanChangeScreen = true;
        GameboySelection.CanSelect       = true;
        foreach (var icon in GameboySelection.Icons)
        {
            icon.gameObject.SetActive(true);
        }
    }
}