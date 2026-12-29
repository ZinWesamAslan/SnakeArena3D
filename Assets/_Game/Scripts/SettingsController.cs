using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Text;
using TMPro; 

public class SettingsController : MonoBehaviour
{
    private const int MaxNameLength = 14;

    [Header("UI - Player 1")]
    [SerializeField] private TMP_InputField p1NameInput;
    [SerializeField] private Image p1SnakePreview;
    [SerializeField] private Button[] p1ColorButtons;
    [SerializeField] private Color[] p1AvailableColors = new Color[]
    {
        Color.green, Color.red, Color.cyan, Color.yellow, Color.magenta
    };
    [SerializeField] private TMP_InputField p1CustomHexInput;

    [Header("UI - Player 2")]
    [SerializeField] private TMP_InputField p2NameInput;
    [SerializeField] private Image p2SnakePreview;
    [SerializeField] private Button[] p2ColorButtons;
    [SerializeField] private Color[] p2AvailableColors = new Color[]
    {
        Color.blue, Color.red, new Color(1f, 0.5f, 0f, 1f), Color.yellow, Color.white
    };
    [SerializeField] private TMP_InputField p2CustomHexInput;

    [Header("Navigation")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private const string P1NameKey = "P1_Name";
    private const string P2NameKey = "P2_Name";
    private const string P1ColorKey = "P1_Color";
    private const string P2ColorKey = "P2_Color";

    private Color p1SelectedColor;
    private Color p2SelectedColor;

    private void Start()
    {
        ConfigureNameInput(p1NameInput, P1NameKey, "Player 1");
        ConfigureNameInput(p2NameInput, P2NameKey, "Player 2");

        p1SelectedColor = LoadColor(P1ColorKey, Color.green);
        p2SelectedColor = LoadColor(P2ColorKey, Color.blue);

        if (p1CustomHexInput != null)
            p1CustomHexInput.text = "#" + ColorUtility.ToHtmlStringRGB(p1SelectedColor);
        if (p2CustomHexInput != null)
            p2CustomHexInput.text = "#" + ColorUtility.ToHtmlStringRGB(p2SelectedColor);

        UpdatePreviews();

        SetupColorButtons(p1ColorButtons, p1AvailableColors, true);
        SetupColorButtons(p2ColorButtons, p2AvailableColors, false);

        BindCustomHexInput(p1CustomHexInput, true);
        BindCustomHexInput(p2CustomHexInput, false);
    }

    private void ConfigureNameInput(TMP_InputField input, string key, string fallback)
    {
        if (input == null)
        {
            return;
        }

        input.characterLimit = MaxNameLength;
        string saved = FilterEnglishAscii(PlayerPrefs.GetString(key, fallback));
        if (string.IsNullOrEmpty(saved))
        {
            saved = fallback;
        }
        input.text = saved;
    }

    private void SetupColorButtons(Button[] buttons, Color[] colors, bool isPlayer1)
    {
        if (buttons == null || colors == null) return;

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null || i >= colors.Length) continue;

            Color btnColor = colors[i];
            if (buttons[i].image != null)
                buttons[i].image.color = btnColor;

            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(delegate
            {
                if (isPlayer1)
                {
                    p1SelectedColor = btnColor;
                    if (p1CustomHexInput != null)
                        p1CustomHexInput.text = "#" + ColorUtility.ToHtmlStringRGB(btnColor);
                }
                else
                {
                    p2SelectedColor = btnColor;
                    if (p2CustomHexInput != null)
                        p2CustomHexInput.text = "#" + ColorUtility.ToHtmlStringRGB(btnColor);
                }
                UpdatePreviews();
            });
        }
    }

    private void BindCustomHexInput(TMP_InputField input, bool isPlayer1)
    {
        if (input == null) return;

        input.onEndEdit.RemoveAllListeners();
        input.onEndEdit.AddListener(delegate(string text)
        {
            Color parsed;
            if (TryParseHex(text, out parsed))
            {
                if (isPlayer1)
                    p1SelectedColor = parsed;
                else
                    p2SelectedColor = parsed;

                UpdatePreviews();
            }
        });
    }

    private bool TryParseHex(string raw, out Color result)
    {
        result = Color.white;
        if (string.IsNullOrEmpty(raw)) return false;

        string cleaned = raw.Trim();
        if (!cleaned.StartsWith("#"))
            cleaned = "#" + cleaned;

        return ColorUtility.TryParseHtmlString(cleaned, out result);
    }

    private void UpdatePreviews()
    {
        if (p1SnakePreview != null)
            p1SnakePreview.color = p1SelectedColor;
        if (p2SnakePreview != null)
            p2SnakePreview.color = p2SelectedColor;
    }

    public void SaveAndBack()
    {
        string p1Name = p1NameInput != null ? FilterEnglishAscii(p1NameInput.text) : "Player 1";
        string p2Name = p2NameInput != null ? FilterEnglishAscii(p2NameInput.text) : "Player 2";

        if (string.IsNullOrEmpty(p1Name)) p1Name = "Player 1";
        if (string.IsNullOrEmpty(p2Name)) p2Name = "Player 2";

        if (p1CustomHexInput != null)
        {
            Color c1;
            if (TryParseHex(p1CustomHexInput.text, out c1)) p1SelectedColor = c1;
        }
        if (p2CustomHexInput != null)
        {
            Color c2;
            if (TryParseHex(p2CustomHexInput.text, out c2)) p2SelectedColor = c2;
        }

        PlayerPrefs.SetString(P1NameKey, p1Name);
        PlayerPrefs.SetString(P2NameKey, p2Name);

        SaveColor(P1ColorKey, p1SelectedColor);
        SaveColor(P2ColorKey, p2SelectedColor);
        PlayerPrefs.Save();

        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }

    public void BackWithoutSaving()
    {
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }

    private void SaveColor(string key, Color color)
    {
        PlayerPrefs.SetString(key, "#" + ColorUtility.ToHtmlStringRGBA(color));
    }

    private Color LoadColor(string key, Color defaultColor)
    {
        string hex = PlayerPrefs.GetString(key, "");
        Color parsed;
        if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out parsed))
            return parsed;
        return defaultColor;
    }

    private string FilterEnglishAscii(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;

        StringBuilder sb = new StringBuilder(MaxNameLength);
        for (int i = 0; i < raw.Length && sb.Length < MaxNameLength; i++)
        {
            char c = raw[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == ' ' || c == '_' || c == '-')
                sb.Append(c);
        }
        return sb.ToString().Trim();
    }
}
