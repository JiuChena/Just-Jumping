using UnityEngine;
using UnityEngine.UI;

public class GamingMenuPanel : PanelBase
{
    private const string PausePlayerMovementEventName = "PausePlayerMovement";
    private const string GameStartSceneName = "Game Start";

    [Header("基础设置")]
    public Button bkButton;
    public Button exit;
    public Button resume;
    public Button set;
    [Space(10)]
    public Toggle musicToggle;
    public Slider musicSlider;
    public Toggle soundToggle;
    public Slider soundSlider;
    
    [Header("其他")]
    public AudioClip popSound;
    public AudioClip clickSound;
    
    private bool setting = false;
    
    protected override void LoadInit()
    {
        
    }

    protected override void CompomentInit()
    {
        musicToggle.isOn = AudioDataManager.Instance.Data.musicEnabled;
        musicSlider.value = AudioDataManager.Instance.Data.musicVolume;
        soundToggle.isOn = AudioDataManager.Instance.Data.soundEnabled;
        soundSlider.value = AudioDataManager.Instance.Data.soundVolume;
        
        bkButton.onClick.AddListener(() =>
        {
            if (!setting)
            {
                PanelManager.Instance.PanelDisplay<TimerPanel>("Gaming/", "Timer Panel", UILayer.Top);
                AudioManager.Instance.SetAudio(clickSound, resume.gameObject, AudioClipType.Sound);
                PanelManager.Instance.PanelHide("Gaming Menu Panel");
            }
            else
            {
                animator.SetTrigger("Menu");
                setting = false;
            }
        });
        
        exit.onClick.AddListener(() =>
        {
            AudioManager.Instance.SetAudio(clickSound, exit.gameObject, AudioClipType.Sound);
            
            Time.timeScale = 1f;
            StartMain.RequestOpenGameSelect();
            PanelManager.Instance.HidePanels("Game Panel", "Gaming Menu Panel", "Timer Panel", "Level Load Panel");
            LoadSceneManager.Instance.LoadScene(GameStartSceneName);
        });
        
        resume.onClick.AddListener(() =>
        {
            PanelManager.Instance.PanelDisplay<TimerPanel>("Gaming/", "Timer Panel", UILayer.Top);
            AudioManager.Instance.SetAudio(clickSound, resume.gameObject, AudioClipType.Sound);
            
            PanelManager.Instance.PanelHide("Gaming Menu Panel");
        });
        
        set.onClick.AddListener(() =>
        {
            //调出设置面板
            animator.SetTrigger("Set");
            AudioManager.Instance.SetAudio(clickSound, set.gameObject, AudioClipType.Sound);
            setting = true;
        });
        
        musicToggle.onValueChanged.AddListener(value =>
        {
            AudioDataManager.Instance.PushData(new AudioData { musicEnabled = value });
            AudioManager.Instance.SetAudio(popSound, musicToggle.gameObject, AudioClipType.Sound);
        });
        
        musicSlider.onValueChanged.AddListener(value =>
        {
            AudioDataManager.Instance.PushData(new AudioData { musicVolume = value });
            AudioManager.Instance.SetAudio(popSound, musicSlider.gameObject, AudioClipType.Sound);
        });
        
        soundToggle.onValueChanged.AddListener(value =>
        {
            AudioDataManager.Instance.PushData(new AudioData { soundEnabled = value });
            AudioManager.Instance.SetAudio(popSound, soundToggle.gameObject, AudioClipType.Sound);
        });
        
        soundSlider.onValueChanged.AddListener(value =>
        {
            AudioDataManager.Instance.PushData(new AudioData { soundVolume = value });
            AudioManager.Instance.SetAudio(popSound, soundSlider.gameObject, AudioClipType.Sound);
        });
    }

    protected override void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!setting)
            {
                //如果不是在设置面板直接退出
                PanelManager.Instance.PanelDisplay<TimerPanel>("Gaming/", "Timer Panel", UILayer.Top);
                
                PanelManager.Instance.PanelHide("Gaming Menu Panel");
            }
            else
            {
                //如果在设置面板则返回菜单
                animator.SetTrigger("Menu");
                setting = false;
            }
        }
    }
    
    public override void DisplayPanel()
    {
        this.transform.localPosition = Vector3.zero;
        EventCenter.Instance.SetEventTrigger("GaussianBlur", true);
        EventCenter.Instance.SetEventTrigger(PausePlayerMovementEventName);
    }

    public override void HidePanel()
    {
        EventCenter.Instance.SetEventTrigger("GaussianBlur", false);
        DestroyPanel();
    }
}
