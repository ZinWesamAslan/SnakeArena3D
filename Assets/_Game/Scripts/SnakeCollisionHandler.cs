using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SnakeIdentity))]
public class SnakeCollisionHandler : MonoBehaviour
{
    [SerializeField] private SnakeBodyFollower bodyFollower; // مرجع متابع الجسم للتحقق من مقاطع الأفعى وإيقافه عند الموت
    [SerializeField] private ScoreManager scoreManager; // مرجع مدير النقاط لمقارنة السكور في تصادم الرأس بالرأس
    [SerializeField] private MatchController matchController; // مرجع منسّق الجولة لإبلاغه بوفاة اللاعب
    [SerializeField] private float explosionForce = 6f; // قوة الدفعة الخطية عند موت الأفعى
    [SerializeField] private float explosionTorque = 20f; // قوة الدوران العشوائي عند موت الأفعى

    private SnakeIdentity identity; // هوية هذا اللاعب (يُجلب في Awake)
    private bool isDead; // علم حماية لمنع تنفيذ منطق الموت أكثر من مرة

    // يجهّز المراجع الأساسية (الهوية، متابع الجسم، مدير النقاط، ومنسّق الجولة) مع البحث التلقائي عند الحاجة.
    private void Awake()
    {
        identity = GetComponent<SnakeIdentity>(); // جلب هوية اللاعب من الكائن نفسه

        if (bodyFollower == null) // إذا لم يُسند يدوياً من Inspector
        {
            bodyFollower = GetComponentInParent<SnakeBodyFollower>(); // البحث عنه في الكائن الأب
        }

        if (scoreManager == null) // احتياط لإيجاد ScoreManager في المشهد
        {
            scoreManager = FindObjectOfType<ScoreManager>(); // البحث عن أول مثيل في المشهد
        }

        if (matchController == null) // احتياط لإيجاد MatchController في المشهد
        {
            matchController = FindObjectOfType<MatchController>(); // البحث عن أول مثيل في المشهد
        }
    }

    // يستقبل التصادمات الفيزيائية (غير Trigger) ويصنّفها: جدران/عوائق، رأس برأس، أو مقاطع جسم[cite: 3].
    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) // تجاهل أي تصادم إضافي بعد وفاة الأفعى
        {
            return; // خروج مبكر
        }

        GameObject otherObj = collision.gameObject; // الكائن الآخر المشارك في التصادم[cite: 3]

        // 1. الجدران والعوائق
        if (otherObj.CompareTag("Wall") || otherObj.CompareTag("Hazard")) // فحص تاغ الجدار أو الخطر
        {
            KillSnake("Hit " + otherObj.tag); // إنهاء حياة الأفعى مع تسجيل السبب
            return; // إيقاف معالجة باقي الشروط
        }

        // 2. تصادم رأس برأس
        if (otherObj.CompareTag("SnakeHead")) // التحقق أن الطرف الآخر رأس أفعى أخرى
        {
            SnakeIdentity otherIdentity = otherObj.GetComponentInParent<SnakeIdentity>(); // قراءة هوية الأفعى المنافسة
            HandleHeadToHead(otherIdentity); // حسم النتيجة حسب السكور
            return; // إيقاف معالجة باقي الشروط
        }

        // 3. تصادم مع مقطع جسم (تجاهل أول قطعة خلف الرأس لتجنب الموت الوهمي)
        if (otherObj.CompareTag("SnakeSegment")) // التحقق أن المصطدم به مقطع جسم
        {
            Transform hitTransform = otherObj.transform; // مرجع Transform للمقطع المصاب
            SnakeBodyFollower ownerFollower = otherObj.GetComponentInParent<SnakeBodyFollower>(); // معرفة صاحب هذا المقطع

            if (ownerFollower == bodyFollower) // هل المقطع يخص نفس الأفعى؟
            {
                if (bodyFollower != null && bodyFollower.Segments.Count > 0 && hitTransform == bodyFollower.Segments[0]) // تجاهل القطعة الأولى القريبة جداً من الرأس
                {
                    return; // منع الموت الوهمي عند الالتفاف
                }
                KillSnake("SelfCollision"); // موت بسبب اصطدام الأفعى بنفسها
            }
            else
            {
                KillSnake("EnemyBodyCollision"); // موت بسبب اصطدام بجسم الخصم
            }
        }
    }

    // يحسم تصادم الرأس بالرأس بمقارنة السكور: الأعلى يبقى، الأقل يموت، والتعادل يقتل الطرفين.
    private void HandleHeadToHead(SnakeIdentity otherIdentity)
    {
    if (scoreManager == null || otherIdentity == null)
    {
        KillSnake("HeadToHead");
        return;
    }

    int myScore = identity.PlayerId == 1 ? scoreManager.scoreP1 : scoreManager.scoreP2;
    int otherScore = otherIdentity.PlayerId == 1 ? scoreManager.scoreP1 : scoreManager.scoreP2;

    if (myScore > otherScore)
    {
        Debug.Log("HeadToHead: P" + identity.PlayerId + " wins by score!");
    }
    else if (myScore < otherScore)
    {
        KillSnake("HeadToHead_LowerScore");
    }
    else
    {
        Debug.Log("HeadToHead: Draw!");
        SnakeCollisionHandler otherHandler = otherIdentity.GetComponent<SnakeCollisionHandler>();
        if (otherHandler == null)
        {
            otherHandler = otherIdentity.GetComponentInChildren<SnakeCollisionHandler>();
        }

        if (otherHandler != null && !otherHandler.isDead)
        {
            otherHandler.KillSnake("HeadToHead_Draw");
        }

        KillSnake("HeadToHead_Draw");
    }
}

    // يوقف حركة الأفعى ومتابع الجسم، يطبّق دفعة ودوراناً فيزيائياً، ويبلّغ MatchController بوفاة اللاعب.
    private void KillSnake(string reason)
    {
        if (isDead) // ضمان عدم تكرار التنفيذ
        {
            return; // خروج مبكر
        }
        isDead = true; // تثبيت حالة الوفاة

        Debug.Log("Snake P" + identity.PlayerId + " died: " + reason); // طباعة سبب الوفاة للتشخيص[cite: 4]

        // إيقاف الحركة
        SnakeHeadMover mover = GetComponent<SnakeHeadMover>(); // جلب مكوّن حركة الرأس
        if (mover != null) // التأكد من وجوده
        {
            mover.enabled = false; // تعطيل التحكم بالحركة
        }

        // تفاعل فيزيائي عند الموت (دفعة ودوران)
        Rigidbody rb = GetComponent<Rigidbody>(); // جلب Rigidbody الخاص بالرأس[cite: 3]
        if (rb != null) // التأكد من وجوده
        {
            rb.constraints = RigidbodyConstraints.None; // فك قيود التجميد للسماح بالانقلاب والتطاير[cite: 3]
            Vector3 randomDir = (Random.onUnitSphere + Vector3.up * 0.5f).normalized; // اتجاه دفعة مائل للأعلى
            rb.AddForce(randomDir * explosionForce, ForceMode.Impulse); // تطبيق دفعة فورية (Impulse)[cite: 3]
            rb.AddTorque(Random.insideUnitSphere * explosionTorque, ForceMode.Impulse); // تطبيق عزم دوران عشوائي فوري
        }

        if (bodyFollower != null) // إذا كان متابع الجسم موجوداً
        {
            bodyFollower.enabled = false; // إيقاف تتبع المقاطع عند الموت
        }

        // إبلاغ منسّق الجولة بوفاة هذا اللاعب
        if (matchController == null) // إعادة محاولة العثور على المنسق إذا كان فارغاً
        {
            matchController = FindObjectOfType<MatchController>(); // البحث في المشهد
        }
        if (matchController != null && identity != null) // التحقق من اكتمال البيانات
        {
            matchController.NotifySnakeDied(identity.PlayerId, reason); // إرسال إشعار الوفاة لإدارة نهاية الجولة
        }
    }
}
