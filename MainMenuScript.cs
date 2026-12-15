using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Image TransitionImage;
    public Image DarkerScreen;
    public TMP_Text ChapterText;

    public RectTransform screen;

    List<string> PopisyKapitol = new List<string>() { 
    "Po spuštění této části začne příběh od začátku.",
    "Hlavní hrdina Maki je chytačem monster z jiných světů a jeho otec je šéfem organizace, která se touto činností zabývá. Maki je monstrem uprostřed metra napaden a po podařeném souboji a vymazání paměti svědkům se vrací domů.",
    "Unavený Maki dostává telefonát od otce, který ho varuje. Musí dávat pozor na svědky jeho činnosti, jinak organizaci bude muset opustit. To Makiho náladě nepomůže a tak jde k sobě domů.",
    "Maki nachází u sebe doma svého kamaráda jménem Reno. Ten je zde, aby vybral od Makiho dluh. Maki samozřejmě žádné peníze nemá, a tak se Reno rozhodne druhý den navštívit jeho práci. Konverzace je ale přerušena napadením monstra a poté už je Renovi Makiho tajná práce jasná.",
    "Maki a Reno cestují výtahem do tajné organizace OCA. Maki se Renovi otevře a zmíní svůj vztah ke svému otci a svoji minulost. Po dojemné cvhíli cestují na přednášku.",
    "Přednáška skončí katastrofou a tak Maki a Reno musejí utéct. Celá budova je totiž plná monster a hlavní vchod je přeplněn lidmi.",
    "Po útěku z organizace OCA se Maki a Reno nacházejí ve městě, které nepoznávají. Ukázalo se, že katastrofa zasáhla celý svět.",
    "Maki se rozhodne, že jeho cílem je zachránit tolik životů a porazit tolik monster, kolik to jenom půjde. Proto se s Renem vydal zbavit obří budovu monster.",
    "Po cestě budovou se Maki a Reno chystají na souboj s obrovskou zelenou příšerou na střeše vysoké budovy.",
    "Po souboji s příšerou se Maki a Reno rozhodli navštívit dálnici. Zde se totiž nachází obrovská kolona, kde bude spousta lidí.",
    "Po cestě městem a metrem se Maki a Reno nacházejí na dálnici. Jejich momentálním cílem je zachránit co nejvíce životů.",
    };

    int currentScreen = 0;
    int currentScreenY = 0;
    float SmoothCurrentScreen = 0;
    float SmoothCurrentScreenY = 0;

    float transTimer = 0f;
    bool TransIsIn = false;
    int vybranaKapitola = 0;

    int sceneInt = 0;

    void Start()
    {
        Application.targetFrameRate = FightGUIHandler.FPS;
        DarkerScreen.gameObject.SetActive(true);
        TransitionImage.gameObject.SetActive(true);
        Transition(true);
        //Screen.SetResolution(Screen.resolutions[0].width, Screen.resolutions[0].height,true);
    }

    // Update is called once per frame
    void Update()
    {
        if (transTimer > 0f)
        {
            TransitionImage.enabled = true;
            transTimer -= Time.deltaTime;
            if (TransIsIn)
            {
                TransitionImage.color = new Color(0,0,0,transTimer);
            }
            else
            {
                TransitionImage.color = new Color(0, 0, 0, 2 - transTimer);
            }
        }
        else
        {
            TransitionImage.enabled = false;
        }
        SmoothCurrentScreen = Mathf.Lerp(SmoothCurrentScreen,currentScreen, Time.deltaTime *3);
        SmoothCurrentScreenY = Mathf.Lerp(SmoothCurrentScreenY,currentScreenY, Time.deltaTime *3);
        screen.anchoredPosition = new Vector2(SmoothCurrentScreen * -800, SmoothCurrentScreenY * 450);
        if (currentScreenY == 1) currentScreen = 1;
        DarkerScreen.color = new Color(0, 0, 0, Mathf.Min(0.6f, SmoothCurrentScreen));
    }
    public void Transition(bool isIn)
    {
        TransIsIn = isIn;
        transTimer = 2f;
    }
    public void PlayButton()
    {
        currentScreen = 1;
    }
    public void Credits()
    {
        currentScreenY = 1;
    }
    public void EndGame()
    {
        Application.Quit();
    }
    public void GamePage()
    {
        Application.OpenURL("https://pavelpaseka.itch.io/s-monstry-bude-konec");
    }
    public void Back()
    {
        currentScreen = currentScreen - 1;
        currentScreen = Mathf.Clamp(currentScreen, 0, 2);
    }
    public void Back2()
    {
        currentScreenY = 0;
    }
    public void PlayGame()
    {
        Transition(false);
        sceneInt = vybranaKapitola;
        Invoke("LoadScene", 1.7f);
    }
    void SelectChapter(int chapt)
    {
        currentScreen = 2;
        vybranaKapitola = chapt;
        ChapterText.text = PopisyKapitol[chapt - 1];
    }
    public void Chapt1()
    {
        SelectChapter(1);
    }
    public void Chapt2()
    {
        SelectChapter(2);
    }
    public void Chapt3()
    {
        SelectChapter(3);
    }
    public void Chapt4()
    {
        SelectChapter(4);
    }
    public void Chapt5()
    {
        SelectChapter(5);
    }
    public void Chapt6()
    {
        SelectChapter(6);
    }
    public void Chapt7()
    {
        SelectChapter(7);
    }
    public void Chapt8()
    {
        SelectChapter(8);
    }
    public void Chapt9()
    {
        SelectChapter(9);
    }
    public void Chapt10()
    {
        SelectChapter(10);
    }
    public void Chapt11()
    {
        SelectChapter(11);
    }

    void LoadScene()
    {
        SceneManager.LoadScene(sceneInt);
    }
}
