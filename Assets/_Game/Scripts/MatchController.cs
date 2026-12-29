using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MatchController : MonoBehaviour
{
    [Header("UI References")] // تنظيم حقول Inspector (غير موجود كنص حرفي في الجلسات)
    [SerializeField] private GameObject gameOverPanel; // حاوية لوحة نهاية اللعبة (GameObject)[cite: 1, 9]
    [SerializeField] private TextMeshProUGUI resultText; // يقابل مرجع TextMeshProUGUI في الجلسة 4[cite: 4]

    [Header("Game References")] // تنظيم حقول Inspector (غير موجود كنص حرفي في الجلسات)
    [SerializeField] private ScoreManager scoreManager; // يقابل نمط «مدير واحد تشير إليه السكربتات» في الجلسة 5[cite: 5]
    [SerializeField] private SnakeIdentity snakeP1; // إضافة تطويرية للمشروع (هوية اللاعب 1)
    [SerializeField] private SnakeIdentity snakeP2; // إضافة تطويرية للمشروع (هوية اللاعب 2)
    [SerializeField] private float showPanelDelay = 0.6f; // إضافة تطويرية للمشروع (تأخير إظهار اللوحة)

    [Header("Audio")] // تنظيم حقول Inspector (غير موجود كنص حرفي في الجلسات)
    [SerializeField] private AudioSource deathSound; // يقابل نمط AudioSource في ScoreManager (غير موجود كنص حرفي في الجلسات)[cite: 1]

    [Header("Scene Names")] // تنظيم حقول Inspector (غير موجود كنص حرفي في الجلسات)
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // إضافة تطويرية للمشروع (اسم مشهد القائمة الرئيسية)
    [SerializeField] private string scoresSceneName = "Scores"; // إضافة تطويرية للمشروع (اسم مشهد النتائج)

    private bool p1Alive = true; // إضافة تطويرية للمشروع (حالة حياة اللاعب 1)
    private bool p2Alive = true; // إضافة تطويرية للمشروع (حالة حياة اللاعب 2)
    private bool matchEnded; // علم حماية لمنع تكرار إنهاء الجولة
    private bool deathSoundPlayed; // علم حماية لتشغيل صوت الموت مرة واحدة
    private string lastReason = ""; // إضافة تطويرية للمشروع (آخر سبب للوفاة)

    // يهيّئ حالة البداية: يخفي لوحة النهاية ويجلب ScoreManager وAudioSource تلقائياً إن لم يُسندا.
    private void Awake() // يقابل نمط Awake() في الجلسات (BallControllerBasic / BallController)[cite: 1]
    {
        if (gameOverPanel != null) // يقابل فحص != null في الجلسات[cite: 1]
        {
            gameOverPanel.SetActive(false); // إخفاء لوحة النهاية عند بدء المشهد
        }

        if (scoreManager == null) // فحص مرجع فارغ قبل البحث
        {
            scoreManager = FindObjectOfType<ScoreManager>(); // بحث سريع عن المدير في المشهد (غير موجود في الجلسات)[cite: 1]
        }

        if (deathSound == null) // فحص مرجع الصوت قبل الجلب
        {
            deathSound = GetComponent<AudioSource>(); // يقابل نمط GetComponent<T>() في الجلسات[cite: 1, 5]
        }
    }

    // يستقبل إشعار وفاة لاعب، يشغّل الصوت مرة واحدة، ويحدّد الفائز أو التعادل لإنهاء الجولة.
    public void NotifySnakeDied(int playerId, string reason) // إضافة تطويرية للمشروع (نقطة ربط من SnakeCollisionHandler)[cite: 1]
    {
        if (matchEnded) // منع معالجة أحداث إضافية بعد انتهاء المباراة
        {
            return; // خروج مبكر
        }

        PlayDeathSoundOnce(); // تشغيل صوت الوفاة لمرة واحدة فقط

        lastReason = reason; // حفظ آخر سبب وفاة

        if (playerId == 1) // تحديث حالة اللاعب الأول
        {
            p1Alive = false; // تسجيل وفاة P1
        }
        else if (playerId == 2) // تحديث حالة اللاعب الثاني
        {
            p2Alive = false; // تسجيل وفاة P2
        }

        if (reason == "HeadToHead_Draw") // حالة تعادل صريحة من تصادم الرأس بالرأس[cite: 1]
        {
            EndMatch("Draw! (" + reason + ")"); // إنهاء المباراة بتعادل
            return; // إيقاف بقية الفحوص
        }

        if (!p1Alive && !p2Alive) // كلا اللاعبين خرجا معاً
        {
            EndMatch("Draw! (" + reason + ")"); // إنهاء المباراة بتعادل
        }
        else if (!p1Alive) // صمود اللاعب 2 فقط
        {
            string name2 = (snakeP2 != null && !string.IsNullOrEmpty(snakeP2.PlayerName)) ? snakeP2.PlayerName : "Player 2"; // اسم P2 أو الافتراضي
            EndMatch(name2 + " Wins! (" + reason + ")"); // إعلان فوز P2
        }
        else if (!p2Alive) // صمود اللاعب 1 فقط
        {
            string name1 = (snakeP1 != null && !string.IsNullOrEmpty(snakeP1.PlayerName)) ? snakeP1.PlayerName : "Player 1"; // اسم P1 أو الافتراضي
            EndMatch(name1 + " Wins! (" + reason + ")"); // إعلان فوز P1
        }
    }

    // يشغّل AudioSource الخاص بالموت مرة واحدة فقط إذا كان متوفراً وله clip.
    private void PlayDeathSoundOnce() // إضافة تطويرية للمشروع (غير موجود في الجلسات)
    {
        if (deathSoundPlayed) // تجاهل التكرار
        {
            return; // خروج مبكر
        }

        if (deathSound != null && deathSound.clip != null) // التحقق من وجود المشغّل والمقطع الصوتي
        {
            deathSoundPlayed = true; // تثبيت علم التشغيل
            deathSound.Play(); // تشغيل الصوت (يقابل نمط Play() في ScoreManager)[cite: 1]
        }
    }

    // يثبّت انتهاء المباراة مرة واحدة ويبدأ Coroutine لإظهار لوحة Game Over بعد تأخير.
    private void EndMatch(string summary) // إضافة تطويرية للمشروع (غير موجود في الجلسات)
    {
        if (matchEnded) // حماية ضد الاستدعاء المكرر
        {
            return; // خروج مبكر
        }

        matchEnded = true; // قفل حالة انتهاء المباراة
        StartCoroutine(ShowGameOverRoutine(summary)); // جدولة إظهار الواجهة (غير موجود في الجلسات)
    }

    // ينتظر showPanelDelay ثانية ثم يحدّث نص النتيجة ويُظهر لوحة Game Over.
    private IEnumerator ShowGameOverRoutine(string summary) // إضافة تطويرية للمشروع (Coroutine غير موجود في الجلسات)
    {
        yield return new WaitForSeconds(showPanelDelay); // انتظار زمن التأخير قبل عرض اللوحة

        if (resultText != null) // التحقق من ربط النص
        {
            resultText.text = summary; // يقابل إسناد .text في الجلسة 4[cite: 1, 4]
        }

        if (gameOverPanel != null) // التحقق من ربط اللوحة
        {
            gameOverPanel.SetActive(true); // إظهار لوحة نهاية اللعبة
        }
    }

    // يعيد تحميل المشهد الحالي لبدء جولة جديدة (مربوط بزر Rematch في OnClick).
    public void Rematch() // إضافة تطويرية للمشروع (SceneManager غير موجود في الجلسات)[cite: 1]
    {
        Scene current = SceneManager.GetActiveScene(); // قراءة المشهد النشط حالياً
        SceneManager.LoadScene(current.buildIndex); // إعادة تحميله حسب فهرس البناء
    }

    // ينتقل إلى مشهد النتائج Scores (مربوط بزر Scores في OnClick).
    public void OpenScores() // إضافة تطويرية للمشروع (SceneManager غير موجود في الجلسات)[cite: 1]
    {
        if (!string.IsNullOrEmpty(scoresSceneName)) // التحقق من عدم فراغ اسم المشهد
        {
            SceneManager.LoadScene(scoresSceneName); // تحميل مشهد النتائج
        }
    }

    // ينتقل إلى مشهد القائمة الرئيسية MainMenu (مربوط بزر MainMenu في OnClick).
    public void GoToMainMenu() // إضافة تطويرية للمشروع (SceneManager غير موجود في الجلسات)[cite: 1]
    {
        if (!string.IsNullOrEmpty(mainMenuSceneName)) // التحقق من عدم فراغ اسم المشهد
        {
            SceneManager.LoadScene(mainMenuSceneName); // تحميل مشهد القائمة الرئيسية
        }
    }
}
