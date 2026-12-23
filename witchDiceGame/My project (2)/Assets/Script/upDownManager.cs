using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AnimatedBattleText.Examples;
public class upDownManager : MonoBehaviour
{
    [SerializeField]
    public GameObject goldEntity;
    public TextMeshProUGUI goldText;
    public GameObject goldLogo;
    public GameObject jewelEntity;
    public TextMeshProUGUI jewelText;
    public GameObject jewelLogo;
    public int gold;
    public int jewel;

    [SerializeField]
    public GameObject[] underHoverBar = new GameObject[6]; //entity, picture, dice 0-3
    public TextMeshProUGUI underHoverBarTitle, underHoverBarDesc; // Title, desc

    [SerializeField]
    public GameObject upperBar;
    public GameObject[] upperHoverBar = new GameObject[6]; //entity, picture, dice 0-3
    public TextMeshProUGUI upperHoverBarTitle, upperHoverBarDesc; // Title, desc
    public GameObject upperBarCover;

    public GameObject[] upperItemTypeBar = new GameObject[4];
    public Sprite[] upperItemTypeBarSprite = new Sprite[6];

    [SerializeField]
    public GameObject underSkillEntity;
    public GameObject[] underSkillButton = new GameObject[8];
    public GameObject[] underSkillOutline = new GameObject[8];
    public GameObject underSkillCoverSet;
    public GameObject[] underSkillCover = new GameObject[8];
    public Sprite[] underSkillCoverSprite = new Sprite[8];
    public GameObject[] underSkillAble = new GameObject[4];
    public GameObject underBattleButton;
    public GameObject underBattleOutline;
    public GameObject underSkillDiceDescEntity;
    public GameObject[] underSkillDiceDescImage = new GameObject[4];
    public TextMeshProUGUI[] underSkillDiceDescText = new TextMeshProUGUI[4];

    [SerializeField]
    public GameObject underTownEntity;
    public GameObject[] underTownButton = new GameObject[8];
    public GameObject[] underTownOutline = new GameObject[8];
    public GameObject[] underTownNewMark = new GameObject[8];
    public int curTownIdx = 0;

    [SerializeField]
    public GameObject underTitleEntity;
    public GameObject[] underTitleButton = new GameObject[8];
    public GameObject[] underTitleOutline = new GameObject[8];
    public GameObject[] underTitleNewMark = new GameObject[8];
    public TextMeshProUGUI underTitleText;

    [SerializeField]
    public GameObject backBlackItem;
    public GameObject[] upperItemEff = new GameObject[12];
    public GameObject[] upperItemEffOrigin = new GameObject[12];
    public GameObject[] upperItemButton = new GameObject[12];
    public GameObject[] upperItemOutline = new GameObject[12];

    public GameObject bigDiceItemCharacterEntity;
    public GameObject[] bigDiceItemCharacterButton = new GameObject[4];
    public GameObject[] bigDiceItemCharacterOutline = new GameObject[4];
    public GameObject[] bigDiceItemCharacterEffOrigin = new GameObject[4];
    public GameObject[] bigDiceItemCharacterEff = new GameObject[4];

    public GameObject bigDiceItemCharacterInfo;
    public TextMeshProUGUI bigDiceItemCharacterHpText;
    public TextMeshProUGUI bigDiceItemCharacterArmorText;
    public TextMeshProUGUI bigDiceItemCharacterAtkText;
    public TextMeshProUGUI bigDiceItemCharacterMagText;
    public TextMeshProUGUI bigDiceItemCharacterSpdText;

    public GameObject bigDiceItemCharacterDiceEntity;
    public GameObject[] bigDiceItemCharacterDiceButton = new GameObject[6];
    public GameObject[] bigDiceItemCharacterDiceOutline = new GameObject[6];
    public GameObject[] bigDiceItemCharacterDiceEffOrigin = new GameObject[6];
    public GameObject[] bigDiceItemCharacterDiceEff = new GameObject[6];

    public GameObject bigDiceItemCharacterEquipEntity;
    public GameObject[] bigDiceItemCharacterEquipButton = new GameObject[2];
    public GameObject[] bigDiceItemCharacterEquipOutline = new GameObject[2];
    public GameObject[] bigDiceItemCharacterEquipEffOrigin = new GameObject[2];
    public GameObject[] bigDiceItemCharacterEquipEff = new GameObject[2];
    

    private int itemSelectDepth = 0;
    [SerializeField]
    public GameObject upperBarUI;

    [SerializeField]
    public GameObject upperItemTypeInitButton;
    public GameObject upperItemTypeInitOutline;
    public GameObject upperItemTypeEntity;
    public GameObject[] upperItemTypeButton = new GameObject[4];
    public GameObject[] upperItemTypeOutline = new GameObject[4];
    public bool itemTypeOnOff = false;
    public bool itemTypeButtonLock = false;

    public GameObject[] upperItemTypeButtonConsume = new GameObject[11];
    public GameObject[] upperItemTypeButtonDice = new GameObject[11];
    public GameObject[] upperItemTypeButtonEquip = new GameObject[11];
    public GameObject[] upperItemTypeButtonPassive = new GameObject[11];

    public GameObject[] upperItemTypeOutlineConsume = new GameObject[11];
    public GameObject[] upperItemTypeOutlineDice = new GameObject[11];
    public GameObject[] upperItemTypeOutlineEquip = new GameObject[11];
    public GameObject[] upperItemTypeOutlinePassive = new GameObject[11];

    [SerializeField]
    public GameObject backBlackSkill;
    public GameObject bigDiceSkillEntity;
    public GameObject[] bigDiceSkillButton = new GameObject[4];
    public GameObject[] bigDiceSkillArrow = new GameObject[2];
    public Sprite[] bigDiceSkillArrowSprite = new Sprite[4];
    public GameObject[] bigDiceSkillOutline = new GameObject[4];
    
    public GameObject[] bigDiceSkillState = new GameObject[4];
    public GameObject[] bigDiceSkillChain = new GameObject[3];

    [SerializeField]
    public GameObject bigDicePowerEntity;
    public GameObject[] bigDicePowerButton = new GameObject[8];
    public GameObject[] bigDicePowerOutline = new GameObject[8];
    public GameObject[] bigDicePowerState = new GameObject[8];
    public GameObject[] bigDicePowerChain = new GameObject[8];
    public GameObject[] bigDicePowerButtonEff = new GameObject[8];
    public GameObject[] bigDicePowerButtonEffOrigin = new GameObject[8];
    public GameObject bigDicePowerCancleObj;
    public GameObject[] bigDicePowerNextNum = new GameObject[8];

    [SerializeField]
    public GameObject characterEntity;
    public GameObject[] underCharacterButton = new GameObject[4];
    public GameObject[] underCharacterOutline = new GameObject[4];

    [SerializeField]
    public GameObject deleteChkEntity;
    public TextMeshProUGUI deleteChkText;
    public GameObject deleteBtnInit;
    public GameObject deleteBtnInitOutline;
    public GameObject[] deleteBtn = new GameObject[2];
    public GameObject[] deleteOutline = new GameObject[2];
    public TextMeshProUGUI deleteText;

    [SerializeField]
    public GameObject changeChkEntity;
    public GameObject changeBtnInit;
    public GameObject changeBtnInitOutline;
    public GameObject[] changeBtn = new GameObject[4];
    public GameObject[] changeOutline = new GameObject[4];

    [SerializeField]
    public GameObject characterExitBtn;
    public GameObject characterExitBtnOutline;

    [SerializeField]
    public GameObject skillExitBtn;
    public GameObject skillExitBtnOutline;

    [SerializeField]
    public GameObject itemExitBtn;
    public GameObject itemExitBtnOutline;

    [SerializeField]
    public GameObject powerExitBtn;
    public GameObject powerExitBtnOutline;

    private int lockState = 0; //0 : free  1: underbar hover  2: upperbar hover 3: battleMode  4: witchPower 
    private int curSkill = -1;
    private int curItemIdx = -1;
    private int curItemType = 0;
    private int curCharacterIdx = -1;

    private int deleteType = 0;

    private int curUnderBarOption = 0;
    private float goldRotateSize;
    private float jewelRotateSize;
    private float goldRotateVal;
    private float jewelRotateVal;

    private static upDownManager instance = null;

    [SerializeField]
    public GameObject exampleTextManager;

    [SerializeField]
    public GameObject[] wasteItemBtn = new GameObject[2];
    public GameObject wasteItemBoard;
    public GameObject wasteItemText;

    [SerializeField]
    public GameObject[] noSkillBtn = new GameObject[2];
    public GameObject noSkillBoard;
    public GameObject noSkillText;

    private Vector3 coverInitPoint;


    [SerializeField]
    public GameObject[] skillCoolTimeCover = new GameObject[8];
    public GameObject[] skillCoolTimeCoverOrigin = new GameObject[8];
    public GameObject[] skillCoolTimeCover2 = new GameObject[8];
    public GameObject[] skillCoolTimeCover2Origin = new GameObject[8];

    public void underSkillDescActive(bool onOff)
    {
        underSkillDiceDescEntity.GetComponent<Image>().raycastTarget = onOff;
        for(int i=2;i<underHoverBar.Length;i++) underHoverBar[i].GetComponent<Image>().raycastTarget = onOff;
    }
    public void setSkillCoolTimeCover(int idx, bool onOff, bool animOnOff)
    {
        if (!onOff)
        {
            skillCoolTimeCover[idx].SetActive(false);
            if (animOnOff)
            {
                skillCoolTimeCover2Origin[idx].GetComponent<Animator>().Play("Active");
            }
        }
        else
        {
            skillCoolTimeCover[idx].SetActive(true);
            if (animOnOff)
            {
                if (BattleManager.Instance.getMyCoolTime(idx) == 1)
                {
                    skillCoolTimeCoverOrigin[idx].GetComponent<Animator>().Play("Active");
                }
                else
                {
                    skillCoolTimeCoverOrigin[idx].GetComponent<Animator>().Play("Active2");
                }
            }
        }
    }
    public void setSkillCoolTimeOnlyOne(int idx) {
        skillCoolTimeCoverOrigin[idx].GetComponent<Animator>().Play("Default");
    }
    public void hoverInSkillCoolTime()
    {
        ToolBarManager.Instance.setToolBar(28);
    }
    public void hoverInSkillCoolTime(int idx)
    {
        ToolBarManager.Instance.setToolBarCooltime(idx);
    }
    public void hoverOutSkillCoolTime()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void activeSkillCoverImage(bool onOff)
    {
        if (onOff) underSkillCoverSet.SetActive(true);
        else underSkillCoverSet.SetActive(false);
    }
    public void activeNoSkillBoard()
    {
        noSkillBoard.SetActive(true);
        noSkillText.GetComponent<TextMeshProUGUI>().text = TalkManager.Instance.getDesc(207);
        hoverOutNoSkillNoButton();
        hoverOutNoSkillYesButton();
    }
    public void clickNoSkillYesButton()
    {
        battleStartTrue();
        clickNoSkillNoButton();
    }
    public void hoverInNoSkillYesButton()
    {
        noSkillBtn[0].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_yesBtn");
    }
    public void hoverOutNoSkillYesButton()
    {
        noSkillBtn[0].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_yesBtn_base");
    }

    public void clickNoSkillNoButton()
    {
        noSkillBoard.SetActive(false);
    }
    public void hoverInNoSkillNoButton()
    {
        noSkillBtn[1].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_noBtn");
    }
    public void hoverOutNoSkillNoButton()
    {
        noSkillBtn[1].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_noBtn_base");
    }

    public void tryWasteItem()
    {
        wasteItemBoard.SetActive(true);
        wasteItemText.GetComponent<TextMeshProUGUI>().text = TalkManager.Instance.getDesc(206);
        hoverOutWastItemNoButton();
        hoverInWastItemYesButton();
    }
    public void clickWasteItemNoButton()
    {
        wasteItemBoard.SetActive(false);
    }
    public void hoverInWastItemYesButton()
    {
        wasteItemBtn[0].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_yesBtn");
    }
    public void hoverOutWastItemYesButton()
    {
        wasteItemBtn[0].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_yesBtn_base");
    }

    public void hoverInWastItemNoButton()
    {
        wasteItemBtn[1].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_noBtn");
    }
    public void hoverOutWastItemNoButton()
    {
        wasteItemBtn[1].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_noBtn_base");
    }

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

    public static upDownManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 4; i++) optionOnOff[i] = false;
         backBlackSkill.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
        backBlackItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
        bigDiceSkillEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 327f, 0f);
        bigDicePowerCancleObj.SetActive(false);
        //hoverInItemTypeButton(curItemType);
        cancleChangeBtn();
        cancleDeleteBtn();
        changeOption(3, true);
        itemTypeButtonLock = false;
        curTownIdx = 7;

        goldRotateSize = 0f;
        jewelRotateSize = 0f;
        goldRotateVal =0f;
        jewelRotateVal=0f;

         //townName = {"Map-0", "Tower", "Home", "Library", "Town", "Kiln", "Observatory", "Hill",
         //                       "Map-1", "Archieve", "???", "???","???", "???", "???", "Hill",};
        /*
        townName[0] = "???";
        townName[1] = "Tower";
        townName[2] = "Home";
        townName[3] = "Library";
        townName[4] = "Town";
        townName[5] = "???";
        townName[6] = "???";
        townName[7] = "Hill";

        townName[8] = "???";
        townName[9] = "Archive";
        */
        initSet = false;

        clickWasteItemNoButton();
        clickNoSkillNoButton();

        deleteType = 0;
        setUpperBarLock(true);
    }

    private bool initSet = false;

    [SerializeField]
    public GameObject optionButton;
    public GameObject exitButton;
    public TextMeshProUGUI exitText;

    void Update()
    {
        if (!initSet)
        {
            initSet = true;
            if (!jsonDataManager.Instance.getTutorialDid())
            {
                TalkManager.Instance.resetTutorialArrow();
                TalkManager.Instance.makeTutorialArrow(0, new Vector3(-112 + (64 * 3) + 32, -55, 0), 0, 2);
            }
            TalkManager.Instance.makeTutorialLine(113f, -92f);
            hoverOutUnderTitleButton();
        }
        for (int i = 0; i < 12; i++)
        {
            upperItemEff[i].GetComponent<Image>().sprite = upperItemEffOrigin[i].GetComponent<SpriteRenderer>().sprite;
        }
        for (int i = 0; i < 8; i++)
        {
            bigDicePowerButtonEff[i].GetComponent<Image>().sprite =
               bigDicePowerButtonEffOrigin[i].GetComponent<SpriteRenderer>().sprite;
        }
        for (int i = 0; i < 4; i++)
        {
            bigDiceItemCharacterEff[i].GetComponent<Image>().sprite =
               bigDiceItemCharacterEffOrigin[i].GetComponent<SpriteRenderer>().sprite;
        }
        for (int i = 0; i < 6; i++)
        {
            bigDiceItemCharacterDiceEff[i].GetComponent<Image>().sprite =
               bigDiceItemCharacterDiceEffOrigin[i].GetComponent<SpriteRenderer>().sprite;
        }
       
        for (int i = 0; i < 2; i++)
        {
            bigDiceItemCharacterEquipEff[i].GetComponent<Image>().sprite =
                   bigDiceItemCharacterEquipEffOrigin[i].GetComponent<SpriteRenderer>().sprite;
        }

        for (int i=0;i<8;i++)
        {
            if(skillCoolTimeCover[i].activeSelf)skillCoolTimeCover[i].GetComponent<Image>().sprite = skillCoolTimeCoverOrigin[i].GetComponent<SpriteRenderer>().sprite;
            skillCoolTimeCover2[i].GetComponent<Image>().sprite = skillCoolTimeCover2Origin[i].GetComponent<SpriteRenderer>().sprite;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        moveBattleUI(moveArrY[0], underHoverBar[0]);
        moveBattleUI(moveArrY[1], upperHoverBar[0]);
        moveBattleUI(moveArrY[2], upperBar);
        moveBattleUI(moveArrY[3], upperBarCover);

        if (goldRotateSize > 0f) {
            goldRotateSize -= 1f;
            goldRotateVal += 0.5f;
            if (goldRotateVal > 100 * Mathf.PI) goldRotateVal -= 100.0f * Mathf.PI;
            goldLogo.GetComponent<RectTransform>().rotation = Quaternion.Euler(goldLogo.transform.rotation.x, goldLogo.transform.rotation.y, goldRotateSize * Mathf.Sin(goldRotateVal));
        }
        if(jewelRotateSize > 0f)
        {
            jewelRotateSize -= 1f;
            jewelRotateVal += 0.5f;
            if (jewelRotateVal > 100 * Mathf.PI) jewelRotateVal -= 100.0f * Mathf.PI;
            jewelLogo.GetComponent<RectTransform>().rotation = Quaternion.Euler(jewelLogo.transform.rotation.x, jewelLogo.transform.rotation.y, jewelRotateSize * Mathf.Sin(jewelRotateVal));
        }

        for (int i=0;i<4;i++)
        {
            bigDicePowerNextNum[i].GetComponent<Image>().sprite = BattleManager.Instance.myDiceStateUI[i].GetComponent<SpriteRenderer>().sprite;
            bigDicePowerNextNum[i+4].GetComponent<Image>().sprite = BattleManager.Instance.enemyDiceStateUI[i].GetComponent<SpriteRenderer>().sprite;
        }

    }

    public void goldJewelActive(bool onOff)
    {
        if (onOff)
        {
            goldEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 433f, 0);
            jewelEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 419f, 0);
        }
        else
        {
            goldEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1500f, 433f, 0);
            jewelEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(-1500f, 419f, 0);
        }
    }

    public void makeItemCharacterEff(int characterIdx, int opt, int val, int height)
    {
        if (opt >= 0)
        {
            bigDiceItemCharacterEffOrigin[characterIdx].GetComponent<Animator>().Play("2", -1, 0f);//("Active");
            bigDiceItemCharacterEff[characterIdx].GetComponent<Image>().sprite =
                  bigDiceItemCharacterEffOrigin[characterIdx].GetComponent<SpriteRenderer>().sprite;
            exampleTextManager.GetComponent<ExampleTextManager>().printConSumeItemUpgrade(characterIdx, opt, val, height);
        }
    }
    public void makeDiceItemCharacterEff(int characterIdx)
    {
        if (CharacterManager.Instance.getChracterChkCur(characterIdx) != null &&
            CharacterManager.Instance.getChracterChkCur(characterIdx).getCurState() == 0)
        {
            bigDiceItemCharacterEffOrigin[characterIdx].GetComponent<Animator>().Play("1", -1, 0f);//("Active");
            bigDiceItemCharacterEff[characterIdx].GetComponent<Image>().sprite =
                  bigDiceItemCharacterEffOrigin[characterIdx].GetComponent<SpriteRenderer>().sprite;
        }
    }
    public void makeItemCharacterDiceEff(int diceIdx)
    {
        bigDiceItemCharacterDiceEffOrigin[diceIdx].GetComponent<Animator>().Play("Active", -1, 0f);
        bigDiceItemCharacterDiceEff[diceIdx].GetComponent<Image>().sprite =
              bigDiceItemCharacterDiceEffOrigin[diceIdx].GetComponent<SpriteRenderer>().sprite;
    }
    public void makeItemCharacterEquipEff(int equipIdx)
    {
        bigDiceItemCharacterEquipEffOrigin[equipIdx].GetComponent<Animator>().Play("Active", -1, 0f);
        bigDiceItemCharacterEquipEff[equipIdx].GetComponent<Image>().sprite =
              bigDiceItemCharacterEquipEffOrigin[equipIdx].GetComponent<SpriteRenderer>().sprite;
    }
    public void clickExitButton()
    {
        if (!AdventureManager.Instance.getGiveUpAbleTotal())
        {
            return;
        }

        optionManager.Instance.unactiveOptionBoard();
        if (AdventureManager.Instance.getAdventureStartChk())
        {
            AdventureManager.Instance.clickGiveUpButton();
        }
        else if(TownManager.Instance.getTownActive())
        {
            TownManager.Instance.backToMain();
        }
        else
        {
            AdventureManager.Instance.activeExitButton();
        }
    }
    
    public void hoverInExitButton()
    {
        if (AdventureManager.Instance.getAdventureStartChk())
        {
            AdventureManager.Instance.hoverInExitButton();
            exitText.text = TalkManager.Instance.getDesc(260);
        }
        else
        {
            if (AdventureManager.Instance.getGiveUpAbleTotal())
            {
                exitButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_btn_backSwitch 2");
            }
            else
            {
                exitButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_btn_backSwitch 3");
            }
            if (upDownManager.Instance.getOptionOnOff(3))
            {
                exitText.text = TalkManager.Instance.getDesc(262);
            }
            else exitText.text = TalkManager.Instance.getDesc(261);
            //Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_ui_exitButton_on");
        }
    }
    public void hoverOutExitButton()
    {
        if (AdventureManager.Instance.getAdventureStartChk())
        {
            AdventureManager.Instance.hoverOutExitButton();
            exitText.text = TalkManager.Instance.getDesc(260);
        }
        else
        {
            if (AdventureManager.Instance.getGiveUpAbleTotal())
            {
                exitButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_btn_backSwitch 1");
            }
            else
            {
                exitButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_btn_backSwitch 3");
            }
            
            if (upDownManager.Instance.getOptionOnOff(3))
            {
                exitText.text = TalkManager.Instance.getDesc(262);
            }
            else exitText.text = TalkManager.Instance.getDesc(261);
            //= Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_ui_exitButton_off");
        }
    }
    public void hoverInOptionButton()
    {
        if (!optionManager.Instance.getOptionOn())
        {
            optionButton.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_ui_optionButton_on");
        }
        else
        {
            optionButton.GetComponent<Image>().sprite 
            = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_ui_optionExitButton_on");
        }
    }
    public void hoverOutOptionButton()
    {
        if (!optionManager.Instance.getOptionOn())
        {
            optionButton.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_ui_optionButton_off");
        }
        else
        {
            optionButton.GetComponent<Image>().sprite 
            = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_ui_optionExitButton_off");
        }
    }
    
    public void activeWitchPowerDice(int powerIdx, int diceIdx)
    {
        //not diceArr
        if (diceIdx < 0 || diceIdx >= 8) return;

        if (powerIdx == -1) { bigDicePowerButtonEffOrigin[diceIdx].GetComponent<Animator>().Play("Empty", -1, 0f); }
        else if(powerIdx == -2) { bigDicePowerButtonEffOrigin[diceIdx].GetComponent<Animator>().Play("selectStart", -1, 0f); }
        else { bigDicePowerButtonEffOrigin[diceIdx].GetComponent<Animator>().Play(powerIdx.ToString(), -1, 0f); }
        bigDicePowerButtonEff[diceIdx].GetComponent<Image>().sprite =
               bigDicePowerButtonEffOrigin[diceIdx].GetComponent<SpriteRenderer>().sprite;
    }
    public void activePassiveItem(int itemIdx, int opt)//opt 0 : before 1 : after 2 : just boom
    {
        if(opt == 0) upperItemEffOrigin[itemIdx].GetComponent<Animator>().Play("Active_passive", -1, 0f);
        else if (opt == 1) upperItemEffOrigin[itemIdx].GetComponent<Animator>().Play("Active_passive_2", -1, 0f);
        else upperItemEffOrigin[itemIdx].GetComponent<Animator>().Play("Active", -1, 0f);
    }
    public void resetPassiveItemEff()
    {
        for(int i=0;i<upperItemEffOrigin.Length;i++) upperItemEffOrigin[i].GetComponent<Animator>().Play("none", -1, 0f);
    }
    public void resetUI()
    {
        clickItem(-1);
        clickItem(-1);
        clickCharacterButton(-1);
    }

    //underBarhover, upperBarhover, upperBarEntity
    private float[] moveArrY = { -2f, 225f, 555f, 9f};
    private bool upperBarLock = false;
    public void setUpperBarLock(bool onOff)
    {

        upperBarLock = onOff;
        if (onOff)
        {
            hoverOutUpperItemTypeInit();
            upperBarInventoryChangeNum(0);
            onOffUI(3, 0);
            onOffUI(2, 0);
            onOffUI(1, 2);
        }
        else
        {
            for (int i=0; i<11 ; i++)
            {
                upDownManager.Instance.activePassiveItem(i, -1);
            }
            upperBarInventoryChangeNum(itemManager.Instance.getItemMaxNum());
            onOffUI(3, 1);
            onOffUI(2, 1);
            onOffUI(1, 0);
        }
    }
    public void onOffUI(int idx, int opt) {
        moveArrY[idx] = moveConstY[opt, idx];
    }
    //off, on
    private float[,] moveConstY = {
        {-2f, 225f, 226f, 0f},
        { 58f, 168f, 219f, 50f},
        { 0f,300f, 0f, 0f},
    };

    public void rotateGold()
    {
        goldRotateSize = 30f;
        goldRotateVal = 0f;
    }

    public void rotateJewel()
    {
        jewelRotateSize = 30f;
        jewelRotateVal = 0f;
    }

    public void hoverInWitchHatButton()
    {
        ToolBarManager.Instance.setToolBar(TalkManager.Instance.getDesc(91), TalkManager.Instance.getDesc(40),
           Resources.Load<Sprite>("sprite/townImage/spr_Destiny Change"));
    }
    public void hoverOutWitchHatButton()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void hoverInAdventureWitchPowerButton()
    {
        ToolBarManager.Instance.setToolBar(TalkManager.Instance.getDesc(91), TalkManager.Instance.getDesc(48) + AdventureManager.Instance.getWitchHatClickNum() + ")",
           Resources.Load<Sprite>("sprite/townImage/spr_Destiny Change"));
        if(AdventureManager.Instance.getWitchHatClickNum() > 6) ToolBarManager.Instance.setToolBarJewelImage(6);
        else ToolBarManager.Instance.setToolBarJewelImage(AdventureManager.Instance.getWitchHatClickNum());
    }
    public void clickWitchPowerButton(int idx)
    {
        BattleManager.Instance.hoverInWitchPowerNum(idx);
    }
    public void hoverOutAdventureWitchPowerButton()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void hoverInWitchPowerButton()
    {
        int powerIdx = BattleManager.Instance.getCurWitchPower();
        hoverInWitchPowerButton(powerIdx);
    }
    public void hoverInWitchPowerButton(int powerIdx)
    {
        if (BattleManager.Instance.witchPowerAble(powerIdx))
        {
            ToolBarManager.Instance.setToolBar(powerName[powerIdx], TalkManager.Instance.getDesc(41 + powerIdx), Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerSmall/spr_witchPowerSmall_" + powerName[powerIdx]));
            ToolBarManager.Instance.setToolBarJewelImage(BattleManager.Instance.getCurWitchPowerNeedJewel());
        }
    }
    public void hoverOutWitchPowerButton()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    [SerializeField]
    public Sprite[] townSprite = new Sprite[16];
    private string[] townName = {"Move To Desk", "Tower", "Home", "Library", "Town", "Kiln", "Observatory", "Hill",
                                "Move To Map","Archive", "Pocket Mimic" ,"Hanger","Doll Pocket","Key", "Letter", "Desk",};
    
    public void hoverInUnderTownButton(int idx)
    {
        underSkillDescActive(false);
        if (TownManager.Instance.townCondition(idx + TownManager.Instance.getAnotherTown() * 8)) // chapter1 clear
        {
            TownManager.Instance.hoverInUIBtn(idx + TownManager.Instance.getAnotherTown() * 8);
            skillDescUpdate("none", 0, 0, 0, 0, townName[TownManager.Instance.getAnotherTown() * 8 + idx], TalkManager.Instance.getDesc(30 + ( TownManager.Instance.getAnotherTown() * 252) + idx));
            underHoverBar[1].GetComponent<Image>().sprite = townSprite[TownManager.Instance.getAnotherTown() * 8 + idx];
        }
        else
        {
            skillDescUpdate("none", 0, 0, 0, 0,"???", TalkManager.Instance.getDesc(38));
            underHoverBar[1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_" + "lock");
        }
        
        underTownOutline[idx].GetComponent<Image>().sprite
                        = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
         
        onOffUI(0, 1);
    }
    public void hoverOutUnderTownButton()
    {
        underSkillDescActive(true);
        for (int i = 0; i < underTownButton.Length; i++) {
            if (TownManager.Instance.townCondition(i + TownManager.Instance.getAnotherTown() * 8))
            {
                underTownButton[i].GetComponent<Image>().sprite = townSprite[i + TownManager.Instance.getAnotherTown() * 8];
            }
            else
            {
                underTownButton[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_lock");
            }  
            underTownOutline[i].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        underTownOutline[curTownIdx % 8].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");

        TownManager.Instance.hoverOutUIBtn();
        skillDescUpdate("none", 0, 0, 0, 0, "", "");
        onOffUI(0, 0);
        if (TownManager.Instance.getAnotherTown() == 0)
        {
            for (int i = 0; i < 8; i++) // new mark 관련
            {
                if (TownManager.Instance.getTownNewMark(i))
                {
                    underTownNewMark[i].GetComponent<Image>().sprite
                        = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_newMark");
                }
                else
                {
                    underTownNewMark[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
                }

            }
        }
        else
        {
            for (int i = 0; i < 8; i++) // new mark 관련
            {
                if (TownManager.Instance.getTownNewMark(i + 8))
                {
                    underTownNewMark[i].GetComponent<Image>().sprite
                        = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_newMark");
                }
                else
                {
                    underTownNewMark[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
                }

            }
        }
       
    }
    public void clickUnderTitleButton(int idx)
    {
        clickUpperItemTypeInit(false);
        AdventureManager.Instance.mainExitButton(false);
        
        
        if (jsonDataManager.Instance.getTutorialDid())
        {
            
            
            if (idx == 0) AdventureManager.Instance.activeTutorialButton(true);
            if (idx == 1) TalkManager.Instance.clickWishlist();
            if (idx == 7) AdventureManager.Instance.mainPlayButton(false);
            
        }
        else
        {
            if (idx == 0) TalkManager.Instance.clickWishlist();
            if (idx == 7)
            {
                TalkManager.Instance.resetTutorialArrow();
                AdventureManager.Instance.mainPlayButton(true);
            }
        }
        
    }
    [SerializeField]
    public GameObject mainhwaObj;
    public void hoverInUnderTitleButton(int idx)
    {
        if (jsonDataManager.Instance.getTutorialDid())
        {
            if(idx == 0) skillDescUpdate("none", 0, 0, 0, 0, "Tutorial", TalkManager.Instance.getDesc(123));
            else if(idx == 1) skillDescUpdate("none", 0, 0, 0, 0, "Steam Wishlist", TalkManager.Instance.getDesc(153));
            else if(idx == 7) skillDescUpdate("none", 0, 0, 0, 0, townName[idx], TalkManager.Instance.getDesc(30 + idx));
            else skillDescUpdate("none", 0, 0, 0, 0, "???", TalkManager.Instance.getDesc(38));

            if(idx ==0 || idx == 1 || idx == 7)
            {
                mainhwaObj.GetComponent<mainhwa>().witchError(true);
            }

        }
        else
        {
            if (idx == 7)  skillDescUpdate("none", 0, 0, 0, 0, "Tutorial", TalkManager.Instance.getDesc(123));
            else if (idx == 0) skillDescUpdate("none", 0, 0, 0, 0, "Steam Wishlist", TalkManager.Instance.getDesc(153));
            else skillDescUpdate("none", 0, 0, 0, 0, "???", TalkManager.Instance.getDesc(38));

            if (idx == 0 || idx == 7)
            {
                mainhwaObj.GetComponent<mainhwa>().witchError(true);
            }
        }

       

        underHoverBar[1].GetComponent<Image>().sprite = underTitleButton[idx].GetComponent<Image>().sprite;

        underTitleOutline[idx].GetComponent<Image>().sprite
             = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        onOffUI(0, 1);
    }
    public void hoverOutUnderTitleButton()
    {
        for (int i = 0; i < 8; i++) //new mark 다 초기화
        {
            underTitleOutline[i].GetComponent<Image>().sprite
               = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            underTitleNewMark[i].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            underTitleButton[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_" + "lock");
        }

        if (!jsonDataManager.Instance.getTutorialDid()) { // 아직 아무것도 안된 경우 튜토리얼만 열어두기.
            underTitleNewMark[7].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_newMark");
            underTitleButton[7].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_deleteInitBtn");
            underTitleButton[0].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_SteamBtn");
        }
        else
        {
            underTitleButton[0].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_deleteInitBtn");
            underTitleButton[1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_SteamBtn");
            underTitleButton[7].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_Hill");
        }
        mainhwaObj.GetComponent<mainhwa>().witchError(false);
        skillDescUpdate("none", 0, 0, 0, 0, "", "");
        onOffUI(0, 0);
    }
    public void activeTownUI(bool input) {
        
        if (input) {
            hoverOutUnderTownButton();
            underTownEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 18f, 0f);
        }
        else
        {
            underTownEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, -50f, 0f);
        }
    }

   
    public void clickUnderTownButton(int idx)
    {
        if (TownManager.Instance.getAnotherTown() == 1) idx += 8;

        clickUpperItemTypeInit(false);
        if (TownManager.Instance.townCondition(idx))
        {
            if (idx != 0 && idx != 8) curTownIdx = idx;
            else curTownIdx = 7 + (idx / 8);
            TownManager.Instance.clickTownUI(idx);
            hoverOutUnderTownButton();
        }
        else
        {
            fullUI.showFull(6);
        }
    }

    public Character getCharacter(int idx)
    {
        if (!AdventureManager.Instance.getBattleEventChk()) return CharacterManager.Instance.getCharacter(idx);
        else return BattleManager.Instance.getCharacter(idx);
    }
    public bool getCharacterExist(int idx)
    {
        return (getCharacter(idx) != null && getCharacter(idx).getCurState() == 0);
    }
    #region
    public void cancleChangeBtn()
    {
        changeChkEntity.SetActive(false);
    }

    public void setItemTypeButtonLock(bool onOff)
    {
        if (onOff)
        {
            deleteType = 0;
            hoverOutNewItemTypeButton(0);
        }
        itemTypeButtonLock = onOff;
    }

    public void hoverInUpperItemTypeInit()
    {
        if (upperBarLock) return;
        upperItemTypeInitOutline.GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_bagSelect_outline");
        ToolBarManager.Instance.setToolBar(16);
    }
    public void hoverOutUpperItemTypeInit() {
        upperItemTypeInitOutline.GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void addGold(int a)
    {
        rotateGold();
        gold += a;
        int goldTemp = gold;
        if (gold < 0) goldTemp = 0;
        goldText.text = goldTemp.ToString();
    }

    public void addJewel(int a)
    {
        rotateJewel();
        jewel += a;
        int jewelTemp = jewel;
        jewelText.text = jewelTemp.ToString();
    }

    public void setInit(int goldVal, int jewelVal)
    {
        gold = goldVal;
        jewel = jewelVal;
        goldText.text = gold.ToString();
        jewelText.text = jewel.ToString();
    }

    public void upperBarInventoryChangeNum(int itemBoxNum)
    {
        float leftSideX = 148.5f - (itemBoxNum * 13.5f);
        if (upperBarLock)
        {
            for (int i = 0; i < 11; i++)
            {
                    upperItemEff[i].GetComponent<RectTransform>().localPosition = new Vector3(leftSideX + (i * 27f), 10000f, 0f);
                    upperItemOutline[i].GetComponent<RectTransform>().localPosition = new Vector3(leftSideX + (i * 27f) - 81f, 10000f, 0f);
            }
            return;
        }
        
        for (int i=0;i<11;i++)
        {
            if (i<itemBoxNum)
            {
                upperItemEff[i].GetComponent<RectTransform>().localPosition = new Vector3(leftSideX + (i * 27f), 0f, 0f);
                upperItemOutline[i].GetComponent<RectTransform>().localPosition = new Vector3(leftSideX + (i * 27f) - 81f, 0f, 0f);
            }
            else
            {
                upperItemEff[i].GetComponent<RectTransform>().localPosition = new Vector3(leftSideX + (i * 27f), 10000f, 0f);
                upperItemOutline[i].GetComponent<RectTransform>().localPosition = new Vector3(leftSideX + (i * 27f) - 81f, 10000f, 0f);
            }
        }
    }
    public void clickUpperItemTypeInit(bool onOff)
    {
        if (upperBarLock) return;
        if (AdventureManager.Instance.getTutorial() == 12)
        {
            return;
        }
        if (onOff && itemTypeButtonLock)
        {
            Debug.Log("why?");
            return;
        }
        itemTypeOnOff = onOff;
        AdventureManager.Instance.clickAdventureChangeToolbar();
        if (!onOff)
        {
            upperItemTypeEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(-150f, 2700f, 0f);
        }
        else
        {
            clickItem(-1);
            clickItem(-1);
            if (AdventureManager.Instance.getBattleEventChk())
            {
                BattleManager.Instance.setCurClickSkill(-1);
            }
            itemManager.Instance.updateTypeInventory();
            upperItemTypeEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(-150f, 158f, 0f);
        }
    }
    public void clickUpperItemTypeInit()
    {
        if (upperBarLock) return;
        if (itemTypeButtonLock)
        {
            Debug.Log("why?");
            return;
        }

        if (curItemType == 0)
        {
            clickItemTypeButton(3);
        }
        else
        {
            clickItemTypeButton(0);

        }
        //itemTypeOnOff = !itemTypeOnOff;
        //clickUpperItemTypeInit(itemTypeOnOff); 기존 전체 인벤토리 열던 버튼
    }

    public void hoverInNewItemTypeButton(int idx)
    {
        if (itemTypeButtonLock) return;
        if (idx == 0) upperItemTypeBar[1].GetComponent<Image>().sprite = upperItemTypeBarSprite[0];
        if (idx == 1) upperItemTypeBar[2].GetComponent<Image>().sprite = upperItemTypeBarSprite[1];
        if (idx == 2)
        {
            if(deleteType == 0) upperItemTypeBar[3].GetComponent<Image>().sprite = upperItemTypeBarSprite[2];
            if (deleteType == 1) upperItemTypeBar[3].GetComponent<Image>().sprite = upperItemTypeBarSprite[5];
        }
    }
    public void hoverOutNewItemTypeButton(int idx)
    {
        if (curItemType == 0)
        {
            upperItemTypeBar[1].GetComponent<Image>().sprite = upperItemTypeBarSprite[0];
            upperItemTypeBar[2].GetComponent<Image>().sprite = upperItemTypeBarSprite[4];
        }
        else if (curItemType == 3)
        {
            upperItemTypeBar[2].GetComponent<Image>().sprite = upperItemTypeBarSprite[1];
            upperItemTypeBar[1].GetComponent<Image>().sprite = upperItemTypeBarSprite[3];
        }
        if (deleteType == 0) upperItemTypeBar[3].GetComponent<Image>().sprite = upperItemTypeBarSprite[5];
        if (deleteType == 1) upperItemTypeBar[3].GetComponent<Image>().sprite = upperItemTypeBarSprite[2];
    }
    public void clickNewItemTypeButton(int idx)
    {
        if (itemTypeButtonLock) return;
        if (idx == 0)
        {
            clickItemTypeButton(0);
        }
        if (idx == 1)
        {
            clickItemTypeButton(3);
        }
        if(idx == 2)
        {
            if(deleteType ==0) deleteType = 1;
            else if (deleteType == 1) deleteType = 0;
            clickItemTypeButton(curItemType);
        }
        hoverOutNewItemTypeButton(0);
    }

    public void hoverInChangeBtn(int i)
    {
        changeOutline[i].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
       
    }

    public void hoverOutChangeBtn(int input)
    {
        for (int i = 0; i < 4; i++)
        {
            if (curCharacterIdx != i)
            {
                changeOutline[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            }
            else
            {
                changeOutline[i].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            }
        }
    }

    public void clickChangeBtn(int i)
    {
        

        changeChkEntity.SetActive(false);
        if (i != -1)
        {
            itemManager.Instance.swapCharacter(curCharacterIdx, i);
            clickCharacterButton(i);
            clickChangeInitBtn();
        }
    }

    public void hoverInChangeInitBtn()
    {
        if (AdventureManager.Instance.getBattleEventChk())
        {
            return;
        }
        changeBtnInitOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBar(
            TalkManager.Instance.getDesc(87),
            TalkManager.Instance.getDesc(89),
            Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_changeInitBtn"));
        //itemManager.Instance.hoverInSwapOrDelete(0);
    }

    public void hoverOutChangeInitBtn()
    {
        changeBtnInitOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        itemManager.Instance.hoverOutDesc();
    }
    public void clickChangeInitBtn()
    {
        if (AdventureManager.Instance.getBattleEventChk())
        {
            //clickCharacterButton(-1);
            return;
        }
        changeChkEntity.SetActive(true);
        for (int characterSelectIdx = 0; characterSelectIdx < 4; characterSelectIdx++)
        {
            Character tempCharacter = CharacterManager.Instance.getCharacter(characterSelectIdx);
            if (tempCharacter == null || tempCharacter.getCurState() != 0)
            {
                changeBtn[characterSelectIdx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_no_face");
            }
            else
            {
                if (Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + tempCharacter.getName() + "_face") != null)
                {
                    changeBtn[characterSelectIdx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + tempCharacter.getName() + "_face");
                }
                else { changeBtn[characterSelectIdx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_noImage_face"); }
            }
        }
        hoverOutChangeBtn(0);
    }


    public void hoverInDeleteBtn(int i)
    {
        if (AdventureManager.Instance.getBattleEventChk())
        {
            return;
        }
        deleteOutline[i].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_yesBtn_outline");
        
    }
    public void hoverOutDeleteBtn()
    {
        deleteOutline[0].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        deleteOutline[1].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
    }

    public void hoverInItemExitBtn()
    {
        itemExitBtnOutline.GetComponent<Image>().sprite
           = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBar(
                    TalkManager.Instance.getDesc(252),
                    TalkManager.Instance.getDesc(253),
                    Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_dice_Stop"));
    }
    public void hoverOutItemExitBtn()
    {
        itemExitBtnOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void hoverInCharacterExitBtn()
    {
        characterExitBtnOutline.GetComponent<Image>().sprite
           = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBar(
                    TalkManager.Instance.getDesc(252),
                    TalkManager.Instance.getDesc(253),
                    Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_dice_Stop"));
    }
    public void hoverOutCharacterExitBtn()
    {
        characterExitBtnOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void hoverInSkillExitBtn()
    {
        skillExitBtnOutline.GetComponent<Image>().sprite
           = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBar(
                TalkManager.Instance.getDesc(252),
                TalkManager.Instance.getDesc(253),
                Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_dice_Stop"));

    }
    public void hoverOutSkillExitBtn()
    {
        skillExitBtnOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void hoverInPowerExitBtn()
    { 

        powerExitBtnOutline.GetComponent<Image>().sprite
           = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBar(
                TalkManager.Instance.getDesc(252),
                TalkManager.Instance.getDesc(253),
                Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_dice_Stop"));
    }
    public void hoverOutPowerExitBtn()
    {

        powerExitBtnOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void clickDeleteBtn()
    {
        itemManager.Instance.deleteCharacter();
        hoverOutDeleteBtn();
        cancleDeleteBtn();
        clickCharacterButton(-1);
    }
    public void cancleDeleteBtn()
    {
        deleteChkEntity.SetActive(false);
    }

    public void hoverInDeleteInitBtn()
    {
        if (AdventureManager.Instance.getBattleEventChk())
        {
            return;
        }
        deleteBtnInitOutline.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBar(
            TalkManager.Instance.getDesc(88),
            TalkManager.Instance.getDesc(90),
            Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_getOutButton_active"));
        //itemManager.Instance.hoverInSwapOrDelete(1);
    }
    public void hoverOutDeleteInitBtn()
    {
        deleteBtnInitOutline.GetComponent<Image>().sprite
             = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        itemManager.Instance.hoverOutDesc();
    }

    public void clickDeleteInitBtn()
    {
        if (AdventureManager.Instance.getTutorial() > 0)
        {
            fullUI.showFull(65);
            return;
        }
        if (AdventureManager.Instance.getBattleEventChk())
        {
            //clickCharacterButton(-1);
            return;
        }
        deleteChkText.text = TalkManager.Instance.getDesc(18);
        deleteChkEntity.SetActive(true);
        hoverOutDeleteBtn();
    }
    #endregion

    private bool[] optionOnOff = new bool[4];
    // 0 : non
    // 1 : skillUI
    // 2 : characterUI
    // 3 : titleUI

    public bool getOptionOnOff(int idx)
    {
        return optionOnOff[idx];
    }
    
    public void changeOption(int i, bool onOff)
    {
        if (i == 3 && !onOff) TalkManager.Instance.resetTutorialArrow();
        optionOnOff[i] = onOff;

        underTitleEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, -50f, 0f);
        underSkillEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, -50f, 0f);
        characterEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, -50f, 0f);

        if (optionOnOff[3]) { //title SelectUI
            underTitleEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 18f, 0f);
            
            //hoverOutUnderTitleButton();
            return;
        }
        if (optionOnOff[2]) { //characterSelect UI
            characterEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 18f, 0f);
            return;
        }
        if(optionOnOff[1]){ //skillSelectUI
            underSkillEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 18f, 0f);
            for (int idx=0;idx<4;idx++)
            {
                if(BattleManager.Instance.getCharacter(idx) == null 
                    || BattleManager.Instance.getCharacter(idx).getCurState() != 0)
                {
                    changeUnderSkillCover(idx, false);
                }
                else
                {
                    if(BattleManager.Instance.getMyCoolTime(idx * 2) == 0) changeUnderSkillCover(idx,0, true);
                    else changeUnderSkillCover(idx, 0, false);

                    if (BattleManager.Instance.getMyCoolTime(idx * 2 + 1) == 0) changeUnderSkillCover(idx, 1, true);
                    else changeUnderSkillCover(idx, 1, false);
                }
            }
        }
    }

    public void changeUnderSkillCover(int characterIdx, bool onOff)
    {
        if (onOff)
        {
            underSkillCover[characterIdx * 2].GetComponent<Image>().sprite = underSkillCoverSprite[characterIdx * 2];
            underSkillCover[characterIdx * 2 + 1].GetComponent<Image>().sprite = underSkillCoverSprite[characterIdx * 2 + 1];
        }
        else
        {
            underSkillCover[characterIdx * 2].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            underSkillCover[characterIdx * 2 + 1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
    }

    public void changeUnderSkillCover(int characterIdx, int skillIdx, bool onOff)
    {
        if (onOff)
        {
            underSkillCover[characterIdx * 2 + skillIdx].GetComponent<Image>().sprite = underSkillCoverSprite[characterIdx * 2 + skillIdx];
        }
        else
        {
            underSkillCover[characterIdx * 2 + skillIdx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
    }

    public void hoverInBigDiceItemCharacter(int idx)
    {
        if (getCharacterExist(idx))
        {
            bigDiceItemCharacterOutline[idx].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            updateBigDiceItemCharacter(idx);
        }

    }
    public void hoverOutBigDiceItemCharacter()
    {
        for (int idx = 0; idx < 4; idx++) {
            if (curCharacterIdx != idx)
            {
                bigDiceItemCharacterOutline[idx].GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            }
            else
            {
                bigDiceItemCharacterOutline[idx].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            }
        }
        updateBigDiceItemCharacter(curCharacterIdx);
    }
    public void hoverInBigDiceItemDice(int idx)
    {
        bigDiceItemCharacterDiceOutline[idx].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
    }
    public void hoverOutBigDiceItemDice(int idx)
    {
        bigDiceItemCharacterDiceOutline[idx].GetComponent<Image>().sprite
           = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
    }

    public void hoverInBigDiceItemEquip(int idx)
    {
        bigDiceItemCharacterEquipOutline[idx].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        if (CharacterManager.Instance.getCharacter(curCharacterIdx) != null &&
            CharacterManager.Instance.getCharacter(curCharacterIdx).getCurState() == 0 &&
            CharacterManager.Instance.getCharacter(curCharacterIdx).getItem(idx) != null)
        {
            ToolBarManager.Instance.setToolBar(CharacterManager.Instance.getCharacter(curCharacterIdx).getItem(idx));
        }
    }
    public void hoverOutBigDiceItemEquip(int idx)
    {
        bigDiceItemCharacterEquipOutline[idx].GetComponent<Image>().sprite
           = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void hoverInBigDiceSkill(int idx)
    {
        if (getCharacterExist(idx))
        //if (BattleManager.Instance.getCharacter(idx) != null && BattleManager.Instance.getCharacter(idx).getCurState() == 0)
        {
            if (BattleManager.Instance.getDiceTake(idx) != -999)
            {
                ToolBarManager.Instance.setToolBar(BattleManager.Instance.getSkillTake(idx));
            }
            else if (underSkillAble[idx].GetComponent<Image>().sprite != Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_on"))
            {
                ToolBarManager.Instance.activeToolBarNeedDice(true);
                ToolBarManager.Instance.matchDiceForToolBar2(idx);
                return;
            }

            int needDiceNum = BattleManager.Instance.getCurClickNeedDiceNum();
            int tempIdx = idx;
            while (needDiceNum > 0 && tempIdx < 4) {
                if (BattleManager.Instance.getCharacter(tempIdx) != null && BattleManager.Instance.getCharacter(tempIdx).getCurState() == 0) {
                    if (BattleManager.Instance.getDiceTake(tempIdx) < 0) {
                        bigDiceSkillOutline[tempIdx].GetComponent<Image>().sprite
                        = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
                    }
                    needDiceNum--;
                }
                tempIdx++;
            }
            
            int[] tempArr = itemManager.Instance.passiveItemActiveByHover(BattleManager.Instance.getCurClickSkill() / 10, BattleManager.Instance.getCurClickSkill() % 10, idx, 0, -999);
            printHoverPassive(tempArr, 0);
        }
    }
    public void printHoverPassive(int[] tempArr, int opt)
    {
        bool passiveExist = false;
        for (int i = 0; i < upperItemEffOrigin.Length - 1; i++)
        {
            if (tempArr[i] == 1)
            {
                passiveExist = true;
                if(opt == 0) upperItemEffOrigin[i].GetComponent<Animator>().Play("Active_passive", -1, 0f);
                else if(opt == 1) upperItemEffOrigin[i].GetComponent<Animator>().Play("Active_passive_2", -1, 0f);
                upperItemEff[i].GetComponent<Image>().sprite = upperItemEffOrigin[i].GetComponent<SpriteRenderer>().sprite;
            }
        }
        if (passiveExist) clickItemTypeButton(3);
    }
    public void hoverOutBigDiceSkill(int idx)
    {
        for (int i = 0; i < 4; i++)
        {
            bigDiceSkillOutline[i].GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        ToolBarManager.Instance.toolBarOnOff(0);
        
        for (int i = 0; i < upperItemEffOrigin.Length-1; i++)
        {
            if (itemManager.Instance.getItemFromBag(3, i) != null && itemManager.Instance.getItemFromBag(3, i).getActiveTiming() == 0)
            {
                upperItemEffOrigin[i].GetComponent<Animator>().Play("none", -1, 0f);
            }
        }
    }

    public void hoverOutTarget()
    {
        for (int i = 0; i < upperItemEffOrigin.Length - 1; i++)
        {
            if (itemManager.Instance.getItemFromBag(3, i) != null && itemManager.Instance.getItemFromBag(3, i).getActiveTiming() == 1) {
                upperItemEffOrigin[i].GetComponent<Animator>().Play("none", -1, 0f);
            } 
        }
    }

    string[] typeArr = { "consume", "dice", "equip", "passive", "destiny" }; //item type string 
    string[] typeArr2 = { "- CONSUME -", "- DICE -", "- EQUIP -", "- PASSIVE -", "- DESTINY -" };

    public void hoverInUpperTypeItem(int idx)
    {
        if (upperBarLock) return;
        int itemType = idx / 11;
        int itemIdx = idx % 11;
        if (itemIdx < itemManager.Instance.getItemMaxNum())
        {
            if (itemType == 0) {
                upperItemTypeOutlineConsume[itemIdx].GetComponent<Image>().sprite
                   = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            }
            if (itemType == 1)
            {
                upperItemTypeOutlineDice[itemIdx].GetComponent<Image>().sprite
                   = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            }
            if (itemType == 2)
            {
                upperItemTypeOutlineEquip[itemIdx].GetComponent<Image>().sprite
                   = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            }
            if (itemType == 3)
            {
                upperItemTypeOutlinePassive[itemIdx].GetComponent<Image>().sprite
                   = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            }
            ToolBarManager.Instance.setToolBar(itemManager.Instance.getItemFromBag(itemType, itemIdx));
        } 
    }
    public void hoverOutUpperTypeItem()
    {
        for (int i=0;i<11;i++)
        {
            upperItemTypeOutlineConsume[i].GetComponent<Image>().sprite 
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            upperItemTypeOutlineDice[i].GetComponent<Image>().sprite 
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            upperItemTypeOutlineEquip[i].GetComponent<Image>().sprite 
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            upperItemTypeOutlinePassive[i].GetComponent<Image>().sprite 
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void clickUpperTypeItem(int idx)
    {
        
        int itemType = idx / 11;
        int itemIdx = idx % 11;
        if (itemIdx >= itemManager.Instance.getItemMaxNum())
        {
            fullUI.showFull(142);
            return;
        }
        clickItemTypeButton(itemType);
        clickItem(itemIdx);
        //외곽선 제거.
        hoverOutUpperTypeItem();
        hoverOutItemTypeButton(itemType);
        hoverOutUpperBar(itemIdx);

        //clickUpperItemTypeInit();
    }
    public void updateUpperTypeItem(int opt, int idx, int typeIdx, string name)
    {
        if(opt == 2)
        {
            if (typeIdx == 0)
            {
                upperItemTypeButtonConsume[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_lock");
            }
            if (typeIdx == 1)
            {
                upperItemTypeButtonDice[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_lock");
            }
            if (typeIdx == 2)
            {
                upperItemTypeButtonEquip[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_lock");
            }
            if (typeIdx == 3)
            {
                upperItemTypeButtonPassive[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_lock");
            }
        }
        else if (opt == 1)
        {
            if (typeIdx == 0)
            {
                upperItemTypeButtonConsume[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
            if (typeIdx == 1)
            {
                upperItemTypeButtonDice[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
            if (typeIdx == 2)
            {
                upperItemTypeButtonEquip[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
            if (typeIdx == 3)
            {
                upperItemTypeButtonPassive[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
        }
        else
        {
            if (typeIdx == 0)
            {
                upperItemTypeButtonConsume[idx].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[typeIdx] + "ItemSprite/spr_item_" + typeArr[typeIdx] + "_" + name);
            }
            if (typeIdx == 1)
            {
                upperItemTypeButtonDice[idx].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[typeIdx] + "ItemSprite/spr_item_" + typeArr[typeIdx] + "_" + name);
            }
            if (typeIdx == 2)
            {
                upperItemTypeButtonEquip[idx].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[typeIdx] + "ItemSprite/spr_item_" + typeArr[typeIdx] + "_" + name);
            }
            if (typeIdx == 3)
            {
                upperItemTypeButtonPassive[idx].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[typeIdx] + "ItemSprite/spr_item_" + typeArr[typeIdx] + "_" + name);
            }
        }
    }

    public void updateUpperItem(int opt, int idx, int typeIdx, string name)
    {
        if(opt == 2)//최대 수치에 의해 막힘
        {
            upperItemButton[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_town_" + "lock");
        }
        else if (opt == 1) // 아이템 없음.
        {
            upperItemButton[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
        }
        else
        {
            
            upperItemButton[idx].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[itemManager.Instance.getCurItem(idx).getType()] + "ItemSprite/spr_item_" 
                + typeArr[itemManager.Instance.getCurItem(idx).getType()] + "_" + name);
        }
    }
    public void updateUpperItemOutline(int idx, bool onOff)
    {

    }

    public void hoverInUpperBar(int idx) {
        if (idx >= itemManager.Instance.getItemMaxNum() || upperBarLock)
        {
            return;
        }
        if(true)
        //if (idx == 11 || itemManager.Instance.getCurItem(idx) != null)
        {
            upperItemOutline[idx].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            itemManager.Instance.hoverInItem(idx);

            if (lockState != 2)
            {
                onOffUI(1, 1);
                if (lockState == 0)
                {
                    BattleManager.Instance.updateMoveUI(1);
                }
            }
        }
    }
    public void hoverOutUpperBar(int idx)
    {
        if (curItemIdx != idx)
        {
            upperItemOutline[idx].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            if (curItemIdx != -1) itemManager.Instance.hoverInItem(curItemIdx);
            else
            {
                updateUpperHoverBar(0, null);
            }

        }
        if (lockState != 2)
        {
            onOffUI(1, 0);

            if (lockState == 0)
            {
                BattleManager.Instance.updateMoveUI(0);
            }
        }
    }

    public void hoverInCharacterButton(int i)
    {
        Character tempCharacter = getCharacter(i);
        if (!(tempCharacter == null || tempCharacter.getCurState() != 0))
        {
            underCharacterOutline[i].GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        }
    }
    public void hoverOutCharacterButton()
    {
        for (int idx=0;idx<4;idx++) {
            if (curCharacterIdx != idx)
            {
                underCharacterOutline[idx].GetComponent<Image>().sprite
               = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            }
        }
    }

    public void clickCharacterButton(int input)
    {
        if (AdventureManager.Instance.getTutorial() == 1)
        {
            return;
        }
        else if (AdventureManager.Instance.getTutorial() == 2 && !AdventureManager.Instance.getTutorialVal4ErrorChk())
        {
            return;
        }
        else if (AdventureManager.Instance.getTutorial() == 7 && AdventureManager.Instance.getBattleEventChk()) return;
        else if (input >= 0 && (AdventureManager.Instance.getTutorial() >= 14 && AdventureManager.Instance.getTutorial() < 20))
        {
            return;
        }
        if (BattleManager.Instance.curPhase == 5)
        {
            if (input == -1) {
                itemManager.Instance.click_Character_battle(input);
            }
            return;
        }
        if (BattleManager.Instance.curPhase == 4 && input != -1) { return; }
        for (int i = 0; i < 4; i++)
        {
            Character tempCharacter = getCharacter(i);
            if (tempCharacter == null || tempCharacter.getCurState() != 0)
            {
                underCharacterButton[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_no_face");
            }
            else
            {
                underCharacterButton[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + tempCharacter.getName() + "_face");
            }
        }

        if (AdventureManager.Instance.getBattleEventChk())
        {
            changeBtnInit.GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            deleteBtnInit.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            curCharacterIdx = itemManager.Instance.click_Character_battle(input);
            BattleManager.Instance.hoverOutCharacter(0);

        }
        else
        {
            changeBtnInit.GetComponent<Image>().sprite
               = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_changeInitBtn");
            deleteBtnInit.GetComponent<Image>().sprite
                = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_getOutButton_active");

            curCharacterIdx = itemManager.Instance.click_Character(input);
           
        }
        AdventureManager.Instance.updateAdventureDice();
        itemManager.Instance.hoverOutDesc();
        if (curCharacterIdx == -1)
        {
            changeOption(2, false);
            if (AdventureManager.Instance.getTutorial() == 3 && AdventureManager.Instance.getTutorialVal4ErrorChk())
            {
                AdventureManager.Instance.setTutorialVal4ErrorChk(false);
                AdventureManager.Instance.setTutorial(4);
            }
        }
        else
        {
            if (AdventureManager.Instance.getTutorial() == 2 && AdventureManager.Instance.getTutorialVal4ErrorChk())
            {
                AdventureManager.Instance.setTutorialVal4ErrorChk(false);
                AdventureManager.Instance.setTutorial(3);
            }
            changeOption(2, true);
            hoverOutCharacterButton();
        }
    }

    public void hoverInItemTypeButton(int idx)
    {
        upperItemTypeOutline[idx].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        ToolBarManager.Instance.setToolBarItemType(idx);

    }
    public void hoverOutItemTypeButton(int idx)
    {
        //if (curItemType != idx)
        //{
            upperItemTypeOutline[idx].GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        //}
        ToolBarManager.Instance.toolBarOnOff(0);
        
    }

    public void clickBattleStart()
    {
        if (false)
        {
            
        }
        else
        {
            battleStart();
        }
    }

    public void battleStart()
    {
        
        if (AdventureManager.Instance.getTutorial() == 7 || AdventureManager.Instance.getTutorial() == 8 ||
            AdventureManager.Instance.getTutorial() == 11 || AdventureManager.Instance.getTutorial() == 12 ||
                AdventureManager.Instance.getTutorial() == 13 || AdventureManager.Instance.getTutorial() == 14 ||
                AdventureManager.Instance.getTutorial() == 15 || AdventureManager.Instance.getTutorial() == 16) {
            return;
        }
        if (BattleManager.Instance.skillEmptyChk())
        {
            activeNoSkillBoard();
            return;
        }
        battleStartTrue();
    
    }
    public void battleStartTrue()
    {
        clickItem(-1);
        clickItem(-1);
        BattleManager.Instance.setCurClickSkill(-1);
        lockState = 3;
        BattleManager.Instance.updateMoveUI(3);
        BattleManager.Instance.moveToBattlePhase();
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void randomResultStart()
    {
        resetUI();
        lockState = 3;
    }
    public void randomResultEnd()
    {
        lockState = 0;
        setItemTypeButtonLock(false);
    }

    public void activeBattleStart(bool onOff)
    {
        underBattleButton.SetActive(onOff);
        if (onOff) hoverOutUnderBarBattle();
    }
    public void hoverInUnderBarBattle()
    {
        underBattleButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_battleButton_3840_on");
        ToolBarManager.Instance.setToolBar(17);
        //underBattleOutline.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
    }
    public void hoverOutUnderBarBattle()
    {
        underBattleButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_battleButton_3840_off");
        ToolBarManager.Instance.toolBarOnOff(0);
        // underBattleOutline.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
    }
    public void hoverInUnderBarSkill(int idx)
    {

        Character tempCharacter = getCharacter(idx/2);
        if (!(tempCharacter == null || tempCharacter.getCurState() != 0))
        {
            underSkillOutline[idx].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
            BattleManager.Instance.makeSkillCommand(idx / 2, idx % 2);

            if (lockState != 1)
            {
                onOffUI(0, 1);

                if (lockState == 0)
                {
                    BattleManager.Instance.updateMoveUI(2);

                }
            }
        }
    }

    public void hoverInDiceSkill(int idx)
    {
        if (BattleManager.Instance.getDiceTake(idx) != -999)
        {
            ToolBarManager.Instance.setToolBar(BattleManager.Instance.getSkillTake(idx));
        }
    }

    public int getLockState() { return lockState; }
    public void hoverOutDiceSkill()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void hoverOutUnderBarSkill(int idx)
    {
        if (curSkill != idx)
        {
            underSkillOutline[idx].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            if (curSkill != -1) BattleManager.Instance.makeSkillCommand(curSkill / 2, curSkill % 2);
        }
        if (lockState != 1) {
            onOffUI(0, 0);

            if (lockState == 0) //고정 상태가 아니라면, 뒤에거도 움직여줄 것.
            {
                BattleManager.Instance.updateMoveUI(0);
            }
        }
    }
    public void underSkillClickAble(int idx, int opt)
    {
        if(opt == 1) underSkillAble[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_on");
        //else if(opt == 0)underSkillAble[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_off");
        //else if (opt == 2) underSkillAble[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_off");//Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_warning");
        else underSkillAble[idx].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
    }
    public void hoverInSkillClickAble(int idx)
    {
        if (underSkillAble[idx].GetComponent<Image>().sprite == Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_on")) {
            ToolBarManager.Instance.setToolBar(22);
        }
        else if (underSkillAble[idx].GetComponent<Image>().sprite == Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_warning"))
        {
            ToolBarManager.Instance.setToolBar(23);
        }
        else if(underSkillAble[idx].GetComponent<Image>().sprite == Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_off"))
        {
            ToolBarManager.Instance.setToolBar(24);
        }
        else
        {
            ToolBarManager.Instance.toolBarOnOff(0);
        }
    }
    public void hoverOutSkillClickAble()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void clickSkill(int input)
    {
        //전투 중에는 추가 잠금 불가능하게
        if (input != -1 && lockState == 3) return;

        if (input == -1 && AdventureManager.Instance.getTutorial() == 8)
        {
            if (BattleManager.Instance.getDiceTake(0) == -999 && BattleManager.Instance.getDiceTake(1) == -999 && BattleManager.Instance.getDiceTake(2) == -999 && BattleManager.Instance.getDiceTake(3) == -999)
            {
                fullUI.showFull(205);
                return;
            }
        }

        deleteOtherLock(1);
        for (int idx = 0; idx < 8; idx++) {
            underSkillOutline[idx].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        curSkill = (input / 10) * 2 + input % 10;
        if (input != -1)
        {
            //deleteOtherLock(1);
            backBlackSkill.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            bigDiceSkillEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 120f, 0f);
            hoverInUnderBarSkill(curSkill);
            lockState = 1; //클릭시 현재 스킬에 대한 설명으로 고정.
            updateBigDiceSkill();
        }
        else {
            if (AdventureManager.Instance.getTutorial() == 8)
            {
                AdventureManager.Instance.setTutorial(9);
                upDownManager.Instance.activeBattleStart(true);
            }
            backBlackSkill.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceSkillEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 327f, 0f);
            updateBigDiceSkill();
            lockState = 0;
            hoverOutUnderBarSkill(0);
        }

    }


    public void deleteOtherLock(int tryLock)
    {
        if (tryLock == lockState) return;

        if (lockState == 1) {
            BattleManager.Instance.setCurClickSkill(-1);
        }
        if (lockState == 2) {
            clickItem(-1);
        }
        if (lockState == 4) {
            
            clickEnterPower(-1);
        }
    }

    public void clickTrashButton()
    {
        if (upperBarLock) return;
        if (AdventureManager.Instance.getTutorial() == 4)
        {
            return;
        }
        if (AdventureManager.Instance.getTutorial() == 12 || AdventureManager.Instance.getTutorial() == 11) {
            fullUI.showFull(65);
            return;
        }
        if (curItemIdx >= 0 && itemManager.Instance.getItemExistArr(curItemIdx)) {
            tryWasteItem();
        }
    }

    public void clickTrashButtonTrue()
    {
        if (AdventureManager.Instance.getTutorial() == 5 && curItemType == 0 && curItemIdx == 0) AdventureManager.Instance.setTutorial(6);
        itemManager.Instance.useItem(curItemType, curItemIdx);
        hoverInUpperBar(curItemIdx);
        clickWasteItemNoButton();
    }

    public void clickItem(int input)
    {
        //clickCharacterButton(-1);
        //전투 중에는 추가 잠금 불가능하게
        if(input >=0 && (AdventureManager.Instance.getTutorial() >= 14 && AdventureManager.Instance.getTutorial() < 20))
        {
            return;
        }
        if (input == -1 && AdventureManager.Instance.getTutorial() == 5)
        {
            return;
        }
        if (input >= 0)
        {
            if (input >= itemManager.Instance.getItemMaxNum())
            {
                fullUI.showFull(142);
                return;
            }
            if (!AdventureManager.Instance.getAdventureStartChk())
            {
                fullUI.showFull(69);
                return;
            }
            AdventureManager.Instance.clickAdventureChangeToolbar();
        }
        if (input != -1 && lockState == 3) return;
        if (AdventureManager.Instance.getTutorial() != 0 && (AdventureManager.Instance.getTutorial() != 4 && AdventureManager.Instance.getTutorial() != 5 && AdventureManager.Instance.getTutorial() != 6 &&  AdventureManager.Instance.getTutorial() <= 9))
        {
            //fullUI.showFull(65);
            return;
        }/*
        if (curItemType == 3) {
            return;
        }
        */
        clickCharacterButton(-1);
        deleteOtherLock(2);
        for (int idx = 0; idx < upperItemOutline.Length; idx++)
        {
            upperItemOutline[idx].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        
        if (input != -1)
        {
            curItemIdx = input;
            clickUpperItemTypeInit(false);


            if (itemSelectDepth == 0)
            {
                curCharacterIdx = -1;
            }
            hoverOutBigDiceItemCharacter();
            
            //deleteOtherLock(2);
            // curItemIdx = input;
            backBlackItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            if (itemSelectDepth == 0) bigDiceItemUpdateByDepth(1);
            //bigDiceSkillEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 120f, 0f);
            hoverInUpperBar(input);
            lockState = 2; //클릭시 현재 스킬에 대한 설명으로 고정.
            if (AdventureManager.Instance.getTutorial() == 4 && input == 0 && curItemType == 0 && AdventureManager.Instance.getTutorialVal4ErrorChk()) { AdventureManager.Instance.setTutorial(5); }
            if (AdventureManager.Instance.getTutorial() == 11 && input == 0 && curItemType == 0) AdventureManager.Instance.setTutorial(12);
            //updatebigDiceSkill();
        }
        else {
            if (itemSelectDepth == 1) {
                curItemIdx = -1;
                backBlackItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
                bigDiceItemUpdateByDepth(0);
                lockState = 0;
                hoverOutUpperBar(0);
                if (AdventureManager.Instance.getTutorial() == 6) AdventureManager.Instance.setTutorial(7);
            }
            else if(itemSelectDepth == 2) {
                bigDiceItemUpdateByDepth(1);
            }
            //itemManager.Instance.hoverOutItem(input);

        }
    }

    public void clickBigDiceItemCharacter(int idx)
    {
        if (AdventureManager.Instance.getTutorial() == 4)
        {
            return;
        }
        if (getCharacterExist(idx))
        {
            curCharacterIdx = idx;
            if (curItemType == 3) {
                return;
            }
            if (curItemIdx < 0) return;
            if (itemManager.Instance.getCurItem(curItemIdx) == null) return;
            Item tempItem = itemManager.Instance.getCurItem(curItemIdx);

            if (tempItem.getType() == 0)
            {
                itemManager.Instance.useConsumeItem(curCharacterIdx, curItemType, curItemIdx);//click_info_useItem();

                bigDiceItemUpdateByDepth(1);
                curItemIdx = -1;
                hoverOutUpperBar(0);
            }
            else if (tempItem.getType() == 1)
            {
                
                bigDiceItemUpdateByDepth(2);
            }
            else if (tempItem.getType() == 2)
            {
                bigDiceItemUpdateByDepth(2);
            }
            hoverOutBigDiceItemCharacter();
            BattleManager.Instance.updateHp();
        }
    }
    public void clickBigDiceItemCharacterDice(int idx)
    {
        if (curItemIdx == -1 || curCharacterIdx == -1 || !getCharacterExist(curCharacterIdx)) return; // 선택된게 없으면 캔슬.

        for (int i = 0; i < upperItemOutline.Length; i++)
        {
            upperItemOutline[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        itemManager.Instance.click_dice_changeNum(curCharacterIdx, idx, curItemIdx); // 아이템 사용.
        
        updateBigDiceItemCharacter(curCharacterIdx);
        curItemIdx = -1;
        hoverOutUpperBar(0);
        //if (curItemIdx != -1) clickItem(curItemIdx);
    }

    public void clickBigDiceItemCharacterEquip(int idx)
    {
        if (curItemIdx == -1 || curCharacterIdx == -1 || !getCharacterExist(curCharacterIdx)) return; // 선택된게 없으면 캔슬.

        for (int i = 0; i < upperItemOutline.Length; i++)
        {
            upperItemOutline[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        itemManager.Instance.click_equip_changeNum(curCharacterIdx, curItemIdx, idx);
        hoverInBigDiceItemEquip(idx);
        updateBigDiceItemCharacter(curCharacterIdx);
        curItemIdx = -1;
        hoverOutUpperBar(0);
        //if (curItemIdx != -1) clickItem(curItemIdx);
    }

    public void updateBigDiceItemCharacter(int characterIdx)
    {
        if (characterIdx == -1)
        {
            bigDiceItemCharacterHpText.text = "";
            bigDiceItemCharacterArmorText.text = "";
            bigDiceItemCharacterAtkText.text = "";
            bigDiceItemCharacterMagText.text = "";
            bigDiceItemCharacterSpdText.text = "";
            //character Face
            for (int i = 0; i < 4; i++)
            {
                Character tempCharacter = getCharacter(i);
                if (tempCharacter == null || tempCharacter.getCurState() != 0)
                {
                    bigDiceItemCharacterButton[i].GetComponent<Image>().sprite 
                        = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_no_face");
                }
                else
                {
                    bigDiceItemCharacterButton[i].GetComponent<Image>().sprite
                        = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + tempCharacter.getName() + "_face");
                }
            }

            //character dice
            for (int i = 0; i < 6; i++)
            {
                bigDiceItemCharacterDiceButton[i].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }

            //character Equip
            for (int i = 0; i < 2; i++)
            {
                bigDiceItemCharacterEquipButton[i].GetComponent<Image>().sprite =
                     Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_no_face");
            }
            return;
        }

        if (getCharacterExist(characterIdx))
        {
            //character info
            bigDiceItemCharacterHpText.text = getCharacter(characterIdx).getHp().ToString() + " / "
                + getCharacter(characterIdx).getMaxHp().ToString();
            bigDiceItemCharacterArmorText.text = getCharacter(characterIdx).getArmor().ToString();
            bigDiceItemCharacterAtkText.text = getCharacter(characterIdx).getPhyAtk().ToString() +"(" + getCharacter(characterIdx).getPhyAtk(0) + "/" + getCharacter(characterIdx).getPhyAtk(1) + ")";
            bigDiceItemCharacterMagText.text = getCharacter(characterIdx).getMagAtk().ToString() + "(" + getCharacter(characterIdx).getMagAtk(0) + "/" + getCharacter(characterIdx).getMagAtk(1) + ")";
            bigDiceItemCharacterSpdText.text = getCharacter(characterIdx).getSpeed().ToString() + "(" + getCharacter(characterIdx).getSpeed(0) + "/" + getCharacter(characterIdx).getSpeed(1) + ")";

            //character dice
            for (int i = 0; i < 6; i++)
            {

                bigDiceItemCharacterDiceButton[i].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/diceImage/" + getCharacter(characterIdx).getDice(i).ToString());
            }

            //character Equip
            Item tempItem;
            for (int i = 0; i < 2; i++)
            {
                tempItem = getCharacter(characterIdx).getItem(i);
                bigDiceItemCharacterEquipButton[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/equipItemSprite/spr_item_equip_" + tempItem.getItemName());
            }
        }
        else
        {
            bigDiceItemCharacterHpText.text = "";
            bigDiceItemCharacterArmorText.text = "";
            bigDiceItemCharacterAtkText.text = "";
            bigDiceItemCharacterMagText.text = "";
            bigDiceItemCharacterSpdText.text = "";
            //character Face
            for (int i = 0; i < 4; i++)
            {
                if (getCharacterExist(i))
                {
                    bigDiceItemCharacterButton[i].GetComponent<Image>().sprite
                        = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + getCharacter(i).getName() + "_face");
                }
                else
                {
                    bigDiceItemCharacterButton[i].GetComponent<Image>().sprite
                         = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_no_face");
                }
            }

            //character dice
            for (int i = 0; i < 6; i++)
            {
                bigDiceItemCharacterDiceButton[i].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }

            //character Equip
            for (int i = 0; i < 2; i++)
            {
                bigDiceItemCharacterEquipButton[i].GetComponent<Image>().sprite =
                     Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_no_face");
            }
        }

    }
    public void bigDiceItemUpdateByDepth(int depth)
    {
        itemSelectDepth = depth;
        if (depth == 0)
        {
            if (AdventureManager.Instance.getTutorial() == 13) AdventureManager.Instance.setTutorial(14);
            backBlackItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceItemCharacterEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceItemCharacterDiceEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceItemCharacterEquipEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceItemCharacterInfo.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
        }
        else if (depth == 1)
        {
            backBlackItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            bigDiceItemCharacterEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            bigDiceItemCharacterDiceEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceItemCharacterEquipEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDiceItemCharacterInfo.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 100f, 0f);
        }
        else if (depth == 2)
        {
            backBlackItem.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            bigDiceItemCharacterEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            bigDiceItemCharacterInfo.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            if (itemManager.Instance.getCurItem(curItemIdx).getType() == 1)
            {
                bigDiceItemCharacterDiceEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 100f, 0f);
                bigDiceItemCharacterEquipEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
                
            }
            if (itemManager.Instance.getCurItem(curItemIdx).getType() == 2)
            {
                bigDiceItemCharacterDiceEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
                bigDiceItemCharacterEquipEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 100f, 0f);
                
            }
        }
        updateBigDiceItemCharacter(curCharacterIdx);
    }

    public void clickBigDicePower(int idx)
    {
        BattleManager.Instance.select_witchPower_Dice(idx);
    }
    public void clickEnterPower(int input)
    {
        //전투 중에는 추가 잠금 불가능하게
        if (input != -1 && lockState == 3) return;
        if (AdventureManager.Instance.getTutorial() == 15 && input == -1) return;
        if (AdventureManager.Instance.getTutorial() != 0 && AdventureManager.Instance.getTutorial() < 13) return;
        deleteOtherLock(4);

        if (input != -1)
        {
            if (AdventureManager.Instance.getTutorial() == 14) AdventureManager.Instance.setTutorial(15);
            //backBlack.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 108f, 0f);
            hoverOutBigDicePowerButton();
            BattleManager.Instance.updateMoveUI(4);
            BattleManager.Instance.witchPowerPhase();
            bigDicePowerEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 60f, 0f);
            bigDicePowerCancleObj.SetActive(true);
            lockState = 4; //클릭시 현재 스킬에 대한 설명으로 고정.
            updateBigDicePower();
        }
        else
        {

            if (AdventureManager.Instance.getTutorial() == 16)
            {
                activeBattleStart(true);
                AdventureManager.Instance.setTutorial(17);
            }
            bigDicePowerCancleObj.SetActive(false);
            BattleManager.Instance.deleteWitchPowerUI();
            //backBlack.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            bigDicePowerEntity.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 360f, 0f);
            lockState = 0;
            BattleManager.Instance.updateMoveUI(0);
        }
    }


    public void clickItemTypeButton(int idx)
    {
        /*
        if (idx == 3) {
            clickItem(-1);
            clickItem(-1);
        }
        */
        for (int i = 0; i < upperItemTypeOutline.Length; i++)
        {
            upperItemTypeOutline[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        for (int i = 0; i < upperItemOutline.Length; i++)
        {
            upperItemOutline[i].GetComponent<Image>().sprite
                    = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        //hoverInItemTypeButton(idx);

        if (curItemType != idx) {
            updateUpperHoverBar(0, null);
        }

        curItemType = idx;
        curItemIdx = -1;
        /*
        if (curItemType == 0) upperItemTypeInitButton.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_consume");
        if (curItemType == 1) upperItemTypeInitButton.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_dice");
        if (curItemType == 2) upperItemTypeInitButton.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_equip");
        if (curItemType == 3) upperItemTypeInitButton.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_passive");
        */
        if (deleteType == 1)
        {
            upperBarUI.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_underBar_3 5");
            upperItemTypeBar[0].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_upperTypeBar_2");
        }
        else
        {
            if (curItemType == 3)
            {
                upperBarUI.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_underBar_3 4");
                upperItemTypeInitButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_bagSelect_1");
                upperItemTypeBar[0].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_upperTypeBar_1");
            }
            if (curItemType == 0)
            {
                upperBarUI.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_underBar_3 2");
                upperItemTypeInitButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/spr_bagSelect_0");
                upperItemTypeBar[0].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemUI/spr_upperTypeBar_0");
            }
        }
        itemTypeOnOff = false;
        clickUpperItemTypeInit(false);
        //deleteOtherLock(0);

        //item use ui랑 호환 맞추기.
        /*
        if (curItemType == 3) //passive
        {
            bigDiceItemUpdateByDepth(0);
        }
        else */if (itemSelectDepth == 0 || itemSelectDepth == 1)
        {
            bigDiceItemUpdateByDepth(itemSelectDepth);
        }
        else if(itemSelectDepth == 2){
            if (curItemType == 0 || curItemType == 3) { //consume or passive
                bigDiceItemUpdateByDepth(1);
            }
            else //dice or equip
            {
                bigDiceItemUpdateByDepth(itemSelectDepth);
            }
        }

        itemManager.Instance.click_itemType_selectButton(idx);
    }

    public void skillDescUpdate(Skill skill)
    {
        underHoverBar[1].GetComponent<Image>().sprite = skill.getSprite(1);
        int[] arrNum = new int[4];
        for(int i=0;i<4;i++) arrNum[i] = skill.getNeedDice(i);

        for (int i = 0; i < 4; i++)
        {
            underHoverBar[2 + i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + arrNum[i].ToString());

            if (lockState == 1)
            {
                underSkillDiceDescImage[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + arrNum[i].ToString());
                if (arrNum[i] <= 6 && arrNum[i] >= 1) underSkillDiceDescText[i].text = arrNum[i].ToString() + " " + TalkManager.Instance.getDesc(99);
                else if (arrNum[i] == 7) underSkillDiceDescText[i].text = TalkManager.Instance.getDesc(27);
                else if (arrNum[i] == 8) underSkillDiceDescText[i].text = TalkManager.Instance.getDesc(28);
                else if (arrNum[i] == 9) underSkillDiceDescText[i].text = TalkManager.Instance.getDesc(29);
                else if (arrNum[i] >= 11 && arrNum[i] <= 16) underSkillDiceDescText[i].text = (arrNum[i] % 10).ToString() + " " + TalkManager.Instance.getDesc(25);
                else if (arrNum[i] >= 21 && arrNum[i] <= 26) underSkillDiceDescText[i].text = (arrNum[i] % 10).ToString() + " " + TalkManager.Instance.getDesc(26);
                else underSkillDiceDescText[i].text = "";
            }
            else
            {
                underSkillDiceDescImage[i].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
                underSkillDiceDescText[i].text = "";
            }
        }

        underHoverBarTitle.text = skill.getSkillName();
        underHoverBarDesc.text = skill.getCommand();
    }

    public void skillDescUpdate(string pictureStr, int needDice0, int needDice1, int needDice2, int needDice3 ,string skillName, string skillCommand) {
        int[] arrNum = new int[4];
        arrNum[0] = needDice0; arrNum[1] = needDice1; arrNum[2] = needDice2; arrNum[3] = needDice3;

        underHoverBar[1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + pictureStr);


        
        for (int i=0;i<4;i++)
        {
            underHoverBar[2 + i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + arrNum[i].ToString());

            if (lockState == 1)
            {
                underSkillDiceDescImage[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + arrNum[i].ToString());
                if (arrNum[i] <= 6 && arrNum[i] >= 1) underSkillDiceDescText[i].text = arrNum[i].ToString() + " "+TalkManager.Instance.getDesc(99);
                else if (arrNum[i] == 7) underSkillDiceDescText[i].text = TalkManager.Instance.getDesc(27);
                else if (arrNum[i] == 8) underSkillDiceDescText[i].text = TalkManager.Instance.getDesc(28);
                else if (arrNum[i] == 9) underSkillDiceDescText[i].text = TalkManager.Instance.getDesc(29);
                else if (arrNum[i] >= 11 && arrNum[i] <= 16) underSkillDiceDescText[i].text = (arrNum[i] % 10).ToString() + " " + TalkManager.Instance.getDesc(25);
                else if (arrNum[i] >= 21 && arrNum[i] <= 26) underSkillDiceDescText[i].text = (arrNum[i] % 10).ToString() + " " + TalkManager.Instance.getDesc(26);
                else underSkillDiceDescText[i].text = "";
            }
            else {
                underSkillDiceDescImage[i].GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
                underSkillDiceDescText[i].text = "";
            }
        }

        underHoverBarTitle.text = skillName;
        underHoverBarDesc.text = skillCommand;
    }
    public void skillIconUpdate(int idx, Sprite sprite)
    {
        underSkillButton[idx].GetComponent<Image>().sprite = sprite;
    }
    public string[] powerName = { "Reroll Origin", "Reroll", "Add", "Sub", "Copy", "Memory", "Swap" };
    
    public void updateUpperHoverBar(int option, Item item)
    {
        if(option == 1) // delete Bar
        {
            upperHoverBar[1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            //upperHoverBarTitle.text = "Delete Box";
            upperHoverBarTitle.text = "";
            upperHoverBarDesc.text = "<size=10>Delete Box</size>\n"+ TalkManager.Instance.getDesc(8);//"아이템을 선택 후 이곳을 클릭하면\n아이템을 버릴 수 있습니다.";
        }
        else if (item == null)
        {
            upperHoverBar[1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            upperHoverBarTitle.text = "";
            upperHoverBarDesc.text = "";//"아이템을 선택 후 이곳을 클릭하면\n아이템을 버릴 수 있습니다.";
        }
        else
        {
            //Item hoverItem = ItemArr[curSelectItemType, idx];
            //descObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/battleResultUI/spr_selectUI_board_" + hoverItem.getRare() + "_90");
            upperHoverBar[1].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[item.getType()] + "ItemSprite/spr_item_" + typeArr[item.getType()] + "_" + item.getItemName());
            //upperHoverBarTitle.text = item.getItemName();
            upperHoverBarTitle.text = "";
            upperHoverBarDesc.text = "<size=10>" + item.getItemName() + "</size>\n" + item.getContent();
        }
    }
    public void updateBigDiceSkill()
    {

        for (int i = 0; i < 4; i++)
        {
            if (BattleManager.Instance.getDiceTake(i) >= 0) {
                bigDiceSkillButton[i].GetComponent<Image>().sprite =
                        BattleManager.Instance.getSkillTake(i).getSprite(1);
            }
            else {
                bigDiceSkillButton[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(0, i); 
            }

            bigDiceSkillState[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(1, i);
        }
        for (int i = 0; i < 3; i++)
        {
            bigDiceSkillChain[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(2, i);
        }
        
    }
    public void clickArrow(int dir)
    {
        int curSkillPlace = -1;
        if (dir == 1) //우측으로 이동
        {
            for (int i = 0; i < 4; i++)
            {
                if (BattleManager.Instance.getCurClickSkill() == BattleManager.Instance.getDiceTake(i))
                {
                    curSkillPlace = i;
                    break;
                }
            }
            if (curSkillPlace >= 0)
            {
                BattleManager.Instance.click_dice(curSkillPlace);
                hoverOutBigDiceSkill(curSkillPlace);
            }
            for (int i = curSkillPlace + 1; i<4; i++)
            {
                if( i>=0 && i < 4 && underSkillAble[i].GetComponent<Image>().sprite == Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_on")){
                    BattleManager.Instance.click_dice(i);
                    hoverOutBigDiceSkill(i);
                    if(i != curSkillPlace) hoverInBigDiceSkill(i);
                    break;
                }
            }
        }
        else if (dir == -1) //우측으로 이동
        {
            curSkillPlace = 4;
            for (int i = 0; i < 4; i++)
            {
                if (BattleManager.Instance.getCurClickSkill() == BattleManager.Instance.getDiceTake(i))
                {
                    curSkillPlace = i;
                    break;
                }
            }
            if (curSkillPlace >= 0 && curSkillPlace < 4)
            {
                BattleManager.Instance.click_dice(curSkillPlace);
                hoverOutBigDiceSkill(curSkillPlace);
            }
            for (int i = curSkillPlace-1; i >= 0; i--)
            {
                if (i>=0&& i < 4 && underSkillAble[i].GetComponent<Image>().sprite == Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_diceChk_on"))
                {
                    BattleManager.Instance.click_dice(i);
                    hoverOutBigDiceSkill(i);
                    if (i != curSkillPlace) hoverInBigDiceSkill(i);
                    break;
                }
            }
        }
        ToolBarManager.Instance.toolBarOnOff(0);
        

    }
    public void hoverInArrow(int dir)
    {
        if(dir == -1) bigDiceSkillArrow[0].GetComponent<Image>().sprite = bigDiceSkillArrowSprite[0];
        if (dir == 1) bigDiceSkillArrow[1].GetComponent<Image>().sprite = bigDiceSkillArrowSprite[1];
        ToolBarManager.Instance.setToolBar(30);
    }
    public void hoverOutArrow(int dir)
    {
        bigDiceSkillArrow[0].GetComponent<Image>().sprite = bigDiceSkillArrowSprite[2];
        bigDiceSkillArrow[1].GetComponent<Image>().sprite = bigDiceSkillArrowSprite[3];
        ToolBarManager.Instance.toolBarOnOff(0);
        hoverOutBigDiceSkill(0);
    }

    public void hoverInBigDicePowerButton(int i)
    {
        
        if (BattleManager.Instance.getCharacter(i) != null && BattleManager.Instance.getCharacter(i).getCurState() == 0)
        {
            BattleManager.Instance.witchPowerLookUpdate(i);
            //hoverInWitchPowerButton();
            if (BattleManager.Instance.getDiceTake(i) != -999)
            {
                ToolBarManager.Instance.setToolBar(BattleManager.Instance.getSkillTake(i));
            }
            bigDicePowerOutline[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/outline1");
        }
    }
    public void hoverOutBigDicePowerButton()
    {
        for (int i = 0; i < 8; i++)
        {
            //hoverOutWitchPowerButton();
            ToolBarManager.Instance.toolBarOnOff(0);
            bigDicePowerOutline[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
    }
    public void hoverOutBigDicePowerButton(int i)
    {
        if (BattleManager.Instance.getCharacter(i) != null && BattleManager.Instance.getCharacter(i).getCurState() == 0)
        {
            BattleManager.Instance.witchPowerLookUpdate(-1);
        }
        hoverOutBigDicePowerButton();
    }
    public void updateBigDicePower()
    {
        for (int i = 0; i < 8; i++) {
            bigDicePowerButton[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(0,i);
            
            bigDicePowerState[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(1, i);
        }
        for (int i = 0; i < 3; i++){
            bigDicePowerChain[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(2, i); 
        }
        for (int i = 4; i < 7; i++)
        {
            bigDicePowerChain[i].GetComponent<Image>().sprite = BattleManager.Instance.getDiceSprite(2, i-1);
        }
        
    }

    private void moveBattleUI(float inputY, GameObject gameObjTemp)
    {
        Vector3 destination = new Vector3(gameObjTemp.GetComponent<RectTransform>().anchoredPosition.x, inputY, 0);

        float termY = 0.2f;
        if (gameObjTemp.GetComponent<RectTransform>().anchoredPosition.y < inputY)
        {
            termY *= -1;

            if (gameObjTemp.GetComponent<RectTransform>().anchoredPosition.y < inputY + termY)
            {
                gameObjTemp.GetComponent<RectTransform>().anchoredPosition = Vector3.Lerp(gameObjTemp.GetComponent<RectTransform>().anchoredPosition, destination, 0.12f);
            }
            else
            {
                gameObjTemp.GetComponent<RectTransform>().anchoredPosition = destination;
            }
        }
        else
        {
            if (gameObjTemp.GetComponent<RectTransform>().anchoredPosition.y > inputY + termY)
            {
                gameObjTemp.GetComponent<RectTransform>().anchoredPosition = Vector3.Lerp(gameObjTemp.GetComponent<RectTransform>().anchoredPosition, destination, 0.12f);
            }
            else
            {
                gameObjTemp.GetComponent<RectTransform>().anchoredPosition = destination;
            }
        }
    }



}
