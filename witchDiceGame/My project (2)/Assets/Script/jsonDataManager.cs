using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;
public class jsonDataManager : MonoBehaviour
{

    private static jsonDataManager instance = null;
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

    public static jsonDataManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }
    // Start is called before the first frame update
    private PlayerPlayData playerPlayData;
    private int[] witchPowerMoney = {0, 0, 0, 500, 100, 200, 500, 100, 200, 500, 100, 200, 500 };
    private string jsonFileName = "playerData3.json";

    private bool lanSetChk = true;
    [SerializeField]
    public GameObject languageSelectEntity;
    public GameObject[] languageSelectButton = new GameObject[4];
    public Sprite[] languageSelectButtonImage = new Sprite[2];
    public TextMeshProUGUI languageSelectDescText;
    public TextMeshProUGUI[] languageSelectButtonText = new TextMeshProUGUI[4];

    public int getPie()
    {
        return playerPlayData.getPieVal();
    }
    public void setPie(int val)
    {
        playerPlayData.setPieVal(val);
        SavePlayerDataToJson();
    }

    public int getEndingMeet(int idx)
    {
        return playerPlayData.getEndingMeet(idx);
    }
    public void setEndingMeet(int idx, int val)
    {
        playerPlayData.setEndingMeet(idx, val);
        SavePlayerDataToJson();
    }
    public bool getDollPocketMeet() { return playerPlayData.getDollPocketMeet(); }
    public void setDollPocketMeet(bool val) { playerPlayData.setDollPocketMeet(val); SavePlayerDataToJson(); }
    public bool getKeyMeet() { return playerPlayData.getKeyMeet(); }
    public void setKeyMeet(bool val) { playerPlayData.setKeyMeet(val); SavePlayerDataToJson(); }
    public bool getLetterMeet() { return playerPlayData.getLetterMeet(); }
    public void setLetterMeet(bool val) { playerPlayData.setLetterMeet(val); SavePlayerDataToJson(); }
    public int getEnemyMeet(int idx)
    {
        return playerPlayData.getEnemyMeet(idx - 10001);
    }
    public void setEnemyMeet(int idx, int val)
    {
        playerPlayData.setEnemyMeet(idx - 10001, val);
        SavePlayerDataToJson();
    }
    public int getSkinIdx(int idx)
    {
        return playerPlayData.getCharacterSkin(idx);
    }
    public void setSkinIdx(int idx, int val)
    {
        playerPlayData.setCharacterSkin(idx, val);
        SavePlayerDataToJson();
    }
    public int getEnemySkinIdx(int idx)
    {
        return playerPlayData.getCharacterEnemySkin(idx - 10001);
    }
    public void setEnemySkinIdx(int idx, int val)
    {
        playerPlayData.setCharacterEnemySkin(idx - 10001, val);
        SavePlayerDataToJson();
    }
    public bool getMimicMeet() { return playerPlayData.getMimicMeet(); }
    public void setMimicMeet(bool input) { playerPlayData.setMimicMeet(input); SavePlayerDataToJson(); }
    public int getItemMeet(int type, int idx) { return playerPlayData.getItemMeet(type, idx); }
    public void setItemMeet(int type, int idx) {
        if (playerPlayData.getItemMeet(type, idx) == 0)
        {
            playerPlayData.setItemMeet(type, idx, 1);
            SavePlayerDataToJson();
        }
    }
    public void readItemMeet(int type, int idx)
    {
        if (playerPlayData.getItemMeet(type, idx) == 1)
        {
            playerPlayData.setItemMeet(type, idx, 2);
            SavePlayerDataToJson();
        }
    }

    public float getHardModeSelect_Destiny(int idx)
    {
        return playerPlayData.getHardModeSelect_Destiny(idx);
    }
    public void setHardModeSelect_Destiny(int idx, float val)
    {
        playerPlayData.setHardModeSelect_Destiny(idx,val);
        SavePlayerDataToJson();
    }
    public int getDiceChangeCost(int curCharacterIdx, int idx)
    {
        return playerPlayData.getChangeDiceCost(curCharacterIdx, idx);
    }
    public void setDiceChangeCost(int curCharacterIdx, int idx, int val)
    {
        playerPlayData.setChangeDiceCost(curCharacterIdx, idx, val);
    }

    public int getWitchMeet() { return playerPlayData.getWitchMeet(); }
    public void setWitchMeet(int idx) { 
        playerPlayData.setWitchMeet(idx);
        SavePlayerDataToJson();
    }
    public int getLastMeet() { return playerPlayData.getLastMeet(); }
    public void setLastMeet(int idx) { 
        playerPlayData.setLastMeet(idx);
        SavePlayerDataToJson();
    }
    public void hoverInLanguageSelectButton(int idx)
    {
        languageSelectDescText.text = TalkManager.Instance.getDesc(idx, 278);
        languageSelectButton[idx].GetComponent<Image>().sprite = languageSelectButtonImage[1];
    }
    public void hoverOutLanguageSelectButton()
    {
        for (int i=0;i<4;i++)
        {
            languageSelectButton[i].GetComponent<Image>().sprite = languageSelectButtonImage[0];
        }
    }
    public void ClickLanguageSelectButton(int opt)
    {
        playerPlayData.setLanguage(opt);
        SavePlayerDataToJson();
        languageSelectEntity.SetActive(false);
    }
    private void Update()
    {
        if (!lanSetChk)
        {
            lanSetChk = true;
            languageSelectEntity.SetActive(true);
        }
    }

    void Start()
    {
        string fileName = Path.Combine(Application.persistentDataPath, jsonFileName);
        string preFileName = Path.Combine(Application.dataPath, jsonFileName);
        languageSelectEntity.SetActive(false);
        lanSetChk = true;

        if (!File.Exists(fileName))
        {
            playerPlayData = new PlayerPlayData();
            lanSetChk = false;

            /*
            SystemLanguage currentLang = Application.systemLanguage;

            switch (currentLang)
            {
                case SystemLanguage.Korean:
                    playerPlayData.setLanguage(0);
                    break;
                case SystemLanguage.Japanese:
                    playerPlayData.setLanguage(2);
                    break;
                case SystemLanguage.Chinese:
                    playerPlayData.setLanguage(3);
                    break;
                case SystemLanguage.ChineseSimplified:
                    playerPlayData.setLanguage(3);
                    break;
                case SystemLanguage.ChineseTraditional:
                    playerPlayData.setLanguage(3);
                    break;
                case SystemLanguage.English:
                    playerPlayData.setLanguage(1);
                    break;
                default:
                    playerPlayData.setLanguage(-1); // 지원하지 않는 언어는 기본 영어로 처리
                    break;
            }
            */
            playerPlayData.setLanguage(1);
            Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
            setScreenSize(4);
            SoundManager_Main.Instance.setBackgroundVolume(1.0f);
            if (File.Exists(preFileName))
            {
                LoadPlayerFromJson_pre();
            }
            SavePlayerDataToJson();
        }
        else
        {
            LoadPlayerFromJson();
        }

        optionManager.Instance.changeOption(1);
        optionManager.Instance.changeOption(2);
        optionManager.Instance.changeOption(3);
        optionManager.Instance.changeOption(4);
        optionManager.Instance.changeOption(5);
        optionManager.Instance.changeOption(0);

        if (getChapterRead(1, 2) != 2) {
            setCharacterSelect(1,0);
        }

        for (int i=0;i < playerPlayData.itemClickKey.Length;i++)
        {
            TalkManager.Instance.setKeyBoardBinding(0, i, getClickKey(0, i));
        }
        for (int i = 0; i < playerPlayData.skillClickKey.Length; i++)
        {
            TalkManager.Instance.setKeyBoardBinding(1, i, getClickKey(1, i));
        }

        TalkManager.Instance.setAutoSpeed(getTalkAutoSpeed());


        //TalkManager.Instance.setDescIdx(39);

    }
    public void changeMoney(int a)
    {
        //libraryMoneyDesc.GetComponent<TextMeshPro>().text = "$ "+ a.ToString();
    }

    public void SavePlayerDataToJson_pre()
    {
        string jsonData = JsonUtility.ToJson(playerPlayData);
        string path = Path.Combine(Application.dataPath, jsonFileName);
        File.WriteAllText(path, jsonData);
    }
    public void SavePlayerDataToJson()
    {
        string jsonData = JsonUtility.ToJson(playerPlayData);
        string path = Path.Combine(Application.persistentDataPath, jsonFileName);
        File.WriteAllText(path, jsonData);
    }
    public void LoadPlayerFromJson_pre()
    {
        string fileName = Path.Combine(Application.dataPath, jsonFileName);
        if (File.Exists(fileName))
        {
            string jsonFromFile = File.ReadAllText(fileName);
            PlayerPlayData temp = JsonUtility.FromJson<PlayerPlayData>(jsonFromFile);
            playerPlayData = new PlayerPlayData(temp);
        }
        SoundManager_Main.Instance.setBackgroundVolume(getBackgroundVol());
        SoundManager_Sfx.Instance.setSFXVolume(getSFXVol());
    }
    public void LoadPlayerFromJson()
    {
        string fileName = Path.Combine(Application.persistentDataPath, jsonFileName);
        if (File.Exists(fileName)) {
            string jsonFromFile = File.ReadAllText(fileName);
            PlayerPlayData temp = JsonUtility.FromJson<PlayerPlayData>(jsonFromFile);
            playerPlayData = new PlayerPlayData(temp);
        }
        SoundManager_Main.Instance.setBackgroundVolume(getBackgroundVol());
        SoundManager_Sfx.Instance.setSFXVolume(getSFXVol());
    }

    public float getBackgroundVol() { return this.playerPlayData.getBackgroundVol(); }
    public void setBackgroundVol(float input) { 
        this.playerPlayData.setBackgroundVol(input);
        SoundManager_Main.Instance.setBackgroundVolume(input);
        SavePlayerDataToJson(); 
    }

    public float getSFXVol() { return this.playerPlayData.getSFXVol(); }
    public void setSFXVol(float input) {
        SoundManager_Sfx.Instance.setSFXVolume(input);
        this.playerPlayData.setSFXVol(input); 
        SavePlayerDataToJson(); 
    }


    public int getScreenSize()
    {
        return playerPlayData.getScreenSize();
    }
    public void setScreenSize(int idx) { 
        playerPlayData.setScreenSize(idx);
        SavePlayerDataToJson();
    } 

    public int getMoney() { return playerPlayData.getMoney(); }
    public int getPowerPrice(int idx) { return witchPowerMoney[idx]; }
    public void addMoney(int addMoney) {

        playerPlayData.addMoney(addMoney);
        SavePlayerDataToJson();
    }
    public void setMoney(int money) { 
        playerPlayData.setMoney(money);
        SavePlayerDataToJson();
    }
    public int getPlayerCharacterToken(int destinyIdx)
    {
        return playerPlayData.playCharacterToken[destinyIdx];
    }
    public bool getPlayerCharacterAble(int destinyIdx)
    {
        return playerPlayData.playCharacterAble[destinyIdx];
    }
    public void setPlayerCharacterAble(int destinyIdx)
    {
        playerPlayData.playCharacterAble[destinyIdx] = true;
        SavePlayerDataToJson();
    }
    //마녀 능력 구매 관련
    public int checkWitchPower(int powerIdx)
    {
        if (this.playerPlayData.witchPower[powerIdx]) return 0; //이미 가지고 있으면 변경

        if (this.playerPlayData.getMoney() >= witchPowerMoney[powerIdx]) {//비소유지만 구매 가능한 경우
            return 1;
        }
        return 2; // 비소유면서 구매도 불가능한 경우
    }
    public bool buyWitchPower(int powerIdx) {
        if (!this.playerPlayData.witchPower[powerIdx] && this.playerPlayData.getMoney() >= witchPowerMoney[powerIdx]) //아직 구매안했고 돈이 있을 경우 구매
        {
            this.playerPlayData.witchPower[powerIdx] = true;
            this.playerPlayData.minusMoney(witchPowerMoney[powerIdx]);
            SavePlayerDataToJson();
            return true;
        }
        return false; //이미 있거나 돈 부족한 경우 구매 X
    }
    public void buyTest()
    {
        if (this.buyWitchPower(3)) {
            Debug.Log("buy third power! extra money :" + getMoney().ToString());
        }
        else
        {
            Debug.Log("no you cant buy  extra money :" + getMoney().ToString());
        }
    }

    public int getCurWitchPower(int idx)
    {
        return playerPlayData.curWitchPower[idx];
    }
    public void changeWitchPower(int idx1, int idx2)
    {
        playerPlayData.curWitchPower[0] = idx1;
        playerPlayData.curWitchPower[1] = idx2;
        SavePlayerDataToJson();
    }

    public void addCharacterToken(int idx, int addVal) {
        playerPlayData.addCharacterToken(idx, addVal);
        jsonDataManager.Instance.SavePlayerDataToJson();
    }

    public bool getStageWatched(int i)
    {
        return playerPlayData.getStageWatched(i);
    }
    public void setStageWatched(int i)
    {
        playerPlayData.setStageWatched(i);
        SavePlayerDataToJson();
    }
    public void downGradeRevive()
    {
        if (!playerPlayData.downGradeRevive) {
            TalkManager.Instance.startTalk(14);
            playerPlayData.downGradeRevive = true;
            SavePlayerDataToJson();
        }
    }
    public void tutorialRevive()
    {
        if (!playerPlayData.tutorialRevive)
        {
            TalkManager.Instance.startTalk(15);
            playerPlayData.tutorialRevive = true;
            SavePlayerDataToJson();
        }
    }
    // 0 - 0 : 아무것도 안함. 1 :처음 들어감 2: 중간 보스 클리어 3: 최종 보스 클리어 4: 올빼미 선배 조우 5: 올빼미 선배 쓰러트림 6: 기억 모두 봄.
    public int getChapterDid(int idx)
    {
        return playerPlayData.chapterDid[idx];
    }
    
    public bool setChapterDid(int chapterIdx, int num)
    {
        if ( chapterIdx < 6 && playerPlayData.chapterDid[chapterIdx] < num)
        {
            playerPlayData.chapterDid[chapterIdx] = num;
            SavePlayerDataToJson();
            return true;
        }
        return false;
    }
    public bool getTutorialDid()
    {
        return playerPlayData.getTutorialDid();
    }
    public void tutorialDid()
    {
        if (!playerPlayData.tutorialDid)
        {
            playerPlayData.tutorialDid = true;
            SavePlayerDataToJson();
        }
    }
    public bool getTowerMeet()
    {
        return playerPlayData.towerMeet;
    }
    public void towerMeet()
    {
        if (!playerPlayData.towerMeet)
        {
            playerPlayData.towerMeet = true;
            SavePlayerDataToJson();
        }
    }
    public bool getTowerEntry()
    {
        return playerPlayData.towerEntry;
    }
    public void towerEntry()
    {
        if (!playerPlayData.towerEntry) { 
            playerPlayData.towerEntry = true;
            SavePlayerDataToJson();
        }
    }
    
    public bool getLibraryMeet()
    {
        return playerPlayData.libraryMeet;
    }
    public bool getHomeMeet()
    {
        return playerPlayData.homeMeet;
    }
    public void HomeMeet()
    {
        if (!playerPlayData.homeMeet)
        {
            playerPlayData.homeMeet = true;
            SavePlayerDataToJson();
        }
    }
    public void libraryMeet()
    {
        if (!playerPlayData.libraryMeet)
        {
            playerPlayData.libraryMeet = true;
            SavePlayerDataToJson();
        }
    }
    public bool getOwlBattleWin()
    {
        return playerPlayData.owlBattleWin;
    }
    public void owlBattleWin()
    {
        if (!playerPlayData.owlBattleWin) { 
            playerPlayData.owlBattleWin = true;
            SavePlayerDataToJson();
        }
    }

    public bool getGraceBattleWin()
    {
        return playerPlayData.graceBattleWin;
    }
    public void graceBattleWin()
    {
        if (!playerPlayData.graceBattleWin)
        {
            playerPlayData.graceBattleWin = true;
            SavePlayerDataToJson();
        }
    }

    public bool getFirstGetCharacterPart()
    {
        return playerPlayData.firstGetCharacterPart;
    }
    public void firstGetCharacterPart()
    {
        if (!playerPlayData.getFirstGetCharacterPart())
        {
            playerPlayData.firstGetCharacterPart = true;
            SavePlayerDataToJson();
        }
    }

    public int getCurChapter()
    {
        if (playerPlayData.chapter1Read[2] == 2) return 1;
        if (playerPlayData.chapter2Read[2] == 2) return 2;
        if (playerPlayData.chapter3Read[2] == 2) return 3;
        if (playerPlayData.chapter4Read[2] == 2) return 4;
        if (playerPlayData.chapter5Read[2] == 2) return 5;
        if (playerPlayData.chapter6Read[2] == 2) return 6;
        return 0;
    }
    public int getChapterRead(int chapterIdx, int idx)
    {
        if (chapterIdx == 0) return playerPlayData.chapter1Read[idx];
        if (chapterIdx == 1) return playerPlayData.chapter2Read[idx];
        if (chapterIdx == 2) return playerPlayData.chapter3Read[idx];
        if (chapterIdx == 3) return playerPlayData.chapter4Read[idx];
        if (chapterIdx == 4) return playerPlayData.chapter5Read[idx];
        if (chapterIdx == 5) return playerPlayData.chapter6Read[idx];
        else return 0;
    }
    public void setChapterRead(int chapterIdx, int idx) {
        if (chapterIdx == 0) playerPlayData.chapter1Read[idx]++;
        if (chapterIdx == 1) playerPlayData.chapter2Read[idx]++;
        if (chapterIdx == 2) playerPlayData.chapter3Read[idx]++;
        if (chapterIdx == 3) playerPlayData.chapter4Read[idx]++;
        if (chapterIdx == 4) playerPlayData.chapter5Read[idx]++;
        if (chapterIdx == 5) playerPlayData.chapter6Read[idx]++;
        SavePlayerDataToJson();

    }
    public int getLanguage()
    {
        return this.playerPlayData.language;
    }
    public void setLanguage(int lan)
    {
        this.playerPlayData.setLanguage(lan);
        SavePlayerDataToJson();
    }
    public int getCharacterSelect(int idx)
    {
        return this.playerPlayData.getCharacterSelect(idx);
    }
    public void setCharacterSelect(int idx, int val) { 
        this.playerPlayData.setCharacterSelect(idx, val);
        SavePlayerDataToJson();
    }
    public bool getEventMeet(int idx) { if (idx < 8) return false;
        return playerPlayData.eventMeet[idx]; }
    public void setEventMeet(int idx) { playerPlayData.eventMeet[idx] = true; SavePlayerDataToJson(); }

    public void recordArchiveMeet()
    {
        playerPlayData.recordArchiveMeet = true;
        SavePlayerDataToJson();
    }
    public bool getRecordArchiveMeet()
    {
        return playerPlayData.recordArchiveMeet;
    }
    public bool getFoodStreetMeet()
    {
        return playerPlayData.foodStreetMeet;
    }
    public void foodStreetMeet()
    {
        playerPlayData.foodStreetMeet = true;
        SavePlayerDataToJson();
    }
    public bool getHangerMeet() { return playerPlayData.hangerMeet; }
    public void hangerMeet() { playerPlayData.setHangerMeet(); SavePlayerDataToJson(); }

    public void kilnMeet() { playerPlayData.setKilnMeet(); SavePlayerDataToJson(); }
    public void obserMeet() { playerPlayData.setObserMeet();SavePlayerDataToJson(); }
    public bool getKilnMeet() { return playerPlayData.getKilnMeet(); }
    public bool getObserMeet() { return playerPlayData.getObserMeet(); }

    public int getFoodStreetStat(int curCharacterIdx, int idx) { return playerPlayData.getFoodStreetStat(curCharacterIdx, idx); }
    public void setFoodStreetStat(int curCharacterIdx, int idx, int val) { playerPlayData.setFoodStreetStat(curCharacterIdx, idx, val); SavePlayerDataToJson(); }

    public KeyCode getClickKey(int opt, int idx)
    {
        return (KeyCode)playerPlayData.getClickKey(opt, idx);
    }
    public void setClickKey(int opt, int idx, KeyCode input)
    {
        if(!playerPlayData.setClickKey(opt, idx, (int)input))
        {
            //키보드 이미 사용중이라 적용 실패시
            fullUI.showFull(236);
        }
        else
        {
            SavePlayerDataToJson();
            TalkManager.Instance.setKeyBoardBinding(opt, idx, getClickKey(opt, idx));
        }
    }
    public float getTalkAutoSpeed()
    {
        return playerPlayData.talkAutoSpeed;   
    }
    public void setTalkAutoSpeed(float input)
    {
        playerPlayData.talkAutoSpeed = input;
        SavePlayerDataToJson();
    }

    public int getFontSize()
    {
        return playerPlayData.getFontSize();
    }
    public void setFontSize(int val)
    {
        this.playerPlayData.setFontSize(val);
        SavePlayerDataToJson();
    }
    public int getBattleShakeOpt()
    {
        return playerPlayData.getBattleShakeOpt();
    }
    public void setBattleShakeOpt(int val) { playerPlayData.setBattleShakeOpt(val); SavePlayerDataToJson(); }
    public bool getTalkAuto() { return playerPlayData.getTalkAuto(); }
    public void setTalkAuto(bool input) { playerPlayData.setTalkAuto(input);SavePlayerDataToJson(); }

    public bool getTalkIdxOnOff()
    {
        return playerPlayData.getTalkIdxOnOff();
    }
    public int getBattleOttogi()
    {
        return playerPlayData.getBattleOttogi();
    }
    public void setTalkIdxOnOff(bool input)
    {
        playerPlayData.setTalkIdxOnOff(input);
        SavePlayerDataToJson();
    }
    public void setBattleOttogi(int input)
    {
        BattleManager.Instance.setBattleOttogi(input);
        playerPlayData.setBattleOttogi(input);
        SavePlayerDataToJson();
    }

    public int getUpgradeSkillIdx(int characterIdx) { return playerPlayData.getUpgradeSkillIdx(characterIdx); }
    public int getUpgradeSkillDice(int characterIdx, int idx) { return playerPlayData.getUpgradeSkillDice(characterIdx, idx); }
    public int getUpgradeSkillDiceActive(int characterIdx) { return playerPlayData.getUpgradeSkillDiceActive(characterIdx); }
    public void setUpgradeSkillIdx(int characterIdx, int val) { playerPlayData.setUpgradeSkillIdx(characterIdx, val); SavePlayerDataToJson(); }
    public void setUpgradeSkillDice(int characterIdx, int idx, int val) { playerPlayData.setUpgradeSkillDice(characterIdx, idx, val); SavePlayerDataToJson(); }
    public void setUpgradeSkillDiceActive(int characterIdx, int val) { playerPlayData.setUpgradeSkillDiceActive(characterIdx, val); SavePlayerDataToJson(); }
    public class PlayerPlayData
    {
        public int language;
        public int screenSize = 1;
        public int fontSize = 2;
        public int battleShakeOpt = 1;
        public float backgroundVolume = 1.0f;
        public float SFXVolume = 1.0f;
        public int[] curWitchPower = new int[2];
        public int money = 0;
        public bool[] witchPower = new bool[100];
        public bool[] playCharacterAble = new bool[1000];
        public int[] playCharacterToken = new int[1000];
        public int[] characterSkin = new int[1000];
        public int[] enemyMeet = new int[10000];
        public int[] characterSkinEnemy = new int[10000];

        public bool dollPocketMeet = false;
        public bool keyMeet = false;
        public bool letterMeet = false;
        public int[] endingMeet = new int[3];

        public bool[] stageWatched = new bool[1000];
        public bool downGradeRevive = false;
        public bool tutorialRevive = false;
        public bool tutorialDid = false;
        public bool homeMeet = false;
        public bool towerMeet = false;
        public bool towerEntry = false;
        public bool libraryMeet = false;
        public bool owlBattleWin = false;
        public bool graceBattleWin = false;
        public bool firstGetCharacterPart = false;
        public int[] chapterDid = new int[6];
        public int[] chapter1Read = new int[3]; // 1챕터 각 스토리 대응. int값이 0이면 미해금. 1이면 스토리 막 개방 2면 스토리 종료
        public int[] chapter2Read = new int[3];
        public int[] chapter3Read = new int[3];
        public int[] chapter4Read = new int[3];
        public int[] chapter5Read = new int[3];
        public int[] chapter6Read = new int[3];

        public int[] characterSelect = new int[2];
        public bool[] eventMeet = new bool[50000];
        public bool recordArchiveMeet = false;
        public bool hangerMeet = false;

        public bool foodStreetMeet = false;
        public int[] foodStreetStat0 = new int[4]; //음식 거리에서 분배된 스탯값.
        public int[] foodStreetStat1 = new int[4]; //
        public bool talkAuto = false;

        public int[] itemClickKey = new int[13];
        public int[] skillClickKey = new int[9];

        public float talkAutoSpeed = 1.0f;

        public bool talkIdxOnOff = false;
        public int battleOttogi = 0;

        public int witchMeet = 0;
        public int lastMeet = 0;

        public bool kilnMeet = false;
        public int[] changeDiceCost0 = { 0, 0, 0, 0, 0, 0 };
        public int[] changeDiceCost1 = { 0, 0, 0, 0, 0, 0 };
        public int[] initItemIdx = { 0, 0, 0, 0, 0, 0 };

        public bool obserMeet = false;
        public int[] upgradeSkillIdx = { -1, -1 };
        public int[] upgradeSkillDice = { -1,-1,-1,-1};
        public int[] upgradeSkillDice2 = { -1, -1, -1, -1 };
        public int[] upgradeSkillDiceActive = { 0, 0};

        public float[] hardModeSelect_Destiny = { 0f, 25f, 0f, 66f };

        public int[] itemMeet0 = new int[1000];
        public int[] itemMeet1 = new int[1000];
        public int[] itemMeet2 = new int[1000];
        public int[] itemMeet3 = new int[1000];
        public int[] itemMeet4 = new int[1000];
        public int[] itemMeet5 = new int[1000];
        public int[] itemMeet6 = new int[1000];
        public int[] itemMeet7 = new int[1000];
        public bool mimicMeet = false;

        public int pieVal = 0;

        public int getPieVal() { return pieVal; }
        public void setPieVal(int pieVal) { this.pieVal = pieVal; }
        public int getEndingMeet(int idx)
        {
            return endingMeet[idx];
        }
        public void setEndingMeet(int idx, int val)
        {
            endingMeet[idx] = val;
        }

        public bool getDollPocketMeet(){ return dollPocketMeet; }
        public void setDollPocketMeet(bool val) { dollPocketMeet = val; }
        public bool getKeyMeet() { return keyMeet; }
        public void setKeyMeet(bool val) { keyMeet = val; }
        public bool getLetterMeet() { return letterMeet; }
        public void setLetterMeet(bool val) { letterMeet = val; }
        public int getEnemyMeet(int idx)
        {
            return enemyMeet[idx];
        }
        public void setEnemyMeet(int idx, int val) { enemyMeet[idx] = val; }

        public int getCharacterSkin(int idx)
        {
            return characterSkin[idx];
        }
        public void setCharacterSkin(int idx, int val)
        {
            characterSkin[idx] = val;
        }
        public int getCharacterEnemySkin(int idx)
        {
            return characterSkinEnemy[idx];
        }
        public void setCharacterEnemySkin(int idx, int val)
        {
            characterSkinEnemy[idx] = val;
        }
        public bool getMimicMeet() { return mimicMeet; }
        public void setMimicMeet(bool input) { mimicMeet = input; }
        public int getItemMeet(int type, int idx)
        {
            if (type == 0) return itemMeet0[idx];
            if (type == 1) return itemMeet1[idx];
            if (type == 2) return itemMeet2[idx];
            if (type == 3) return itemMeet3[idx];
            if (type == 4) return itemMeet4[idx];
            if (type == 5) return itemMeet5[idx];
            if (type == 6) return itemMeet6[idx];
            if (type == 7) return itemMeet7[idx];
            return 0;
        }
        public void setItemMeet(int type, int idx, int val)
        {
            if (type == 0) itemMeet0[idx] = val;
            if (type == 1) itemMeet1[idx] = val;
            if (type == 2) itemMeet2[idx] = val;
            if (type == 3) itemMeet3[idx] = val;
            if (type == 4) itemMeet4[idx] = val;
            if (type == 5) itemMeet5[idx] = val;
            if (type == 6) itemMeet6[idx] = val;
            if (type == 7) itemMeet7[idx] = val;
        }
        public float getHardModeSelect_Destiny(int idx)
        {
            return hardModeSelect_Destiny[idx];
        }
        public void setHardModeSelect_Destiny(int idx, float val) {
            hardModeSelect_Destiny[idx] = val;
        }

        public bool getHangerMeet() { return hangerMeet; }
        public void setHangerMeet() { hangerMeet = true; }
        public void setObserMeet() { obserMeet=true; }
        public bool getObserMeet() { return obserMeet; }
        public void setKilnMeet() { kilnMeet=true; }
        public bool getKilnMeet() { return kilnMeet; }

        public int getUpgradeSkillIdx(int idx) { return upgradeSkillIdx[idx]; }
        public int getUpgradeSkillDice(int characterIdx, int idx) { 
            if(characterIdx == 0) return upgradeSkillDice[idx];
            return upgradeSkillDice2[idx];
        }
        public int getUpgradeSkillDiceActive(int characterIdx) { 
            return upgradeSkillDiceActive[characterIdx]; 
        }

        public void setUpgradeSkillIdx(int characterIdx, int val) { upgradeSkillIdx[characterIdx] = val; }
        public void setUpgradeSkillDice(int characterIdx, int idx, int val) { 
            if(characterIdx == 0) upgradeSkillDice[idx] = val; 
            else upgradeSkillDice2[idx] = val;
        }

        public void setUpgradeSkillDiceActive(int characterIdx, int val) { 
            upgradeSkillDiceActive[characterIdx] = val; 
        }
        public int getChangeDiceCost(int characterIdx, int diceIdx)
        {
            if (characterIdx == 0) return changeDiceCost0[diceIdx];
            else return changeDiceCost1[diceIdx];
        }
        public void setChangeDiceCost(int characterIdx, int diceIdx, int val)
        {
            if(characterIdx == 0)changeDiceCost0[diceIdx] = val;
            if (characterIdx == 1) changeDiceCost1[diceIdx] = val;
        }

        public int getLastMeet()
        {
            return lastMeet;
        }
        public void setLastMeet(int i) { lastMeet = i; }
        public int getWitchMeet() { return witchMeet; }
        public void setWitchMeet(int idx) { witchMeet = idx; }
        public int getClickKey(int opt, int idx)
        {
            if (opt == 0) return itemClickKey[idx];
            if (opt == 1) return skillClickKey[idx];
            return 0;
        }
        public bool setClickKey(int opt, int idx, int newKey)
        {
            for (int i=0;i<itemClickKey.Length;i++)
            {
                if (newKey == itemClickKey[i]) return false;
            }
            for (int i = 0; i < skillClickKey.Length; i++)
            {
                if (newKey == skillClickKey[i]) return false;
            }
            
            if(opt == 0) itemClickKey[idx] = newKey;
            if (opt == 1) skillClickKey[idx] = newKey;

            return true;
        }

        public int setFontSize(int val)
        {
            this.fontSize = val;
            return fontSize;
        }
        public int getFontSize()
        {
            if (fontSize < 0) fontSize = 0;
            if (fontSize >= 3) fontSize = 0;
            return fontSize;
        }
        public int getFoodStreetStat(int curCharacterIdx, int idx)
        {
            if (curCharacterIdx == 0) return foodStreetStat0[idx]; 
            return foodStreetStat1[idx];
        }
        public void setFoodStreetStat(int curCharacterIdx, int idx, int val)
        {
            if (curCharacterIdx == 0) this.foodStreetStat0[idx] = val;
            else this.foodStreetStat1[idx] = val;
        }

        public void setCharacterSelect(int idx, int val)
        {
            characterSelect[idx] = val;
        }
        public int getCharacterSelect(int idx) { return characterSelect[idx]; }

        public void setBackgroundVol(float input) {  backgroundVolume = input;}
        public float getBackgroundVol(){ return backgroundVolume; }
        public void setSFXVol(float input) { SFXVolume = input; }
        public float getSFXVol() { return SFXVolume; }

        public int getChapterDid(int idx)
        {
            return chapterDid[idx];
        }
        public int getScreenSize()
        {
            return screenSize;
        }
        public void setScreenSize(int idx)
        {
            screenSize = idx;
        }
        public void setLanguage(int language)
        {
            this.language = language;
        }
        public void setChapterDid(int idx, int num)
        {
            if(chapterDid[idx] < num) chapterDid[idx] = num;
        }
        public PlayerPlayData()
        {
            this.hangerMeet = false;
            this.recordArchiveMeet = false;
            this.screenSize = 1;
            this.language = 1;
            this.money = 0;
            this.SFXVolume = 1.0f;
            this.backgroundVolume = 1.0f;
            curWitchPower[0] = 1;
            curWitchPower[1] = 2;
            this.witchPower[1] = true;
            this.witchPower[2] = true;
            for (int i = 3; i < witchPower.Length; i++) this.witchPower[i] = false;

            playCharacterAble[0] = true;
            playCharacterToken[0] = 1;
            for (int i = 1; i < playCharacterAble.GetLength(0); i++)
            {
                playCharacterAble[i] = false;
                playCharacterToken[i] = 0;
                
            }
            for (int i=0;i<characterSkin.Length;i++)
            {
                characterSkin[i] = -1;
            }
            for (int i=0;i<characterSkinEnemy.Length;i++)
            {
                characterSkinEnemy[i] = -1;
            }

            dollPocketMeet = false;
            keyMeet = false;
            letterMeet = false;
            for (int i=0;i<endingMeet.Length;i++)
            {
                endingMeet[i] = 0;
            }

            for (int i = 0; i < stageWatched.GetLength(0); i++)
            {
                stageWatched[i] = false;
            }
            for(int i=0;i<eventMeet.Length;i++) eventMeet[i] = false;
            downGradeRevive = false;
            tutorialRevive = false;
            tutorialDid = false;
            homeMeet = false;
            towerMeet = false;
            towerEntry = false;
            libraryMeet = false;
            owlBattleWin = false;
            graceBattleWin = false;
            firstGetCharacterPart = false;
            for (int i = 0; i < chapterDid.Length; i++) chapterDid[i] = 0;
            for (int i = 0; i < 3; i++)
            {
                chapter1Read[i] = 0;
                chapter2Read[i] = 0;
                chapter3Read[i] = 0;
                chapter4Read[i] = 0;
                chapter5Read[i] = 0;
                chapter6Read[i] = 0;
            }
            characterSelect[0] = 1; characterSelect[1] = 0;
            foodStreetMeet = false;
            for (int i = 0; i < foodStreetStat0.Length; i++)
            {
                foodStreetStat0[i] = 0;
                foodStreetStat1[i] = 0;
            }
            fontSize = 2;
            battleShakeOpt = 1;

            talkAuto = false;
            talkAutoSpeed = 1.0f;

            KeyCode[] itemKeys = new KeyCode[] { KeyCode.BackQuote, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5,
            KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9, KeyCode.Alpha0,KeyCode.Minus, KeyCode.Equals};
            KeyCode[] underKeys = new KeyCode[] { KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R,
            KeyCode.T, KeyCode.Y, KeyCode.U, KeyCode.I, KeyCode.O };

            for (int i=0;i<itemClickKey.Length;i++)
            {
                itemClickKey[i] = (int)itemKeys[i];
            }
            for (int i = 0; i < skillClickKey.Length; i++)
            {
                skillClickKey[i] = (int)underKeys[i];
            }

            talkIdxOnOff = false;

            lastMeet = 0;
            witchMeet = 0;
            battleOttogi = 0;

            for (int i=0;i<6;i++)
            {
                changeDiceCost0[i] = 0;
                changeDiceCost1[i] = 0;
                initItemIdx[i] = 0;
            }


            upgradeSkillIdx[0] = -1;
            upgradeSkillIdx[1] = -1;

            upgradeSkillDice[0] = -1;
            upgradeSkillDice[1] = -1;
            upgradeSkillDice[2] = -1;
            upgradeSkillDice[3] = -1;
            upgradeSkillDice2[0] = -1;
            upgradeSkillDice2[1] = -1;
            upgradeSkillDice2[2] = -1;
            upgradeSkillDice2[3] = -1;
            upgradeSkillDiceActive[0] = 0;
            upgradeSkillDiceActive[1] = 0;
            kilnMeet = false;
            obserMeet = false;

            setHardModeSelect_Destiny(0, 0);
            setHardModeSelect_Destiny(1, 0);
            setHardModeSelect_Destiny(3, 25f);
            setHardModeSelect_Destiny(2, 66f);

            for (int i=0;i<enemyMeet.Length;i++)
            {
                enemyMeet[i] = 0;
            }

            for (int i=0;i<itemMeet0.Length;i++)
            {
                itemMeet0[i] = 0; itemMeet1[i] = 0; itemMeet2[i] = 0; itemMeet3[i] = 0;
                itemMeet4[i] = 0; itemMeet5[i] = 0; itemMeet6[i] = 0; itemMeet7[i] = 0;
            }
            mimicMeet = false;
            pieVal = 0;
        }
        public PlayerPlayData(PlayerPlayData playerPlayerData)
        {
            this.hangerMeet =playerPlayerData.hangerMeet;
            this.recordArchiveMeet = playerPlayerData.recordArchiveMeet;
            this.screenSize = playerPlayerData.screenSize;
            this.money = playerPlayerData.money;

            this.SFXVolume = playerPlayerData.SFXVolume;
            this.backgroundVolume = playerPlayerData.backgroundVolume;

            curWitchPower[0] = playerPlayerData.curWitchPower[0];
            curWitchPower[1] = playerPlayerData.curWitchPower[1];
            for (int i = 0; i < witchPower.Length; i++) this.witchPower[i] = playerPlayerData.witchPower[i];
            playCharacterAble[0] = true;
            playCharacterToken[0] = 1;
            for (int i = 1; i < playerPlayerData.playCharacterAble.GetLength(0); i++)
            {
                playCharacterAble[i] = playerPlayerData.playCharacterAble[i];
                playCharacterToken[i] = playerPlayerData.playCharacterToken[i];
            }
            for (int i = 0; i < playerPlayerData.stageWatched.GetLength(0); i++)
            {
                stageWatched[i] = playerPlayerData.stageWatched[i];
            }
            for (int i = 0; i < playerPlayerData.eventMeet.Length; i++) eventMeet[i] = playerPlayerData.eventMeet[i];
            downGradeRevive = playerPlayerData.downGradeRevive;
            tutorialRevive = playerPlayerData.tutorialRevive;
            tutorialDid = playerPlayerData.tutorialDid;
            homeMeet = playerPlayerData.homeMeet;
            towerMeet = playerPlayerData.towerMeet;
            towerEntry = playerPlayerData.towerEntry;
            libraryMeet = playerPlayerData.libraryMeet;
            owlBattleWin = playerPlayerData.owlBattleWin;
            graceBattleWin = playerPlayerData.graceBattleWin;
            firstGetCharacterPart = playerPlayerData.firstGetCharacterPart;
            this.language = playerPlayerData.language;
            for (int i = 0; i < playerPlayerData.chapterDid.Length; i++) chapterDid[i] = playerPlayerData.chapterDid[i];
            for (int i = 0; i < 3; i++)
            {
                chapter1Read[i] = playerPlayerData.chapter1Read[i];
                chapter2Read[i] = playerPlayerData.chapter2Read[i];
                chapter3Read[i] = playerPlayerData.chapter3Read[i];
                chapter4Read[i] = playerPlayerData.chapter4Read[i];
                chapter5Read[i] = playerPlayerData.chapter5Read[i];
                chapter6Read[i] = playerPlayerData.chapter6Read[i];
            }
            characterSelect[0] = playerPlayerData.characterSelect[0]; 
            characterSelect[1] = playerPlayerData.characterSelect[1];
            foodStreetMeet = playerPlayerData.foodStreetMeet;
            for (int i = 0; i < playerPlayerData.foodStreetStat0.Length; i++)
            {
                foodStreetStat0[i] = playerPlayerData.foodStreetStat0[i];
                foodStreetStat1[i] = playerPlayerData.foodStreetStat1[i];
            }
            fontSize = playerPlayerData.fontSize;
            battleShakeOpt = playerPlayerData.battleShakeOpt;

            talkAuto = playerPlayerData.talkAuto;
            talkAutoSpeed = playerPlayerData.talkAutoSpeed;

            for (int i = 0; i < playerPlayerData.itemClickKey.Length; i++)
            {
                itemClickKey[i] = playerPlayerData.itemClickKey[i];
            }
            for (int i = 0; i < playerPlayerData.skillClickKey.Length; i++)
            {
                skillClickKey[i] = playerPlayerData.skillClickKey[i];
            }

            talkIdxOnOff = playerPlayerData.talkIdxOnOff;
            lastMeet = playerPlayerData.lastMeet;
            witchMeet = playerPlayerData.witchMeet;
            battleOttogi = playerPlayerData.battleOttogi;

            for (int i = 0; i < 6; i++)
            {
                changeDiceCost0[i] = playerPlayerData.changeDiceCost0[i];
                changeDiceCost1[i] = playerPlayerData.changeDiceCost1[i];
                initItemIdx[i] = playerPlayerData.initItemIdx[i];
            }
            upgradeSkillIdx[0] = playerPlayerData.upgradeSkillIdx[0];
            upgradeSkillIdx[1] = playerPlayerData.upgradeSkillIdx[1];
            upgradeSkillDice[0] = playerPlayerData.upgradeSkillDice[0];
            upgradeSkillDice[1] = playerPlayerData.upgradeSkillDice[1];
            upgradeSkillDice[2] = playerPlayerData.upgradeSkillDice[2];
            upgradeSkillDice[3] = playerPlayerData.upgradeSkillDice[3];
            upgradeSkillDice2[0] = playerPlayerData.upgradeSkillDice2[0];
            upgradeSkillDice2[1] = playerPlayerData.upgradeSkillDice2[1];
            upgradeSkillDice2[2] = playerPlayerData.upgradeSkillDice2[2];
            upgradeSkillDice2[3] = playerPlayerData.upgradeSkillDice2[3];
            upgradeSkillDiceActive[0] = playerPlayerData.upgradeSkillDiceActive[0];
            upgradeSkillDiceActive[1] = playerPlayerData.upgradeSkillDiceActive[1];

            kilnMeet = playerPlayerData.kilnMeet;
            obserMeet = playerPlayerData.obserMeet;

            for (int i=0;i < playerPlayerData.hardModeSelect_Destiny.Length;i++)
            {
                setHardModeSelect_Destiny(i, playerPlayerData.getHardModeSelect_Destiny(i));
            }
            for (int i = 0; i < playerPlayerData.itemMeet0.Length; i++)
            {
                itemMeet0[i] = playerPlayerData.getItemMeet(0,i);
                itemMeet1[i] = playerPlayerData.getItemMeet(1, i);
                itemMeet2[i] = playerPlayerData.getItemMeet(2, i);
                itemMeet3[i] = playerPlayerData.getItemMeet(3, i);
                itemMeet4[i] = playerPlayerData.getItemMeet(4, i);
                itemMeet5[i] = playerPlayerData.getItemMeet(5, i);
                itemMeet6[i] = playerPlayerData.getItemMeet(6, i);
                itemMeet7[i] = playerPlayerData.getItemMeet(7, i);
            }
            mimicMeet = playerPlayerData.mimicMeet;

            for (int i = 0; i < playerPlayerData.characterSkin.Length; i++)
            {
                characterSkin[i] = playerPlayerData.characterSkin[i];
            }
            for (int i = 0; i < playerPlayerData.characterSkinEnemy.Length; i++)
            {
                characterSkinEnemy[i] = playerPlayerData.characterSkinEnemy[i];
            }
            for (int i = 0; i < playerPlayerData.enemyMeet.Length; i++)
            {
                enemyMeet[i] = playerPlayerData.enemyMeet[i];
            }
            dollPocketMeet = playerPlayerData.dollPocketMeet;
            keyMeet = playerPlayerData.keyMeet;
            letterMeet = playerPlayerData.letterMeet;

            for (int i = 0; i < playerPlayerData.endingMeet.Length; i++)
            {
                endingMeet[i] = playerPlayerData.endingMeet[i];
            }

            pieVal = playerPlayerData.pieVal;
        }
        public bool getTalkIdxOnOff()
        {
            return talkIdxOnOff;
        }
        public void setTalkIdxOnOff(bool input) {
            talkIdxOnOff =input;
        }
        public int getBattleOttogi()
        {
            return battleOttogi;
        }
        public void setBattleOttogi(int input) { 
            battleOttogi=input;
        }
        public bool getTalkAuto() { return talkAuto; }
        public void setTalkAuto(bool input) { talkAuto = input; }
        public int getBattleShakeOpt()
        {
            return battleShakeOpt;
        }
        public void setBattleShakeOpt(int opt)
        {
            battleShakeOpt = opt;
        }
        public bool getFirstGetCharacterPart()
        {
            return firstGetCharacterPart;
        }
        public bool getTutorialDid()
        {
            return tutorialDid;
        }
        public void setTutorialDid()
        {
            tutorialDid = true;
        }

        public bool getStageWatched(int i)
        {
            return stageWatched[i];
        }
        public bool setStageWatched(int i)
        {
            return stageWatched[i] = true;
        }
        public int getMoney()
        {
            return money;
        }
        public void setMoney(int a) {
            money = a;
            jsonDataManager.Instance.changeMoney(this.money);
        }
        public void addMoney(int a)
        {
            money += a;
            jsonDataManager.Instance.changeMoney(this.money);
        }
        public void minusMoney(int a)
        {
            money -= a;
            jsonDataManager.Instance.changeMoney(this.money);
        }

        public void addCharacterToken(int idx, int addVal)
        { //캐릭터 토큰 얻은 경우
            playCharacterToken[idx] += addVal;
        }
    }

}
