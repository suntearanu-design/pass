using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using MasakMasak.Core;

public class DialogueManager : MonoBehaviour
{
    [System.Serializable]
    public struct DialogueLine
    {
        public string speakerName;
        [TextArea(3, 10)]
        public string sentence;
    }

    [Header("UI References (TextMeshPro)")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Dialogue Data")]
    [SerializeField] private DialogueLine[] dialogues;

    [Header("Settings")]
    [SerializeField] private float typewriterSpeed = 0.03f;

    private int currentIndex = 0;
    private bool isTyping = false;
    private Coroutine typeCoroutine;
    private bool completionInvoked = false;
    private Image nameTagBg;
    private GameObject controlsOverlay;

    private static readonly Color BoxBgColor = new Color(0.99f, 0.96f, 0.89f, 0.96f);
    private static readonly Color BoxBorderColor = new Color(0.72f, 0.38f, 0.12f, 1f);
    private static readonly Color ChefTagColor = new Color(0.86f, 0.44f, 0.10f, 1f);
    private static readonly Color PlayerTagColor = new Color(0.24f, 0.56f, 0.38f, 1f);
    private static readonly Color BodyTextColor = new Color(0.22f, 0.11f, 0.04f, 1f);
    private static readonly Color HintTextColor = new Color(0.55f, 0.34f, 0.16f, 0.85f);

    /// <summary>Dipanggil sekali ketika semua dialog selesai.</summary>
    public event System.Action DialogueCompleted;

    private void Awake()
    {
        completionInvoked = false;

        if (dialogues == null || dialogues.Length == 0)
        {
            dialogues = DefaultDialogues();
        }

        EnhanceDialogueUI();
        ShowDialogue(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            AdvanceDialogue();
            return;
        }

        if (Input.GetMouseButtonDown(0) && !IsPointerOverButton())
        {
            AdvanceDialogue();
        }
    }

    public void SkipDialogue()
    {
        if (typeCoroutine != null)
            StopCoroutine(typeCoroutine);
        isTyping = false;
        EndDialogue();
    }

    private void GoToMenu()
    {
        if (typeCoroutine != null)
            StopCoroutine(typeCoroutine);
        GameScenes.LoadMainMenu();
    }

    private void ShowDialogue(int index)
    {
        if (index < 0 || index >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        if (typeCoroutine != null)
            StopCoroutine(typeCoroutine);

        DialogueLine line = dialogues[index];

        if (nameText != null)
            nameText.text = line.speakerName;

        if (nameTagBg != null)
        {
            bool isPlayer = !string.IsNullOrEmpty(line.speakerName) &&
                            line.speakerName.ToLowerInvariant().Contains("pemain");
            nameTagBg.color = isPlayer ? PlayerTagColor : ChefTagColor;
        }

        isTyping = true;
        typeCoroutine = StartCoroutine(Typewriter(line.sentence));
    }

    private IEnumerator Typewriter(string text)
    {
        if (dialogueText != null)
            dialogueText.text = "";

        foreach (char c in text)
        {
            if (dialogueText != null)
                dialogueText.text += c;
            yield return new WaitForSeconds(typewriterSpeed);
        }

        isTyping = false;
    }

    private void AdvanceDialogue()
    {
        if (isTyping)
        {
            if (typeCoroutine != null)
                StopCoroutine(typeCoroutine);

            if (dialogueText != null && currentIndex < dialogues.Length)
                dialogueText.text = dialogues[currentIndex].sentence;

            isTyping = false;
            return;
        }

        currentIndex++;

        if (currentIndex < dialogues.Length)
        {
            ShowDialogue(currentIndex);
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        if (nameText != null)
            nameText.text = "";
        if (dialogueText != null)
            dialogueText.text = "";
        currentIndex = 0;

        if (!completionInvoked)
        {
            completionInvoked = true;
            DialogueCompleted?.Invoke();
        }
    }

    private void EnhanceDialogueUI()
    {
        // Perindah kotak dialog utama
        Transform dialogBox = dialogueText != null ? dialogueText.transform.parent : null;
        if (dialogBox != null)
        {
            Image boxImg = dialogBox.GetComponent<Image>();
            if (boxImg != null)
            {
                boxImg.color = BoxBgColor;
            }

            Outline boxOutline = dialogBox.GetComponent<Outline>();
            if (boxOutline == null) boxOutline = dialogBox.gameObject.AddComponent<Outline>();
            boxOutline.effectColor = BoxBorderColor;
            boxOutline.effectDistance = new Vector2(4f, -4f);

            Shadow boxShadow = dialogBox.GetComponent<Shadow>();
            if (boxShadow == null) boxShadow = dialogBox.gameObject.AddComponent<Shadow>();
            boxShadow.effectColor = new Color(0.12f, 0.05f, 0.01f, 0.35f);
            boxShadow.effectDistance = new Vector2(0f, -8f);

            // Tambah petunjuk lanjut di kanan bawah kotak dialog
            if (dialogBox.Find("ContinueHint") == null)
            {
                GameObject hintGo = new GameObject("ContinueHint", typeof(RectTransform), typeof(TextMeshProUGUI));
                hintGo.transform.SetParent(dialogBox, false);
                RectTransform hintRt = (RectTransform)hintGo.transform;
                hintRt.anchorMin = new Vector2(1f, 0f);
                hintRt.anchorMax = new Vector2(1f, 0f);
                hintRt.pivot = new Vector2(1f, 0f);
                hintRt.anchoredPosition = new Vector2(-28f, 14f);
                hintRt.sizeDelta = new Vector2(340f, 30f);

                TextMeshProUGUI hintTmp = hintGo.GetComponent<TextMeshProUGUI>();
                hintTmp.text = "Klik / Spasi untuk lanjut >>";
                hintTmp.fontSize = 18f;
                hintTmp.fontStyle = FontStyles.Italic;
                hintTmp.color = HintTextColor;
                hintTmp.alignment = TextAlignmentOptions.Right;
                hintTmp.raycastTarget = false;
                if (dialogueText != null && dialogueText.font != null)
                    hintTmp.font = dialogueText.font;
            }
        }

        if (dialogueText != null)
        {
            dialogueText.color = BodyTextColor;
            dialogueText.lineSpacing = 8f;
            dialogueText.raycastTarget = false;
        }

        // Perindah kotak nama pembicara
        Transform nameTag = nameText != null ? nameText.transform.parent : null;
        if (nameTag != null)
        {
            nameTagBg = nameTag.GetComponent<Image>();
            if (nameTagBg != null)
            {
                nameTagBg.color = ChefTagColor;
            }

            Outline tagOutline = nameTag.GetComponent<Outline>();
            if (tagOutline == null) tagOutline = nameTag.gameObject.AddComponent<Outline>();
            tagOutline.effectColor = new Color(0.30f, 0.14f, 0.03f, 1f);
            tagOutline.effectDistance = new Vector2(3f, -3f);
        }

        if (nameText != null)
        {
            nameText.color = Color.white;
            nameText.fontStyle = FontStyles.Bold;
            nameText.raycastTarget = false;
        }

        // Buat tombol Menu & Skip Dialog di DialogueGroup
        Transform dialogueGroup = FindDialogueGroupRoot();
        if (dialogueGroup != null && controlsOverlay == null)
        {
            controlsOverlay = new GameObject("DialogueControls", typeof(RectTransform));
            controlsOverlay.transform.SetParent(dialogueGroup, false);
            RectTransform ctrlRt = (RectTransform)controlsOverlay.transform;
            ctrlRt.anchorMin = Vector2.zero;
            ctrlRt.anchorMax = Vector2.one;
            ctrlRt.offsetMin = Vector2.zero;
            ctrlRt.offsetMax = Vector2.zero;
            controlsOverlay.transform.SetAsLastSibling();

            CreateActionButton(
                controlsOverlay.transform,
                "MenuButton",
                "MENU",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(32f, -24f),
                new Vector2(165f, 56f),
                new Color(0.98f, 0.94f, 0.85f, 1f),
                new Color(0.30f, 0.14f, 0.03f, 1f),
                GoToMenu);

            CreateActionButton(
                controlsOverlay.transform,
                "SkipButton",
                "SKIP DIALOG >>",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-32f, -24f),
                new Vector2(230f, 56f),
                new Color(0.88f, 0.45f, 0.10f, 1f),
                Color.white,
                SkipDialogue);
        }
    }

    private Transform FindDialogueGroupRoot()
    {
        if (dialogueText != null)
        {
            Transform cur = dialogueText.transform;
            while (cur != null)
            {
                if (cur.name == "DialogueGroup" || cur.GetComponent<CanvasGroup>() != null)
                    return cur;
                cur = cur.parent;
            }
        }
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            Transform dg = canvas.transform.Find("DialogueGroup");
            if (dg != null) return dg;
            return canvas.transform;
        }
        return null;
    }

    private void CreateActionButton(
        Transform parent,
        string goName,
        string label,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPos,
        Vector2 size,
        Color bgColor,
        Color textColor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(goName, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image bg = go.GetComponent<Image>();
        bg.color = bgColor;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.30f, 0.14f, 0.03f, 0.9f);
        outline.effectDistance = new Vector2(3f, -3f);

        Shadow shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.3f);
        shadow.effectDistance = new Vector2(0f, -4f);

        Button btn = go.GetComponent<Button>();
        btn.onClick.AddListener(onClick);

        GameObject txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(go.transform, false);
        RectTransform txtRt = (RectTransform)txtGo.transform;
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 22f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = textColor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        if (nameText != null && nameText.font != null)
            tmp.font = nameText.font;
    }

    private static bool IsPointerOverButton()
    {
        if (EventSystem.current == null) return false;
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        for (int i = 0; i < results.Count; i++)
        {
            if (results[i].gameObject.GetComponentInParent<Button>() != null)
                return true;
        }
        return false;
    }

    private static DialogueLine[] DefaultDialogues()
    {
        return new DialogueLine[]
        {
            new DialogueLine { speakerName = "Master Chef", sentence = "Masuklah, cari tempat duduk yang hangat. Senang rasanya melihat wajah baru di dapur ini, terutama di tengah kondisi sekarang di mana banyak orang sudah lupa rasanya makanan yang benar-benar menyehatkan tubuh." },
            new DialogueLine { speakerName = "Master Chef", sentence = "Dulu, sebelum krisis melanda, dunia dipenuhi berbagai hidangan bergizi. Tapi perlahan-lahan, sumber daya menipis dan resep-resep makanan sehat musnah dari ingatan. Orang-orang hanya bertahan hidup dengan makanan instan dan hambar tanpa peduli kesehatannya lagi. Restoran ini didirikan oleh pendiri kami dengan satu tujuan: mengenalkan kembali makanan bergizi yang hampir punah itu, karena kamilah satu-satunya yang masih menyimpan dan mengingat resep aslinya." },
            new DialogueLine { speakerName = "Master Chef", sentence = "Nah, jadi kamulah chef baru yang dikirim ke dapur ini? Ambil apronmu, tugas kita tidak mudah, tapi mari kita mulai." },
            new DialogueLine { speakerName = "Pemain (Chef Baru)", sentence = "Terima kasih, Master. Aku paham tanggung jawabnya besar. Aku siap belajar dan menjaga resep-resep pusaka ini. Di mana sebaiknya aku mulai?" },
            new DialogueLine { speakerName = "Master Chef", sentence = "Mulailah dari meja peracikan rempah di sudut sana. Pelajari catatan peninggalan pendiri kita tentang komposisi dasar pemulih stamina. Ingat takarannya, karena ketepatan adalah kunci di dapur ini." },
            new DialogueLine { speakerName = "Pemain (Chef Baru)", sentence = "Baik, Master. Aku akan memeriksa catatan rempah itu sekarang dan memastikan rasionya akurat sebelum menyalakan tungku." },
            new DialogueLine { speakerName = "Master Chef", sentence = "Bagus. Lakukan dengan teliti, dan tunjukkan bahwa restoran ini masih mampu menyajikan makanan yang layak bagi mereka yang membutuhkan." }
        };
    }
}
