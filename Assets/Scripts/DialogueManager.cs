using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class DialogueLine
{
    public string characterName;
    [TextArea(3, 10)]
    public string dialogueText;
    public Sprite characterSprite;
}

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image characterImage;
    [SerializeField] private GameObject dialoguePanel;

    [Header("Settings")]
    [SerializeField] private float typewriterSpeed = 0.05f;

    private List<DialogueLine> dialogues = new List<DialogueLine>();
    private int currentIndex = 0;
    private Coroutine typewriterCoroutine;
    private bool isTyping = false;
    private bool isTextComplete = false;

    private void Awake()
    {
        InitializeDialogues();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowDialogue(0);
    }

    private void InitializeDialogues()
    {
        dialogues.Clear();

        dialogues.Add(new DialogueLine
        {
            characterName = "Master Chef",
            dialogueText = "Masuklah, cari tempat duduk yang hangat. Senang rasanya melihat wajah baru di dapur ini, terutama di tengah kondisi sekarang di mana banyak orang sudah lupa rasanya makanan yang benar-benar menyehatkan tubuh.",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Master Chef",
            dialogueText = "Dulu, sebelum krisis melanda, dunia dipenuhi berbagai hidangan bergizi. Tapi perlahan-lahan, sumber daya menipis dan resep-resep makanan sehat musnah dari ingatan.",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Master Chef",
            dialogueText = "Orang-orang hanya bertahan hidup dengan makanan instan dan hambar tanpa peduli kesehatannya lagi. Restoran ini didirikan oleh pendiri kami dengan satu tujuan: mengenalkan kembali makanan bergizi yang hampir punah itu, karena kamilah satu-satunya yang masih menyimpan dan mengingat resep aslinya.",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Master Chef",
            dialogueText = "Nah, jadi kamulah chef baru yang dikirim ke dapur ini? Ambil apronmu, tugas kita tidak mudah, tapi mari kita mulai.",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Pemain (Chef Baru)",
            dialogueText = "Terima kasih, Master. Aku paham tanggung jawabnya besar. Aku siap belajar dan menjaga resep-resep pusaka ini. Di mana sebaiknya aku mulai?",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Master Chef",
            dialogueText = "Mulailah dari meja peracikan rempah di sudut sana. Pelajari catatan peninggalan pendiri kita tentang komposisi dasar pemulih stamina. Ingat takarannya, karena ketepatan adalah kunci di dapur ini.",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Pemain (Chef Baru)",
            dialogueText = "Baik, Master. Aku akan memeriksa catatan rempah itu sekarang dan memastikan rasionya akurat sebelum menyalakan tungku.",
            characterSprite = null
        });

        dialogues.Add(new DialogueLine
        {
            characterName = "Master Chef",
            dialogueText = "Bagus. Lakukan dengan teliti, dan tunjukkan bahwa restoran ini masih mampu menyajikan makanan yang layak bagi mereka yang membutuhkan.",
            characterSprite = null
        });
    }

    private void ShowDialogue(int index)
    {
        if (index < 0 || index >= dialogues.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = dialogues[index];

        if (characterNameText != null)
            characterNameText.text = line.characterName;

        if (characterImage != null)
            characterImage.sprite = line.characterSprite;

        isTextComplete = false;
        isTyping = true;

        if (typewriterCoroutine != null)
            StopCoroutine(typewriterCoroutine);

        typewriterCoroutine = StartCoroutine(Typewriter(line.dialogueText));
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
        isTextComplete = true;
    }

    public void NextDialogue()
    {
        if (isTyping)
        {
            if (typewriterCoroutine != null)
                StopCoroutine(typewriterCoroutine);

            if (currentIndex < dialogues.Count && dialogueText != null)
                dialogueText.text = dialogues[currentIndex].dialogueText;

            isTyping = false;
            isTextComplete = true;
        }
        else if (isTextComplete)
        {
            currentIndex++;
            ShowDialogue(currentIndex);
        }
    }

    private void EndDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}
