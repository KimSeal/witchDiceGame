using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TownManager : MonoBehaviour
{
    [SerializeField]
    public GameObject[] cloudObj = new GameObject[4];
    
    [SerializeField]
    public GameObject[] townText = new GameObject[4];

    private static TownManager instance = null;
    private void Awake()
    {
        if (null == instance)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public static TownManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

    [SerializeField]GameObject clickAndImageChange;

    public int curTownIdx = 0;
    private int[] townSound = new int[16];
    public bool townActive = false;
    public int anotherTown = 0;

    public GameObject[] townNewMark = new GameObject[16];
    public GameObject[] townLockImage = new GameObject[6];
    public GameObject[] townNameObj = new GameObject[6];

    public Animator upperLandObj;
    public Animator upperLandAilObj;

    public GameObject[] deskObj = new GameObject[6];
    public Sprite[] deskSprite = new Sprite[6];
    public Sprite[] deskLockSprite = new Sprite[6];
    public GameObject[] deskNameObj = new GameObject[6];
    public int getAnotherTown()
    {
        return anotherTown;
    }
    public void setAnotherTown(int val)
    {
        anotherTown = val;
    }
    public bool townCondition(int idx)
    {
        if ((idx == 0 || idx == 8 || idx == 15) && jsonDataManager.Instance.getChapterRead(0, 2) == 2)
        { // another place point, another hill
            return true;
        }
        if (idx == 1 || idx == 7)
        { // tower,  hill
            return true;
        }
        if (idx == 2 && jsonDataManager.Instance.getChapterRead(0, 0) > 0) //home
        {
            return true;
        }
        if (idx == 3 && jsonDataManager.Instance.getChapterRead(0, 2) == 2)
        { // library
            return true;
        }
        if (idx == 4 && jsonDataManager.Instance.getChapterRead(1, 2) == 2) // town
        {
            return true;
        }
        if (idx == 5 && jsonDataManager.Instance.getChapterRead(2, 2) == 2) // diceChange
        {
            return true;
        }
        if (idx == 6 && jsonDataManager.Instance.getChapterRead(3, 2) == 2) // skillAd
        {
            return true;
        }

        if (idx == 9 && jsonDataManager.Instance.getChapterRead(0, 1) > 0) //archieve
        {
            return true;
        }
        if (idx == 10 && jsonDataManager.Instance.getChapterRead(1, 1) > 0) //mimic
        {
            return true;
        }
        if (idx == 11 && jsonDataManager.Instance.getChapterRead(2, 1) > 0) //hanger
        {
            return true;
        }
        if (idx == 12 && jsonDataManager.Instance.getChapterRead(3, 1) > 0)//dollpocket
        {
            return true;
        }
        if (idx == 13 && jsonDataManager.Instance.getChapterRead(4, 1) > 0) //bed
        {
            return true;
        }

        if (idx == 14)// && jsonDataManager.Instance.getEndingMeet(0) + jsonDataManager.Instance.getEndingMeet(1) + jsonDataManager.Instance.getEndingMeet(2) > 0)
        {
            return true;
        }

        return false;
    }
    public bool getTownNewMark(int idx)
    {
        if (idx == 1 && !jsonDataManager.Instance.getTowerMeet()) { //tower
            return true;
        }
        if (idx == 2 && townCondition(idx) &&
            (jsonDataManager.Instance.getChapterRead(0,0) == 1 || jsonDataManager.Instance.getChapterRead(0, 1) == 1 || jsonDataManager.Instance.getChapterRead(0, 2) == 1 ||
            jsonDataManager.Instance.getChapterRead(1, 0) == 1 || jsonDataManager.Instance.getChapterRead(1, 1) == 1 || jsonDataManager.Instance.getChapterRead(1, 2) == 1 ||
            jsonDataManager.Instance.getChapterRead(2, 0) == 1 || jsonDataManager.Instance.getChapterRead(2, 1) == 1 || jsonDataManager.Instance.getChapterRead(2, 2) == 1 ||
            jsonDataManager.Instance.getChapterRead(3, 0) == 1 || jsonDataManager.Instance.getChapterRead(3, 1) == 1 || jsonDataManager.Instance.getChapterRead(3, 2) == 1 ||
            jsonDataManager.Instance.getChapterRead(4, 0) == 1 || jsonDataManager.Instance.getChapterRead(4, 1) == 1 || jsonDataManager.Instance.getChapterRead(4, 2) == 1 ||
            jsonDataManager.Instance.getChapterRead(5, 0) == 1 || jsonDataManager.Instance.getChapterRead(5, 1) == 1 || jsonDataManager.Instance.getChapterRead(5, 2) == 1 ||
            !jsonDataManager.Instance.getHomeMeet()) ) {//home
            return true;
        }
        if (idx == 3 &&
            (townCondition(idx) && !jsonDataManager.Instance.getLibraryMeet())) {//library
            return true;
        }
        
        if(idx == 4 &&
             (townCondition(idx) && !jsonDataManager.Instance.getFoodStreetMeet())){ //town
            return true;
        }
        if (idx == 5 &&
            (townCondition(idx) && !jsonDataManager.Instance.getKilnMeet()))
        { //town
            return true;
        }
        if (idx == 6 &&
            (townCondition(idx) && !jsonDataManager.Instance.getObserMeet()))
        { //town
            return true;
        }

        if (idx == 7 || idx == 8)//
        {
            if(getTownNewMark(1) || getTownNewMark(2) || getTownNewMark(3) || getTownNewMark(4) || getTownNewMark(5) || getTownNewMark(6))
                return true;
        }

        if (idx == 9 &&
           (townCondition(idx) && !jsonDataManager.Instance.getRecordArchiveMeet()))
        { // archieve
            return true;
        }
        if (idx == 10 &&
          (townCondition(idx) && !jsonDataManager.Instance.getMimicMeet()))
        { // mimic
            return true;
        }
        if (idx == 11 &&
           (townCondition(idx) && !jsonDataManager.Instance.getHangerMeet()))
        { // hanger
            return true;
        }
        if (idx == 12 &&
          (townCondition(idx) && !jsonDataManager.Instance.getDollPocketMeet()))
        { // dollpocket
            return true;
        }
        if (idx == 13 &&
          (townCondition(idx) && !jsonDataManager.Instance.getKeyMeet()))
        { // key
            return true;
        }
        if (idx == 14 &&
          (townCondition(idx)
          && !jsonDataManager.Instance.getLetterMeet()))
        { // letter
            return true;
        }
        if (idx == 0 || idx == 15)//
        {
            if (getTownNewMark(9) || getTownNewMark(10) || getTownNewMark(11) || getTownNewMark(12) || getTownNewMark(13) || getTownNewMark(14))
                return true;
        }
        return false;
    }
    private void shakeTownText(int idx)
    {
        townText[idx].GetComponent<hoverRotate>().shakeStart();
    }


    public void clickTownUI(int i)
    {
        if (i == 0) // 보통마을
        {
            setAnotherTown(1);
            i = 15;
        }
        if (i == 8) // 다른 마을
        {
            setAnotherTown(0);
            i = 7;
        }

        int curTownTemp2 = curTownIdx;
        AdventureReadyManager.Instance.exitAdventureReady();
        upDownManager.Instance.clickCharacterButton(-1);
        MapperManager.Instance.exitMapper();
        FoodStreetManager.Instance.exitFoodStreet();
        diceChangeManager.Instance.exitDiceChange();
        skillUpgradeManager.Instance.exitSkillUpgrade();

        TalkManager.Instance.resetTutorialArrow();

        if (i != 1 && jsonDataManager.Instance.getChapterRead(i, 2) == 1) 
        {
            TalkManager.Instance.makeTutorialLine(112f, -93f);
        }

        //1 : 타워 2 : 집 3: 도서관 4:음식거리  5: 주사위 변경 6 : 스킬 강화 7: 로비
        if (i == 1)
        {
            if (!jsonDataManager.Instance.getTowerMeet())
            {
                jsonDataManager.Instance.towerMeet();
                TalkManager.Instance.startTalk(17);
            }
            SoundManager_Sfx.Instance.playSound(0);
            for (int cloudIdx = 0; cloudIdx < cloudObj.Length; cloudIdx++) cloudObj[cloudIdx].GetComponent<cloudMove>().cloudStop();
            AdventureReadyManager.Instance.enterAdventureReady();
            curTownIdx = 1;
            // clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_tower_on");
        }
        if (i == 2)
        {
            SoundManager_Sfx.Instance.playSound(69);
            HomeManager.Instance.enterHome();
            curTownIdx = 2;
            //SoundManager_Main.Instance.stopSound(7);
            //fullUI.showFull("데모에선 막힌 구간입니다!\n본편을 기대해주세요!");
            //clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_home_on");
        }
        if (i == 3)
        {
            if (!jsonDataManager.Instance.getLibraryMeet())
            {
                jsonDataManager.Instance.libraryMeet();
                TalkManager.Instance.startTalk(1);
            }
            for (int cloudIdx = 0; cloudIdx < cloudObj.Length; cloudIdx++) cloudObj[cloudIdx].GetComponent<cloudMove>().cloudStop();
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-1500f, 0f, CameraManager.Instance.cameraPointZ()));
            LibraryManager.Instance.enterLibrary(0);
            curTownIdx = 3;
        }
        if (i == 4)
        {
            if (!jsonDataManager.Instance.getFoodStreetMeet())
            {
                jsonDataManager.Instance.foodStreetMeet();
                TalkManager.Instance.startTalk(71);
            }
            curTownIdx = 4;
            FoodStreetManager.Instance.enterFoodStreet();
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-500f, -1000f, CameraManager.Instance.cameraPointZ()));
            /*
            fullUI.showFull(6);
            SoundManager_Sfx.Instance.playSound(0);
            clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_town_on");
            */
        }

        if (i == 5)
        {
            if (!jsonDataManager.Instance.getKilnMeet())
            {
                jsonDataManager.Instance.kilnMeet();
                TalkManager.Instance.startTalk(144);
            }
            curTownIdx = 5;
            diceChangeManager.Instance.enterDiceChange();
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-500f, -1500f, CameraManager.Instance.cameraPointZ()));
        }
        if(i == 6)
        {
            if (!jsonDataManager.Instance.getObserMeet())
            {
                jsonDataManager.Instance.obserMeet();
                TalkManager.Instance.startTalk(145);
            }
            curTownIdx = 6;
            skillUpgradeManager.Instance.enterSkillUpgrade();
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-1000f, -1500f, CameraManager.Instance.cameraPointZ()));
        }

        if (i == 7) {
            for (int idx=2;idx<7;idx++)
            {
                if (townCondition(idx))
                {
                    
                    townLockImage[idx - 2].GetComponent<SpriteRenderer>().enabled = false;
                    townNameObj[idx - 1].SetActive(true);
                }
                else
                {
                    townLockImage[idx - 2].GetComponent<SpriteRenderer>().enabled = true;
                    townNameObj[idx - 1].SetActive(false);

                }
            }
            if (jsonDataManager.Instance.getChapterRead(2, 2) == 2) upperLandObj.Play("BrokenHome");
            else upperLandObj.Play("Default");
            if (jsonDataManager.Instance.getChapterRead(4, 2) == 2) upperLandAilObj.Play("OnlyAil");
            else upperLandAilObj.Play("Default");



            for (int newMarkIdx=0;newMarkIdx<8;newMarkIdx++)
            {
                if (getTownNewMark(newMarkIdx)) townNewMark[newMarkIdx].GetComponent<Animator>().Play("NewEvent");
                else townNewMark[newMarkIdx].GetComponent<Animator>().Play("Empty");
            }
            SoundManager_Sfx.Instance.playSound(0);
            CameraManager.Instance.updateInitPosition(new Vector3(-500f, -500f, CameraManager.Instance.cameraPointZ()));
            curTownIdx = 7;
            for (int cloudIdx = 0; cloudIdx < cloudObj.Length; cloudIdx++) cloudObj[cloudIdx].GetComponent<cloudMove>().cloudActive();
        }

        if (i == 9)
        {
            if (!jsonDataManager.Instance.getRecordArchiveMeet())
            {
                jsonDataManager.Instance.recordArchiveMeet();
                TalkManager.Instance.startTalk(53);
            }
            MapperManager.Instance.enterMapper();
            curTownIdx = 9;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-1000f, 0f, CameraManager.Instance.cameraPointZ()));
        }
        if (i == 10)
        {
            if (!jsonDataManager.Instance.getMimicMeet())
            {
                jsonDataManager.Instance.setMimicMeet(true);
                TalkManager.Instance.startTalk(156);
            }
            MimicManager.Instance.enterMimic();
            curTownIdx = 10;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-1500f, -1500f, CameraManager.Instance.cameraPointZ()));
        }

        if (i == 11)
        {
            if (!jsonDataManager.Instance.getHangerMeet())
            {
                jsonDataManager.Instance.hangerMeet();
                TalkManager.Instance.startTalk(157);
            }
            HangerManager.Instance.enterHanger();
            curTownIdx = 11;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-2000f, -1500f, CameraManager.Instance.cameraPointZ()));
        }
        if (i == 12)
        {
            if (!jsonDataManager.Instance.getDollPocketMeet())
            {
                jsonDataManager.Instance.setDollPocketMeet(true);
                TalkManager.Instance.startTalk(158);
            }
            DollPocketManager.Instance.enterDollPocket();
            curTownIdx = 12;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-2000f, -1000f, CameraManager.Instance.cameraPointZ()));
        }

        if(i == 13)
        {
            if (!jsonDataManager.Instance.getKeyMeet())
            {
                jsonDataManager.Instance.setKeyMeet(true);
            }
            BedRoomManager.Instance.enterBedRoom();
            curTownIdx = 13;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-2500f, -1000f, CameraManager.Instance.cameraPointZ()));
        }

        if(i == 14)
        {
            if (!jsonDataManager.Instance.getLetterMeet())
            {
                jsonDataManager.Instance.setLetterMeet(true);
            }
            LetterManager.Instance.enterLetter();
            curTownIdx = 14;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-2500f, -500f, CameraManager.Instance.cameraPointZ()));
        }

        if (i == 15)
        {
            curTownIdx = 15;
            SoundManager_Sfx.Instance.playSound(70);
            CameraManager.Instance.updateInitPosition(new Vector3(-1500f, -1000f, CameraManager.Instance.cameraPointZ()));

            for (int idx = 0; idx < 6; idx++)
            {
                if (townCondition(idx + 9))
                {
                    deskObj[idx].GetComponent<SpriteRenderer>().sprite = deskSprite[idx];
                    deskNameObj[idx].SetActive(true);
                }
                else
                {
                    deskObj[idx].GetComponent<SpriteRenderer>().sprite = deskLockSprite[idx];
                    deskNameObj[idx].SetActive(false);
                }
            }

            for (int newMarkIdx = 8; newMarkIdx < 16; newMarkIdx++)
            {
                if (getTownNewMark(newMarkIdx)) townNewMark[newMarkIdx].GetComponent<Animator>().Play("NewEvent");
                else townNewMark[newMarkIdx].GetComponent<Animator>().Play("Empty");
            }
            curTownIdx = 15;
            hoverOutUIBtn();
        }


        if (townSound[curTownIdx] != townSound[curTownTemp2]) {
            SoundManager_Main.Instance.stopSound(townSound[curTownTemp2]);
            SoundManager_Main.Instance.playSound(townSound[curTownIdx]);
        }
    }
    public void hoverInUIBtn(int i)
    {
        //0 : 타워 1 : 집 2: 도서관 3: 마을
        //shakeTownText(i);

        if (i == 1)
        {
            clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_tower_on");
        }
        if (i == 2)
        {
            if (jsonDataManager.Instance.getChapterRead(2, 2) != 2)
            {
                clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_homeNew_on");
            }
            else
            {
                clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_homeNew_on 1");
            }
        }
        if (i == 3)
        {
            clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_library_on");
        }
        if (i == 4)
        {
            clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_town_on");
        }
        if (i == 5)
        {
            clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_kiln_on");
        }
        if (i == 6)
        {
            clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/townUI/spr_town_obser_on");
        }

        if (i >= 9 && i<=14)
        {
            deskObj[i-9].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        }

    }
    public void hoverOutUIBtn()
    {
        clickAndImageChange.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        for (int i=0;i<deskObj.Length;i++)
        {
            deskObj[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        }
    }
    public void backToTownUI()
    {
        upDownManager.Instance.setInit(jsonDataManager.Instance.getMoney(), 0);

        for (int i = 0; i < cloudObj.Length; i++) cloudObj[i].GetComponent<cloudMove>().cloudActive();
        SoundManager_Main.Instance.playSound(7);
        setTownActive(true);
        if (CameraManager.Instance.getGoHomeButtonClicked())
        {
            clickTownUI(8);
        }
        else
        {
            clickTownUI(8);
        }
        
    }
    public void backToMain()
    {
        
        upDownManager.Instance.hoverOutUnderTitleButton();
        clickTownUI(8);
        clickTownUI(7);
        SoundManager_Sfx.Instance.playSound(0);
        CameraManager.Instance.updateInitPosition(new Vector3(-1500f, -500f, CameraManager.Instance.cameraPointZ()));
        SoundManager_Main.Instance.stopSound(7);
        SoundManager_Main.Instance.playSound(0);
        upDownManager.Instance.changeOption(3, true);
        setTownActive(false);
    }
    public void setTownActive(bool idx)
    {
        townActive = idx;
        upDownManager.Instance.activeTownUI(townActive);
    }
    public bool getTownActive()
    {
        return townActive;
    }
    // Start is called before the first frame update
    void Start()
    {
        anotherTown = 0;
        townActive = false;
        curTownIdx = 7;
        townSound[0] = 0;
        townSound[1] = 7; townSound[2] = 19; townSound[3] = 20;
        townSound[4] = 7; townSound[5] = 7; townSound[6] = 7; townSound[7] = 7;
        
        townSound[8] = 8;
        townSound[9] = 20; townSound[10] = 20; townSound[11] = 20;
        townSound[12] = 20; townSound[13] = 20; townSound[14] = 20; townSound[15] = 20;
        setTownActive(false);
        //Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
        //Screen.SetResolution(960, 540, FullScreenMode.Windowed);
        //Screen.SetResolution(960, 540, FullScreenMode.Windowed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
