using UnityEngine;
using UnityEngine.UI;
using TMPro;

using System;
using System.IO.Ports;

public class UIManager: MonoBehaviour
{
    public GameObject mainPanel;

    public GameObject settingsPanel;
    public TMP_Dropdown portDropdown;
    public TMP_InputField baudRateInputField;
    public TMP_InputField thresholdInputField;
    public AudioClip bgmAudioClip;
    public AudioClip bellAudioClip;

    private AudioSource _as;

    private string[] _ports = Array.Empty<string>();

    void Awake()
    {
        _as = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        refreshPorts();
    }

    public void refreshPorts()
    {
        _ports = SerialPort.GetPortNames();
        Array.Sort(_ports);

        portDropdown.ClearOptions();

        if (_ports.Length == 0)
        {
            portDropdown.options.Add(new TMP_Dropdown.OptionData("no ports"));
            portDropdown.value = 0;
            portDropdown.RefreshShownValue();
            return;
        }

        foreach (var p in _ports)
        {
            portDropdown.options.Add(new TMP_Dropdown.OptionData(p));
        }

        int idx = Array.IndexOf(_ports, GameConfig.Instance.port);
        portDropdown.value = (idx >= 0) ? idx : 0;
        portDropdown.RefreshShownValue();
    }

    public void onClickStart()
    {
        _as.loop = false;
        _as.clip = bellAudioClip;

        _as.Play();

#if !UNITY_STANDALONE_OSX
        // macOS 빌드는 시리얼 통신을 지원하지 않으므로 연결 생략
        // skip the connection because the macOS build does not support serial communication
        // 빌드할 때마다 코드를 바꾸지 않기 위한 플랫폼 분기
        // platform branch to avoid changing the code for every build
        if (!SerialManagerWin64.Instance.isSerialOpened()) {
            SerialManagerWin64.Instance.openSerial();
        }
#endif
        
        mainPanel.SetActive(false);

        GameManager.Instance.gameStart();
    }

    public void onClickSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);

        refreshPorts();
    }

    public void onClickCancel()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void onClickApply()
    {
        if (_ports.Length == 0)
        {
            Debug.LogWarning("[UIManager] no ports to apply.");
        }
        else
        {
            string selectedPort = _ports[portDropdown.value];
            GameConfig.Instance.port = selectedPort;
            
            if (!string.IsNullOrEmpty(baudRateInputField.text))
            {
                GameConfig.Instance.baudRate = int.Parse(baudRateInputField.text);
            }
            
            if (!string.IsNullOrEmpty(thresholdInputField.text))
            {
                GameConfig.Instance.threshold = int.Parse(thresholdInputField.text);
            }
        }

        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void playBGM()
    {
        _as.clip = bgmAudioClip;
        _as.loop = true;

        _as.Play();
    }
}
