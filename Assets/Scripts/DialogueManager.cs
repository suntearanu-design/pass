using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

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

    /// <summary>Dipanggil sekali ketika semua dialog selesai.</summary>
    public event System.Action DialogueCompleted;

    private void Awake()
    {
        completionInvoked = false;

        if (dialogues == null || dialogues.Length == 0)
        {
            dialogues = DefaultDialogues();
        }

        ShowDialogue(0);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            AdvanceDialogue();
        }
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
