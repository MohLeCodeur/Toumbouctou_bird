using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Player player;
    public Text scoreText;
    public GameObject playButton;
    public GameObject gameOver;
    
    private Text titleText;
    private Text subtitleText;
    private int score;
    private Camera mainCamera;
    private Image dayNightOverlay;

    private Text soundButtonText;
    private Text musicBtnText;
    private Text sfxBtnText;
    
    private GameObject settingsPanel;
    private GameObject settingsBtnObj;
    private GameObject soundBtnObj;
    private GameObject homeBtnObj;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioClip hitSound;
    private AudioClip scoreSound;
    private AudioClip musicSound;

    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private bool isGameOverState = false;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        
        // Auto-assign references if they are not set in the inspector
        if (player == null)
        {
            player = FindAnyObjectByType<Player>();
        }
        
        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("Score");
            if (scoreObj != null)
            {
                scoreText = scoreObj.GetComponent<Text>();
            }
        }
        
        if (playButton == null)
        {
            playButton = GameObject.Find("PlayButton");
        }
        
        if (gameOver == null)
        {
            gameOver = GameObject.Find("GameOver");
        }

        // Cache the main camera for Day/Night cycle tinting via backgroundColor
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = Color.black; // will be overridden at Play()
        }

        // Ensure gameOver is deactivated at start so it doesn't overlap the title menu
        if (gameOver != null)
        {
            gameOver.SetActive(false);
        }

        // Load separate volume settings from PlayerPrefs (default 100% volume)
        musicVolume = PlayerPrefs.GetFloat("MusicVolumeSetting", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SfxVolumeSetting", 1f);

        // Add AudioSources dynamically for music and SFX
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;

        // Try to load audio clips dynamically from Resources/Audio/
        hitSound = Resources.Load<AudioClip>("Audio/hit");
        scoreSound = Resources.Load<AudioClip>("Audio/score");
        musicSound = Resources.Load<AudioClip>("Audio/music");

        // Prepare music clip (do NOT play yet - music only starts when clicking Play)
        if (musicSource != null && musicSound != null)
        {
            musicSource.clip = musicSound;
        }

        ApplyVolumeSettings();

        // Create a Title text dynamically in the Canvas
        if (scoreText != null && titleText == null)
        {
            Transform canvasTransform = scoreText.transform.parent;

            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(canvasTransform, false);
            
            titleText = titleObj.AddComponent<Text>();
            titleText.font = scoreText.font;
            titleText.fontSize = 75;
            titleText.color = new Color(0.98f, 0.62f, 0.18f); // Beautiful desert orange/gold
            titleText.text = "Tombouctou Bird";
            titleText.alignment = TextAnchor.MiddleCenter;
            
            Outline outline = titleObj.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.6f);
            outline.effectDistance = new Vector2(4f, -4f);
            
            RectTransform rect = titleObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, 120f);
            rect.sizeDelta = new Vector2(600, 150);
            
            // Subtitle child - placed directly under the canvas to be controlled independently
            GameObject subtitleObj = new GameObject("SubtitleText");
            subtitleObj.transform.SetParent(canvasTransform, false);
            
            subtitleText = subtitleObj.AddComponent<Text>();
            subtitleText.font = scoreText.font;
            subtitleText.fontSize = 26;
            subtitleText.color = new Color(0.95f, 0.85f, 0.7f); // Sand color
            subtitleText.text = "L'envol du faucon dans le désert\nMEILLEUR : " + PlayerPrefs.GetInt("HighScore", 0);
            subtitleText.alignment = TextAnchor.MiddleCenter;
            
            Outline subOutline = subtitleObj.AddComponent<Outline>();
            subOutline.effectColor = new Color(0f, 0f, 0f, 0.5f);
            subOutline.effectDistance = new Vector2(2f, -2f);
            
            RectTransform subRect = subtitleObj.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0.5f, 0.5f);
            subRect.anchorMax = new Vector2(0.5f, 0.5f);
            subRect.anchoredPosition = new Vector2(0f, 40f); // Default placement for menu
            subRect.sizeDelta = new Vector2(500, 80);

            // Create settings button "⚙️"
            settingsBtnObj = CreateIconButton(canvasTransform, "SettingsButton", "⚙️", new Vector2(0f, 1f), new Vector2(50f, -50f), new Vector2(60f, 60f), () => ToggleSettingsPanel(true));

            // Create sound toggle button "🔊"
            soundBtnObj = CreateIconButton(canvasTransform, "SoundButton", (musicVolume > 0f || sfxVolume > 0f) ? "🔊" : "🔇", new Vector2(1f, 1f), new Vector2(-50f, -50f), new Vector2(60f, 60f), ToggleSound);
            soundButtonText = soundBtnObj.GetComponentInChildren<Text>();

            // Create Home Button dynamically
            homeBtnObj = CreateButton(canvasTransform, "HomeButton", "🏠 ACCUEIL", new Vector2(-110f, 100f), new Vector2(200f, 104f), new Color(0.72f, 0.48f, 0.22f), GoToHome);
            RectTransform homeRect = homeBtnObj.GetComponent<RectTransform>();
            homeRect.anchorMin = new Vector2(0.5f, 0f);
            homeRect.anchorMax = new Vector2(0.5f, 0f);
            homeRect.anchoredPosition = new Vector2(-110f, 100f);
            Outline homeOutline = homeBtnObj.AddComponent<Outline>();
            homeOutline.effectColor = new Color(0f, 0f, 0f, 0.5f);
            homeOutline.effectDistance = new Vector2(3f, -3f);
            homeBtnObj.SetActive(false);

            // Create Day/Night cycle overlay (full-screen semi-transparent Image, below UI buttons)
            GameObject overlayObj = new GameObject("DayNightOverlay");
            overlayObj.transform.SetParent(canvasTransform, false);
            // Place BEFORE other UI so it renders behind buttons/text
            overlayObj.transform.SetAsFirstSibling();
            RectTransform overlayRect = overlayObj.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;
            dayNightOverlay = overlayObj.AddComponent<Image>();
            dayNightOverlay.color = new Color(0f, 0f, 0f, 0f); // Fully transparent at start
            // Disable raycast so it doesn't block button clicks
            dayNightOverlay.raycastTarget = false;

            // Create Settings Overlay Panel
            settingsPanel = new GameObject("SettingsPanel");
            settingsPanel.transform.SetParent(canvasTransform, false);
            
            RectTransform panelRect = settingsPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(400, 360);
            panelRect.anchoredPosition = Vector2.zero;
            
            Image panelImg = settingsPanel.AddComponent<Image>();
            panelImg.color = new Color(0.15f, 0.12f, 0.1f, 0.96f); // Dark mud-brick style
            
            Outline panelOutline = settingsPanel.AddComponent<Outline>();
            panelOutline.effectColor = new Color(0.98f, 0.62f, 0.18f, 0.5f);
            panelOutline.effectDistance = new Vector2(3f, -3f);
            
            GameObject headerObj = new GameObject("HeaderText");
            headerObj.transform.SetParent(settingsPanel.transform, false);
            RectTransform headerRect = headerObj.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0.5f, 1f);
            headerRect.anchorMax = new Vector2(0.5f, 1f);
            headerRect.anchoredPosition = new Vector2(0f, -30f);
            headerRect.sizeDelta = new Vector2(300, 30);
            
            Text headerText = headerObj.AddComponent<Text>();
            headerText.font = scoreText.font;
            headerText.fontSize = 24;
            headerText.color = new Color(0.98f, 0.62f, 0.18f);
            headerText.text = "PARAMÈTRES";
            headerText.alignment = TextAnchor.MiddleCenter;
            
            // 1. Music volume button
            GameObject musBtnObj = CreateButton(settingsPanel.transform, "MusicVolButton", "MUSIQUE : " + Mathf.RoundToInt(musicVolume * 100f) + "%", new Vector2(0, 75), new Vector2(300, 45), new Color(0.22f, 0.48f, 0.72f), CycleMusicVolume);
            musicBtnText = musBtnObj.GetComponentInChildren<Text>();

            // 2. SFX volume button
            GameObject sfxBtnObj = CreateButton(settingsPanel.transform, "SfxVolButton", "BRUITS (SFX) : " + Mathf.RoundToInt(sfxVolume * 100f) + "%", new Vector2(0, 25), new Vector2(300, 45), new Color(0.22f, 0.48f, 0.72f), CycleSfxVolume);
            sfxBtnText = sfxBtnObj.GetComponentInChildren<Text>();

            // 3. Reset High Score button
            CreateButton(settingsPanel.transform, "ResetButton", "EFFACER LE RECORD", new Vector2(0, -25), new Vector2(300, 45), new Color(0.7f, 0.2f, 0.2f), ResetHighScore);
            
            // 4. Quit button
            CreateButton(settingsPanel.transform, "QuitButton", "QUITTER LE JEU", new Vector2(0, -75), new Vector2(300, 45), new Color(0.6f, 0.1f, 0.1f), QuitGame);

            // 5. Return button
            CreateButton(settingsPanel.transform, "CloseButton", "RETOUR", new Vector2(0, -125), new Vector2(300, 45), new Color(0.35f, 0.35f, 0.35f), () => ToggleSettingsPanel(false));
            
            settingsPanel.SetActive(false);
        }
        
        // Register the onClick listener for the play button programmatically
        if (playButton != null)
        {
            Button btn = playButton.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(Play);
            }
        }
        
        Pause();
    }

    private GameObject CreateButton(Transform parent, string name, string text, Vector2 anchoredPos, Vector2 size, Color bgColor, UnityEngine.Events.UnityAction onClickAction)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        
        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;
        
        Image img = btnObj.AddComponent<Image>();
        img.color = bgColor;
        
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(onClickAction);
        
        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        
        Text txt = txtObj.AddComponent<Text>();
        txt.font = scoreText.font;
        txt.fontSize = 18;
        txt.color = Color.white;
        txt.text = text;
        txt.alignment = TextAnchor.MiddleCenter;
        
        return btnObj;
    }

    private GameObject CreateIconButton(Transform parent, string name, string text, Vector2 anchor, Vector2 anchoredPos, Vector2 size, UnityEngine.Events.UnityAction onClickAction)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        
        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;
        
        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0); // Transparent raycast block
        
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(onClickAction);
        
        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        
        Text txt = txtObj.AddComponent<Text>();
        txt.font = scoreText.font;
        txt.fontSize = 32;
        txt.color = Color.white;
        txt.text = text;
        txt.alignment = TextAnchor.MiddleCenter;
        
        Outline outline = txtObj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.6f);
        outline.effectDistance = new Vector2(2f, -2f);
        
        return btnObj;
    }

    public void ApplyVolumeSettings()
    {
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }

    public void CycleMusicVolume()
    {
        if (musicVolume >= 0.9f) musicVolume = 0f;
        else if (musicVolume <= 0.05f) musicVolume = 0.25f;
        else if (musicVolume <= 0.3f) musicVolume = 0.5f;
        else if (musicVolume <= 0.6f) musicVolume = 0.75f;
        else musicVolume = 1f;

        PlayerPrefs.SetFloat("MusicVolumeSetting", musicVolume);
        PlayerPrefs.Save();

        ApplyVolumeSettings();
        UpdateVolumeUI();
    }

    public void CycleSfxVolume()
    {
        if (sfxVolume >= 0.9f) sfxVolume = 0f;
        else if (sfxVolume <= 0.05f) sfxVolume = 0.25f;
        else if (sfxVolume <= 0.3f) sfxVolume = 0.5f;
        else if (sfxVolume <= 0.6f) sfxVolume = 0.75f;
        else sfxVolume = 1f;

        PlayerPrefs.SetFloat("SfxVolumeSetting", sfxVolume);
        PlayerPrefs.Save();

        ApplyVolumeSettings();
        UpdateVolumeUI();
    }

    public float GetSfxVolume()
    {
        return sfxVolume;
    }

    public void ToggleSound()
    {
        if (musicVolume > 0f || sfxVolume > 0f)
        {
            musicVolume = 0f;
            sfxVolume = 0f;
        }
        else
        {
            musicVolume = PlayerPrefs.GetFloat("MusicVolumeSetting", 1f);
            sfxVolume = PlayerPrefs.GetFloat("SfxVolumeSetting", 1f);
            if (musicVolume <= 0f && sfxVolume <= 0f)
            {
                musicVolume = 1f;
                sfxVolume = 1f;
            }
        }
        ApplyVolumeSettings();
        UpdateVolumeUI();
    }

    private void UpdateVolumeUI()
    {
        if (soundButtonText != null)
        {
            soundButtonText.text = (musicVolume > 0f || sfxVolume > 0f) ? "🔊" : "🔇";
        }
        if (musicBtnText != null)
        {
            musicBtnText.text = "MUSIQUE : " + Mathf.RoundToInt(musicVolume * 100f) + "%";
        }
        if (sfxBtnText != null)
        {
            sfxBtnText.text = "BRUITS (SFX) : " + Mathf.RoundToInt(sfxVolume * 100f) + "%";
        }
    }

    public void ToggleSettingsPanel(bool active)
    {
        if (settingsPanel != null)
        {
            if (active)
            {
                // Save state before opening settings panel
                isGameOverState = gameOver != null && gameOver.activeSelf;
            }
            
            settingsPanel.SetActive(active);
            
            if (active)
            {
                // Hide all overlays when settings open
                if (playButton != null) playButton.SetActive(false);
                if (gameOver != null) gameOver.SetActive(false);
                if (titleText != null) titleText.gameObject.SetActive(false);
                if (subtitleText != null) subtitleText.gameObject.SetActive(false);
                if (settingsBtnObj != null) settingsBtnObj.SetActive(false);
                if (soundBtnObj != null) soundBtnObj.SetActive(false);
                if (homeBtnObj != null) homeBtnObj.SetActive(false);
            }
            else
            {
                StartCoroutine(RestoreUIWithDelay());
            }
        }
    }

    private System.Collections.IEnumerator RestoreUIWithDelay()
    {
        yield return null; // Wait for the end of the frame/next frame to consume any clicks
        
        // Restore layout buttons
        if (settingsBtnObj != null) settingsBtnObj.SetActive(true);
        if (soundBtnObj != null) soundBtnObj.SetActive(true);
        
        if (isGameOverState)
        {
            // Restore Game Over UI
            if (gameOver != null) gameOver.SetActive(true);
            if (homeBtnObj != null) homeBtnObj.SetActive(true);
            if (playButton != null)
            {
                playButton.SetActive(true);
                RectTransform playRect = playButton.GetComponent<RectTransform>();
                playRect.anchoredPosition = new Vector2(110f, 100f);
            }
            if (subtitleText != null)
            {
                subtitleText.gameObject.SetActive(true);
                int currentBest = PlayerPrefs.GetInt("HighScore", 0);
                subtitleText.text = "MEILLEUR SCORE : " + currentBest + "\nSCORE ACTUEL : " + score;
                RectTransform subRect = subtitleText.GetComponent<RectTransform>();
                subRect.anchoredPosition = new Vector2(0f, -60f);
            }
        }
        else
        {
            // Restore Start Menu UI
            if (gameOver != null) gameOver.SetActive(false);
            if (homeBtnObj != null) homeBtnObj.SetActive(false);
            if (titleText != null) titleText.gameObject.SetActive(true);
            if (playButton != null)
            {
                playButton.SetActive(true);
                RectTransform playRect = playButton.GetComponent<RectTransform>();
                playRect.anchoredPosition = new Vector2(0f, 100f);
            }
            if (subtitleText != null)
            {
                subtitleText.gameObject.SetActive(true);
                int currentBest = PlayerPrefs.GetInt("HighScore", 0);
                subtitleText.text = "L'envol du faucon dans le désert\nMEILLEUR : " + currentBest;
                RectTransform subRect = subtitleText.GetComponent<RectTransform>();
                subRect.anchoredPosition = new Vector2(0f, 40f);
            }
        }
    }

    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey("HighScore");
        PlayerPrefs.Save();
        UpdateScoreDisplay();
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    private void UpdateScoreDisplay()
    {
        int currentBest = PlayerPrefs.GetInt("HighScore", 0);
        if (subtitleText != null)
        {
            if (gameOver != null && gameOver.activeSelf)
            {
                subtitleText.text = "MEILLEUR SCORE : " + currentBest + "\nSCORE ACTUEL : " + score;
            }
            else
            {
                subtitleText.text = "L'envol du faucon dans le désert\nMEILLEUR : " + currentBest;
            }
        }
    }

    public void GoToHome()
    {
        if (gameOver != null)
        {
            gameOver.SetActive(false);
        }
        if (homeBtnObj != null)
        {
            homeBtnObj.SetActive(false);
        }
        
        // Stop music if returning to home menu (main menu should have no music)
        if (musicSource != null)
        {
            musicSource.Stop();
        }
        
        Pause();
    }

    public void Play()
    {
        score = 0;
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        if (playButton != null)
        {
            playButton.SetActive(false);
            
            // Reset play button to center position for starting menu next time
            RectTransform playRect = playButton.GetComponent<RectTransform>();
            playRect.anchoredPosition = new Vector2(0f, 100f);
        }
        if (gameOver != null)
        {
            gameOver.SetActive(false);
        }
        if (titleText != null)
        {
            titleText.gameObject.SetActive(false);
        }
        if (subtitleText != null)
        {
            subtitleText.gameObject.SetActive(false);
        }
        if (settingsBtnObj != null)
        {
            settingsBtnObj.SetActive(false);
        }
        if (soundBtnObj != null)
        {
            soundBtnObj.SetActive(false);
        }
        if (homeBtnObj != null)
        {
            homeBtnObj.SetActive(false);
        }
        
        // Play/Reset background music (only starts when play is clicked)
        if (musicSource != null && musicSound != null)
        {
            musicSource.Play();
        }

        // Reset day/night overlay to transparent (daytime)
        SetBackgroundTint(new Color(0f, 0f, 0f, 0f));

        Time.timeScale = 1f;
        if (player != null)
        {
            player.enabled = true;
        }
        Pipes[] pipes = FindObjectsByType<Pipes>();
        for (int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        if (player != null)
        {
            player.enabled = false;
        }
        if (titleText != null)
        {
            titleText.gameObject.SetActive(gameOver == null || !gameOver.activeSelf);
        }
        if (subtitleText != null)
        {
            subtitleText.gameObject.SetActive(true);
            
            // Adapt subtitle text and position for start menu
            int currentBest = PlayerPrefs.GetInt("HighScore", 0);
            subtitleText.text = "L'envol du faucon dans le désert\nMEILLEUR : " + currentBest;
            
            RectTransform subRect = subtitleText.GetComponent<RectTransform>();
            subRect.anchoredPosition = new Vector2(0f, 40f);
        }
        if (playButton != null)
        {
            playButton.SetActive(true);
            
            // Center play button on home screen
            RectTransform playRect = playButton.GetComponent<RectTransform>();
            playRect.anchoredPosition = new Vector2(0f, 100f);
        }
        if (settingsBtnObj != null)
        {
            settingsBtnObj.SetActive(true);
        }
        if (soundBtnObj != null)
        {
            soundBtnObj.SetActive(true);
        }
        if (homeBtnObj != null)
        {
            homeBtnObj.SetActive(false); // Hide home button on start menu
        }
        UpdateVolumeUI(); // make sure setting button texts are synchronized on display
    }

    public void GameOver()
    {
        if (gameOver != null)
        {
            gameOver.SetActive(true);
        }
        if (playButton != null)
        {
            playButton.SetActive(true);
            
            // Shift play button to the right to make room for home button
            RectTransform playRect = playButton.GetComponent<RectTransform>();
            playRect.anchoredPosition = new Vector2(110f, 100f);
        }
        if (settingsBtnObj != null)
        {
            settingsBtnObj.SetActive(true);
        }
        if (soundBtnObj != null)
        {
            soundBtnObj.SetActive(true);
        }
        if (homeBtnObj != null)
        {
            homeBtnObj.SetActive(true); // Show home button on GameOver
        }

        // Save High Score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }

        // Display scores in dynamic center subtitle on game over
        if (subtitleText != null)
        {
            subtitleText.gameObject.SetActive(true);
            int currentBest = PlayerPrefs.GetInt("HighScore", 0);
            subtitleText.text = "MEILLEUR SCORE : " + currentBest + "\nSCORE ACTUEL : " + score;
            
            RectTransform subRect = subtitleText.GetComponent<RectTransform>();
            subRect.anchoredPosition = new Vector2(0f, -60f); // Positioned between GameOver logo and buttons
        }

        // Stop main music and play hit sound effect
        if (musicSource != null)
        {
            musicSource.Stop();
        }
        if (sfxSource != null && hitSound != null)
        {
            sfxSource.PlayOneShot(hitSound);
        }

        // Freeze game elements immediately
        Time.timeScale = 0f;
        if (player != null)
        {
            player.enabled = false;
        }

        // Trigger camera shake effect
        StartCoroutine(CameraShake(0.2f, 0.15f));
    }

    private System.Collections.IEnumerator CameraShake(float duration, float magnitude)
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Vector3 originalPos = new Vector3(0, 0, -10);
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                
                mainCam.transform.position = new Vector3(x, y, originalPos.z);
                
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            mainCam.transform.position = originalPos;
        }
    }

    public void IncreaseScore()
    {
        score++;
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        
        // Play score sound effect
        if (sfxSource != null && scoreSound != null)
        {
            sfxSource.PlayOneShot(scoreSound);
        }
    }

    public int GetScore()
    {
        return score;
    }

    private void SetBackgroundTint(Color color)
    {
        if (dayNightOverlay != null)
        {
            dayNightOverlay.color = color;
        }
    }

    private Color GetBackgroundTint()
    {
        if (dayNightOverlay != null)
        {
            return dayNightOverlay.color;
        }
        return new Color(0f, 0f, 0f, 0f);
    }

    private void Update()
    {
        // Day/Night Cycle based on Score
        if (dayNightOverlay != null && Time.timeScale > 0f)
        {
            Color targetColor;

            if (score >= 25)
            {
                // Aube / Lever de soleil (chaud orangé, semi-transparent)
                targetColor = new Color(0.99f, 0.45f, 0.0f, 0.45f);
            }
            else if (score >= 15)
            {
                // Nuit profonde (bleu nuit indigo)
                targetColor = new Color(0.0f, 0.0f, 0.12f, 0.72f);
            }
            else if (score >= 5)
            {
                // Crépuscule (violet poussiéreux)
                targetColor = new Color(0.18f, 0.0f, 0.28f, 0.55f);
            }
            else
            {
                // Journée (transparent - décor normal visible)
                targetColor = new Color(0f, 0f, 0f, 0f);
            }

            Color currentColor = GetBackgroundTint();
            Color nextColor = Color.Lerp(currentColor, targetColor, 2f * Time.deltaTime);
            SetBackgroundTint(nextColor);
        }
    }
}
