using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AnimatedBattleText.Examples;
using System.Linq;
public class BattleManager : MonoBehaviour
{

    [SerializeField]
    public GameObject[] equipUI = new GameObject[16];

    [SerializeField]
    public Sprite[] diceSprite = new Sprite[6];
    [SerializeField]
    public GameObject[] myChkDice = new GameObject[4];
    [SerializeField]
    public GameObject[] enemyChkDice = new GameObject[4];
    [SerializeField]
    public GameObject chooseDiceObj;
    [SerializeField]
    public GameObject damageTextObj;
    [SerializeField]
    public GameObject passiveEffObj;
    [SerializeField]
    public GameObject diceRollEff;
    [SerializeField]
    public GameObject hitEff;
    [SerializeField]
    public GameObject coinEff;
    [SerializeField]
    public GameObject bagShake;
    [SerializeField]
    public GameObject starEff;

    [SerializeField]
    public GameObject brokenEff;

    [SerializeField]
    public GameObject[] deadEventObj = new GameObject[4];
    public GameObject[] deadEventObjSprite = new GameObject[4];

    private int[] noThrowCharacter = { 10003,10004,10012,10013,  10023, 10033,   10036,   10044,10045, //여기까지 데모버전 애들
                                        10056, 10059, 10066, 10067, 10068, 10069,10070, 10079,10080,10087, 10088, 10090,};
    public void doDeadEvent(int characterIdx, long damage) //적 대상 애니메이션
    {
        if(enemyCharacter[characterIdx].getDestiny().getDestinyIdx() == 10089 ||
            enemyCharacter[characterIdx].getDestiny().getDestinyIdx() == 10090 ||
            enemyCharacter[characterIdx].getDestiny().getDestinyIdx() == 10091)
        {
            enemyCharacterShadowObjUI[characterIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }

        for (int i=0;i<noThrowCharacter.Length;i++)
        {
            if(enemyCharacter[characterIdx].getDestiny().getDestinyIdx() == noThrowCharacter[i])
            {
                enemyCharacterObjUIAnim[characterIdx].Play("Dead", -1, 0f);
                return;
            }
        }
        if (damage < 100) {
            enemyCharacterObjUIAnim[characterIdx].Play("Dead", -1, 0f);
        }
        else
        {
            deadEventObjSprite[characterIdx].GetComponent<Animator>().runtimeAnimatorController =
                   enemyCharacterObjUIAnim[characterIdx].GetComponent<Animator>().runtimeAnimatorController;
            deadEventObjSprite[characterIdx].GetComponent<Animator>().Play("Hit", -1, 0.75f);
            deadEventObjSprite[characterIdx].GetComponent<Animator>().speed = 0f;
            
            enemyCharacterObjUI[characterIdx].GetComponent<Animator>().runtimeAnimatorController =
                Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
            enemyCharacterShadowObjUI[characterIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");

            if ( damage < 1000)
            {
                deadEventObj[characterIdx].GetComponent<DeadCharacterMove>().setMode(enemyCharacterObjUI[characterIdx].transform.position + new Vector3(0, 25, 0), 1, damage);
            }
            else if (damage < 10000)
            {
                deadEventObj[characterIdx].GetComponent<DeadCharacterMove>().setMode(enemyCharacterObjUI[characterIdx].transform.position + new Vector3(0, 25, 0), 4, damage);
            }
            else if (damage < 100000)
            {
                deadEventObj[characterIdx].GetComponent<DeadCharacterMove>().setMode(enemyCharacterObjUI[characterIdx].transform.position + new Vector3(0, 25, 0), 2, damage);
            }
            else
            {
                deadEventObj[characterIdx].GetComponent<DeadCharacterMove>().setMode(enemyCharacterObjUI[characterIdx].transform.position + new Vector3(0, 25, 0), 5, damage);
            }

        }
    }
    
    

    public int chooseDiceIdx;

    //선공 팀 구분
    public int firstAttackTeam = 1;


    //타겟팅을 위한 시스템
    public int clickState = 0;
    public int clickMonster = -1;
    public int clickSelf = -1;

    [SerializeField]
    private GameObject fireObject;
    [SerializeField]
    private GameObject[] battleFireObject = new GameObject[16];
    //phase 흐름을 위한 시스템
    //private int battlePhaseState = 0;


    // Start is called before the first frame update
    private static BattleManager instance = null;

    //아군/적군 캐릭터의 상태를 담는 배열
    private Character[] myCharacter = new Character[4];
    private Character[] enemyCharacter = new Character[4];

    //수정할 주사위를 담는 곳
    private Dice chooseDice = new Dice();

    //아군/적군 주사위의 상태를 담는 배열
    private Dice[] myDice = new Dice[4];
    private Dice[] enemyDice = new Dice[4];
    private int[] myDiceNum = new int[4] { -999, -999, -999, -999 };
    private int[] enemyDiceNum = new int[4] { -999, -999, -999, -999 };
    //private int[] DiceSel = new int[10] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; 안쓰는거일걸..?

    //아군/적군 스킬이 할당된 주사위들의 상태를 담는 배열(누구의 어떤 스킬이 담겨있는지 할당된다)
    private int[] myDiceTake = new int[4] { -999, -999, -999, -999 };
    private int[] enemyDiceTake = new int[4] { -999, -999, -999, -999 };
    //이번 턴에 사용된 스킬의 경우 넘어가야 하기에 사용여부를 담는다.
    //(보스에게 2개 이상의 스킬을 담을 경우 추가 배열 만들 필요가 있다! - 아직 미개발)
    private bool[,] mySkillUsed = new bool[4, 2];
    private bool[,] enemySkillUsed = new bool[4, 2];

    //UI 테스트
    public GameObject[] myDiceUI = new GameObject[4];
    public GameObject[] enemyDiceUI = new GameObject[4];
    [SerializeField] private GameObject[] diceUIChk = new GameObject[8]; // obj_skill_Chk_(number)
    [SerializeField] private GameObject[] diceUIChain = new GameObject[6]; // obj_ my/enemyChain_ number
    [SerializeField] public GameObject[] enemyChainAnim = new GameObject[4];

    [SerializeField] public GameObject[] myDiceStateUI = new GameObject[4];
    [SerializeField] public GameObject[] enemyDiceStateUI = new GameObject[4];
    private Animator[] myDiceStateAnim = new Animator[4];
    private Animator[] enemyDiceStateAnim = new Animator[4];

    

    [SerializeField] private GameObject characterUI; // characterUI
    public GameObject diceFullUI;
    public GameObject witchHatButton;
    public GameObject[] witchPowerSelectButton = new GameObject[7];

    /*
    [SerializeField]
    public GameObject[] diceArrowSet = new GameObject[8]; //arrowSet_(number)
    */
    [SerializeField]
    public GameObject[] myCharacterObjUI = new GameObject[4];
    public GameObject[] myCharacterObjUIMid = new GameObject[4];
    public Animator[] myCharacterObjUIAnim = new Animator[4];

    [SerializeField]
    private GameObject[] myCharacterShadowObjUI = new GameObject[4];
    [SerializeField]
    private GameObject[] myCharacterObjEntityUI = new GameObject[4];
    private ParticleSystem[,] myFireObj = new ParticleSystem[4, 2];

    [SerializeField] private GameObject[] enemyCharacterObjUI = new GameObject[4];
    [SerializeField] private GameObject[] enemyCharacterObjUIMid = new GameObject[4];
    private Animator[] enemyCharacterObjUIAnim = new Animator[4];
    [SerializeField] private GameObject[] enemyCharacterShadowObjUI = new GameObject[4];
    [SerializeField] private GameObject[] enemyCharacterObjEntityUI = new GameObject[4];
    private ParticleSystem[,] enemyFireObj = new ParticleSystem[4, 2];

    [SerializeField] public GameObject specialObj;

    private int[] myCharacterAtkReady = { 0, 0, 0, 0 };
    private int[] enemyCharacterAtkReady = { 0, 0, 0, 0 };

    [SerializeField]
    public GameObject specialTextManager;

    // 타겟팅시 일시정지를 위한 코루틴 저장함수.
    //private IEnumerator battleTimer = null;

    [SerializeField] private GameObject resultObj_all; //bosang_ui
    [SerializeField] public GameObject[] resultEff = new GameObject[3];
    [SerializeField] public GameObject[] resultItemTypeObj = new GameObject[3];
    [SerializeField] private GameObject[] resultObjInit = new GameObject[12]; //obj_resultUI _board, _itemLogo, _itemName, _itemDesc + (number)
    [SerializeField] private SpriteRenderer[] resultNewMark = new SpriteRenderer[3];
    private GameObject[,] resultObj = new GameObject[3, 4];
    public GameObject rerollButton;
    public GameObject itemNotGetButton;
    private Item[] resultItem = new Item[3];
    private int[] resultPower = new int[3];
    private int[] resultPowerNameArr = { 143, 145, 147, 149, 151 };
    private int[] resultPowerDescArr = { 144, 146, 148, 150, 152 };
    //phase버튼 누를수 있는지
    //private bool clickAble = true;
    public int curPhase = -1;
    // -1 : 아직 시작안함
    // 0 : Stage-Start 페이즈
    // 1 : Dice-Throw Phase
    // 2 : Dice-Fix Phase
    // 3 : Skill-Select 페이즈
    // 4 : Battle 페이즈 - 주사위 세팅
    // 5 : Battle 페이즈 - 스킬에서 주사위 사용
    // 6 : End-Phase
    //-999 : 연타 방지(즉, 버그 차단을 위한 경우의 수)

    private int currentMoveUI = 0;
    private int currentLightUI = 0;

    [SerializeField] private GameObject[] witchPowerObj = new GameObject[3]; //obj_backGround_field witchPower_button_left witchPower_button_right
    [SerializeField] public GameObject witchPowerSelectObjEntity;
    [SerializeField] public GameObject[] witchPowerSelectObj = new GameObject[7];
    [SerializeField] public GameObject[] witchPowerSelectObjOutline = new GameObject[7];
    [SerializeField] private GameObject[] backGroundObj = new GameObject[5]; //obj_backGround_ field, witch_witchPowerSelect, backGround, witch_skillSelect_body, witch_skillSelect_face

    //[SerializeField]
    //public GameObject[] diceArrow = new GameObject[8]; //obj_battleDice_arrow_(number)

    public void updateBattleWitchBack(int opt)
    {
        if (opt == 0) {
            if (jsonDataManager.Instance.getChapterRead(4, 2) != 2)
            {
                backGroundObj[3].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/battleUI/anim_witch_battle_body_0");
                backGroundObj[4].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/battleUI/spr_witch_battle_face_0");
            }
            else
            {
                backGroundObj[3].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/battleUI/OwlBig/animcon_owl_battle_body_0");
                backGroundObj[4].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/battleUI/OwlBig/animcon_owl_battle_face_0");
            }
        } 
        
        if (opt == 2)
        {
            backGroundObj[3].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/battleUI/anim_empty_battle_body");
            backGroundObj[4].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/battleUI/spr_empty_battle_face");
        }
    }

    private int[] clickedDice = new int[2];

    // 적군이 주사위를 보고 스킬을 배치하게 하기 위한 변수들//
    Skill[] enemySkill = new Skill[8];
    int[] enemySkillDiceNum = new int[8];
    int[,] enemySkillDiceVal = new int[8, 4];


    //주사위 밑에 HP UI
    [SerializeField] private GameObject[] myHpUI = new GameObject[4];
    [SerializeField] private GameObject[] enemyHpUI = new GameObject[4];

    [SerializeField] private GameObject[] myHpUIBack = new GameObject[4];
    [SerializeField] private GameObject[] enemyHpUIBack = new GameObject[4];
    [SerializeField] private GameObject[] myHpUIBackCover = new GameObject[4];
    [SerializeField] private GameObject[] enemyHpUIBackCover = new GameObject[4];

    //전투 위에 뜨는 밸류(공격전에 몇 들어가는 지 보여주는 거)
    [SerializeField] private GameObject battleTextObj;
    [SerializeField] public GameObject[] battleTextObjBack = new GameObject[3];


    private int[] myDiceState = { 0, 0, 0, 0 };
    private int[] enemyDiceState = { 0, 0, 0, 0 };

    [SerializeField]
    public GameObject giveUpBtn;
    [SerializeField]
    public GameObject battleBagBtn;

    private bool giveUpChk = false;

    [SerializeField]
    public GameObject underUI;
    [SerializeField]
    public GameObject upperUI;

    [SerializeField]
    public GameObject itemNotGetEntity;
    public TextMeshProUGUI itemNotGetText;

    [SerializeField]
    public GameObject[] diceLine = new GameObject[8];
    private bool diceLineActive = true;
    private int[,] lineConnect = { { -1, -1, -1, -1, -1, -1, -1, -1 } ,
                                    { -1, -1, -1, -1, -1, -1, -1, -1 }}; // idx가 색. 내용물이 연결 캐릭터
    private string[] outlineColor = {"#F39591", "#7EC968", "#B8EAFB", "#FBF6B8" };


    private int specialVal = 0;// 1 : chihuahua 전용

    public void setLineConnect(int characterIdx, int diceIdx)
    {
        lineConnect[0, characterIdx] = diceIdx;
        lineConnect[1, characterIdx] = diceIdx;
        updateCharacterOutline(-1);
    }
    public void setLineConnect(int characterIdx, int diceIdx, int skillIdx)
    {
        lineConnect[skillIdx, characterIdx] = diceIdx;
        updateCharacterOutline(-1);
    }
    public void drawLineDiceCharacter()
    {
        for (int i = 0; i < 4; i++)
        {
            if (!diceLineActive)
            {
                diceLine[i].GetComponent<LineRenderer>().positionCount = 0;
            }
            else
            {
                if (lineConnect[0, i] >= 0 && lineConnect[1, i] >= 0)
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 3;
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(0, diceUIChk[lineConnect[0, i]].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(1, myCharacterObjUIMid[i].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(2, diceUIChk[lineConnect[1, i]].transform.position);
                }
                else if (lineConnect[0, i] >= 0)
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 2;
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(0, diceUIChk[lineConnect[0, i]].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(1, myCharacterObjUIMid[i].transform.position);
                }
                else if (lineConnect[1, i] >= 0)
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 2;
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(0, diceUIChk[lineConnect[1, i]].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(1, myCharacterObjUIMid[i].transform.position);
                }
                else
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 0;
                }
            }
        }
        for (int i = 4; i < 8; i++)
        {
            if (!diceLineActive)
            {
                diceLine[i].GetComponent<LineRenderer>().positionCount = 0;
            }
            else
            {
                if (lineConnect[0, i] >= 0 && lineConnect[1, i] >= 0)
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 3;
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(0, diceUIChk[lineConnect[0, i]].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(1, enemyCharacterObjUIMid[i - 4].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(2, diceUIChk[lineConnect[1, i]].transform.position);
                }
                else if (lineConnect[0, i] >= 0)
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 2;
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(0, diceUIChk[lineConnect[0, i]].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(1, enemyCharacterObjUIMid[i - 4].transform.position);
                }
                else if (lineConnect[1, i] >= 0)
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 2;
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(0, diceUIChk[lineConnect[1, i]].transform.position);
                    diceLine[i].GetComponent<LineRenderer>().SetPosition(1, enemyCharacterObjUIMid[i - 4].transform.position);
                }
                else
                {
                    diceLine[i].GetComponent<LineRenderer>().positionCount = 0;
                }
            }
        }
    }

    public int[] myCoolTimeArr = { 0,0,0,0, 0, 0, 0, 0 };
    public int[] enemyCoolTimeArr = { 0, 0, 0, 0 , 0, 0, 0, 0 };
    public int getMyCoolTime(int idx) {
        return myCoolTimeArr[idx];
    }
    public int getEnemyCooltime(int idx)
    {
        return enemyCoolTimeArr[idx];
    }
    public void setSkillCoolTime(bool team, int idx)
    {
        if (team && ((int)AdventureReadyManager.Instance.changePosToLevel(2) != 0))
        {
            //if (AdventureManager.Instance.getAdminMode() == 0)
            {
                myCoolTimeArr[idx / 10 * 2 + idx % 10] = 1 + (int)AdventureReadyManager.Instance.changePosToLevel(2);
                upDownManager.Instance.setSkillCoolTimeCover(idx / 10 * 2 + idx % 10, true, true);
                upDownManager.Instance.changeUnderSkillCover(idx / 10, idx % 10, false);
            }
        }
        else
        {
            enemyCoolTimeArr[idx / 10 + idx % 10 * 4] = 2;
        }
    }
    public void initSkillCoolTime()
    {
        for (int i = 0; i < 8; i++)
        {
            myCoolTimeArr[i] = 0;
            enemyCoolTimeArr[i] = 0;
        }
        minusSkillCoolTime();
    }
    public void minusSkillCoolTime()
    {
        for (int i = 0; i < 8; i++)
        {
            if (myCharacter[i/2] != null && myCharacter[i/2].getCurState() == 0 )
            {
                if (myCoolTimeArr[i] > 0)
                {
                    myCoolTimeArr[i] -= 1;
                    if(myCoolTimeArr[i] == 1)
                    {
                        upDownManager.Instance.setSkillCoolTimeOnlyOne(i);
                    }
                    if (myCoolTimeArr[i] == 0) {
                        upDownManager.Instance.setSkillCoolTimeCover(i, false, true);
                    }
                }
                if (myCoolTimeArr[i] == 0)
                {
                    upDownManager.Instance.setSkillCoolTimeCover(i, false, false);
                    upDownManager.Instance.changeUnderSkillCover(i / 2, i % 2, true);
                }
            }
            else {
                upDownManager.Instance.setSkillCoolTimeCover(i, false, false);
                upDownManager.Instance.changeUnderSkillCover(i / 2, i % 2, false);
            }
            if (enemyCharacter[i % 4] != null && enemyCharacter[i % 4].getCurState() == 0)
            {
                if (enemyCoolTimeArr[i] > 0)
                {
                    enemyCoolTimeArr[i] -= 1;
                }
            }
        }
    }

    private int battleOttogi;

    public void setBattleOttogi(int input)
    {
        battleOttogi = input;
    }
    public void hoverInEquip(int input) {
        int characterIdx = input / 2;
        int itemIdx = input % 2;
        if ( characterIdx < 4 && myCharacter[characterIdx] != null && 
            myCharacter[characterIdx].getItem(itemIdx) != null && myCharacter[characterIdx].getItem(itemIdx).getIdx() != 0) {
            ToolBarManager.Instance.setToolBar(myCharacter[characterIdx].getItem(itemIdx));
        }
        else if (characterIdx >= 4 && enemyCharacter[characterIdx-4] != null &&
            enemyCharacter[characterIdx-4].getItem(itemIdx) != null && enemyCharacter[characterIdx-4].getItem(itemIdx).getIdx() != 0)
        {
            ToolBarManager.Instance.setToolBar(enemyCharacter[characterIdx-4].getItem(itemIdx));
        }
    }
    public void updateEquipUI(int characterIdx, int itemIdx)
    {
        if (characterIdx < 4)
        {
            if (getCharacter(characterIdx) != null && getCharacter(characterIdx).getCurState() == 0 &&
                getCharacter(characterIdx).getItem(itemIdx) != null && getCharacter(characterIdx).getItem(itemIdx).getIdx() != 0)
            {

                Item itemTemp = getCharacter(characterIdx).getItem(itemIdx);
                if (itemTemp.getActiveTiming() < 100) equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/equipImage/spr_equip_sword");
                else if (itemTemp.getActiveTiming() < 200) equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/equipImage/spr_equip_shield");
                else if (itemTemp.getActiveTiming() < 300) equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/equipImage/spr_equip_flag");

            }
            else
            {
                equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            }
        }
        if (characterIdx >= 4)
        {
            if (enemyCharacter[characterIdx - 4] != null && enemyCharacter[characterIdx - 4].getCurState() == 0 &&
            enemyCharacter[characterIdx - 4].getItem(itemIdx) != null && enemyCharacter[characterIdx - 4].getItem(itemIdx).getIdx() != 0)
            {
                Item itemTemp = enemyCharacter[characterIdx - 4].getItem(itemIdx);
                if (itemTemp.getActiveTiming() < 100) equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/equipImage/spr_equip_sword");
                else if (itemTemp.getActiveTiming() < 200) equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/equipImage/spr_equip_shield");
                else if (itemTemp.getActiveTiming() < 300) equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/equipImage/spr_equip_flag");
            }
            else
            {
                equipUI[characterIdx * 2 + itemIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            }
        }
    }

    public void clickItemNotGetYesButton()
    {
        click_bosang(-1);
    }
    public void clickItemNotGetNoButton()
    {
        itemNotGetEntity.SetActive(false);
    }
    public void clickItemNotGetActive()
    {
        itemNotGetText.text = TalkManager.Instance.getDesc(138);
        itemNotGetEntity.SetActive(true);
    }
    public void hoverInCharacter(int idx)
    {
        if (curPhase != 3 )
        {
            return;
        }
        if (idx < 4 && myCharacter[idx] != null && myCharacter[idx].getCurState() == 0)
        {
            ToolBarManager.Instance.setToolBar(myCharacter[idx]);

            //myCharacterObjUI[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(myCharacterObjUI[idx].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(myCharacterObjUI[idx].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
            updateCharacterOutline(idx);
            //myCharacterObjUI[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(myCharacterObjUI[idx].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(myCharacterObjUI[idx].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
        }
        else if (idx >= 4 && idx<8 && enemyCharacter[idx - 4] != null && enemyCharacter[idx-4].getCurState() == 0)
        {
            
            ToolBarManager.Instance.setToolBar(enemyCharacter[idx-4]);
            //enemyCharacterObjUI[idx - 4].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(enemyCharacterObjUI[idx - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(enemyCharacterObjUI[idx - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
            updateCharacterOutline(idx);
            //enemyCharacterObjUI[idx - 4].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(enemyCharacterObjUI[idx - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(enemyCharacterObjUI[idx - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
        }
    }

    public void hoverOutCharacter(int idx)
    {
        /*
        for (int i = 0; i < 4; i++)
        {
            enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
            myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        }
        */
        updateCharacterOutline(-1);
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void updateCharacterOutline(int hoverIdx)
    {
        for (int i = 0; i < 4; i++)
        {
            if (i == hoverIdx)
            {
                myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(myCharacterObjUI[i].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(myCharacterObjUI[i].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
                myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetColor("_OutlineColor", Color.white);
            }
            else
            {
                if (lineConnect[0, i] >= 0 || lineConnect[1, i] >= 0)
                {
                    myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(myCharacterObjUI[i].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(myCharacterObjUI[i].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
                    ColorUtility.TryParseHtmlString(outlineColor[i], out Color newColor);
                    myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetColor("_OutlineColor", newColor);
                }
                else
                {
                    myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
                }
            }
        }
        for (int i = 4; i < 8; i++)
        {
            if (i == hoverIdx)
            {
                enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
                enemyCharacterObjUI[i-4].GetComponent<SpriteRenderer>().material.SetColor("_OutlineColor", Color.white);
            }
            else
            {
                if (lineConnect[0, i] >= 0 || lineConnect[1, i] >= 0)
                {
                    enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().material.SetInt("_Radius", (int)(enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit) * (int)(enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().sprite.pixelsPerUnit));
                    ColorUtility.TryParseHtmlString(outlineColor[i - 4], out Color newColor);
                    enemyCharacterObjUI[i - 4].GetComponent<SpriteRenderer>().material.SetColor("_OutlineColor", newColor) ;
                }
                else
                {
                    enemyCharacterObjUI[i-4].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
                }
            }
        }
    }

    public void useGiveUpBtn()
    {
        if (!giveUpChk)
        {
            if (AdventureManager.Instance.getTutorial() != 0 && !jsonDataManager.Instance.getTutorialDid())
            {
                giveUpChk = false;
                fullUI.showFull(14);
            }
            else
            {
                giveUpChk = true;
            }
        }
    }

    public void hoverRotateAble(GameObject gameObjectTemp, int eventType, bool onOff) {
        if (eventType == 0) gameObjectTemp.GetComponent<hoverRotate>().shakeAble(onOff);
        else if (eventType == 1) gameObjectTemp.GetComponent<hoverRotate>().expandAble(onOff);
    }

    public void shakeObject(GameObject gameObjectTemp) {
        gameObjectTemp.GetComponent<hoverRotate>().shakeStart();
    }
    public void shakeBag()
    {
        shakeObject(bagShake);
    }
    public Character getCharacter(int a) {
        if (a >= 0 && a < 4) return myCharacter[a];
        else if (a >= 4 && a < 8)
        {
            a -= 4;
            return enemyCharacter[a];
        }
        return null;
    }
    public int getDiceNum(int a)
    {
        if (0 <= a && a < 4)
        {
            return myDiceNum[a];
        }
        else if (4 <= a && a < 8)
        {
            a -= 4;
            return enemyDiceNum[a];
        }
        return 0;
    }
    public int getDiceTake(int a)
    {
        if (a < 4) return myDiceTake[a];
        a -= 4;
        return enemyDiceTake[a];
    }
    /*
    public string getSkillName(int skillIdx)
    {
        return myCharacter[skillIdx / 10].skillUse(skillIdx % 10).getSkillName();
    }
    */
    int bossResult = 0;
    int bossPhase = 0;
    int lastMeet = 0;

    public void talkAnim(int idx)
    {
        if(idx == 10048) //cut bard
        {
            enemyCharacterObjUIAnim[1].Play("CutIdle");
        }
        if (idx == 10000) //revive greret dolls
        {
            enemyCharacterObjUIAnim[0].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10079);
            enemyCharacterObjUIAnim[2].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10079);
            enemyCharacterObjUIAnim[3].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10079);
            for(int i=0;i<4;i++) enemyCharacterObjUIAnim[i].Play("Create", -1, 0f);
        }

        if (idx == 10021) // grin summon ail body
        {
            endingManager.Instance.endingPhase1(1);
        }
        if(idx == 10022) // grin take destiny from ail doll
        {
            endingManager.Instance.endingPhase1(2);
        }
        if(idx == 10023)
        {
            endingManager.Instance.endingPhase1(-1);
            endingManager.Instance.endingPhase2(0);
        }
        if (idx == 10024)
        {
            endingManager.Instance.endingPhase2(1);
        }
        if(idx == 10025)
        {
            endingManager.Instance.setRockDropState(0);
        }
        if(idx == 10026)
        {
            endingManager.Instance.setRockDropState(1);
        }

        if (idx == 10049)
        {
            for(int i=0;i<4;i++) enemyCharacterObjUIAnim[i].Play("Empty", -1, 0f);
            enemyCharacterObjUIAnim[2].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10080);
            enemyCharacterObjUIAnim[2].Play("GreretBug", -1, 0f); 
        }
        if (idx == 10050)
        {
            enemyCharacterObjUIAnim[2].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10080);
            enemyCharacterObjUIAnim[2].Play("Idle", -1, 0f);
            updateBattleBackground("grinBoss_1");
        }
        if(idx == 10051)
        {
            enemyCharacterObjUIAnim[1].runtimeAnimatorController = CharacterManager.Instance.getOriginAnimator(-2);
            enemyCharacterObjUIAnim[1].Play("OnlyGrin", -1, 0f);
        }
    }
    public void changeBossPhase(int a)
    {
        bossPhase = 0;
        bossResult = 0;
        lastMeet = 0;
        bosang_click = true;

        
        if (a >= 100)
        {
            
            lastMeet = a - 100;
            if (a == 100) lastMeet = 1;
            
            bossResult = 1;
            bossPhase = a;
            if (bossPhase == 100 && !jsonDataManager.Instance.getOwlBattleWin())
            {
                    bosang_click = false;
            }
            if(bossPhase == 101) { bosang_click = false; }
            if (bossPhase == 103 && !jsonDataManager.Instance.getGraceBattleWin())
            {
                    bosang_click = false;
            }
            if(bossPhase == 105 && jsonDataManager.Instance.getChapterRead(4, 2) == 0)
            {
                bosang_click = false;
            }
        }
    }
    private void myDiceChange(int idx, int characterIdx, int skillIdx)
    {
        shakeObject(myDiceUI[idx]);
        if (skillIdx == -999)
        {
            if (myDiceTake[idx] != -999)
            { //제거인 경우, 해당 주사위를 사용하던 스킬 불 꺼트리기
                myFireObj[myDiceTake[idx] / 10, myDiceTake[idx] % 10].Stop(true);
            }
            myDiceTake[idx] = -999;
            return;
        }
        else
        {
            myDiceTake[idx] = characterIdx * 10 + skillIdx; //캐릭터하고 사용하는 스킬에 대해 값 생성
            
        }
    }
    private void enemyDiceChange(int idx, int skillIdx) {

        if (skillIdx == -999)
        {
            if (enemyDiceTake[idx] != -999) { //제거인 경우, 해당 주사위를 사용하던 스킬 불 꺼트리기
                enemyFireObj[enemyDiceTake[idx] / 10, enemyDiceTake[idx] % 10].Stop(true);
            }
            enemyDiceTake[idx] = -999;
            return;
        }
        else
        {
            enemyDiceTake[idx] = (skillIdx % 4) * 10 + skillIdx / 4; //캐릭터하고 사용하는 스킬에 대해 값 생성
        }
    }


    private long getTotalHp(Character character)
    {
        return character.getHp() + character.getCharacter_battle().getArmor();
    }
    private long getTotalAtk(Character character)
    {
        return character.getPhyAtk() + character.getCharacter_battle().getAtk();
    }

    //전투 ui 에 대한 함수들 모음 updateBattleUI()로 지속적으로 업데이트 해줄것 
    #region

    private bool characterInfoOpenAble = true; //다른 목적으로 쓰는 중(최종 보상 획득 씬에서 아이템 선택창 나왔는지 여부)
    private bool getLoseChk = false; // 패배씬 나왔을때 true바꿈. 패배씬 나오는 동안은 캐릭터랑 아이템 사용 안되도록

    #endregion  

    public int getCurPhase()
    {
        return curPhase;
    }
    public void updateHpCover(int characterIdx, int opt)
    {
        if (characterIdx < 4)
        {
            if(opt == 0) myHpUIBackCover[characterIdx].GetComponent<Animator>().Play("ArmorCreate", -1, 0f);
            if(opt == 1) myHpUIBackCover[characterIdx].GetComponent<Animator>().Play("ArmorBreak", -1, 0f);
        }
        else if (characterIdx < 8)
        {
            if (opt == 0) enemyHpUIBackCover[characterIdx-4].GetComponent<Animator>().Play("ArmorCreate, -1, 0f");
            if (opt == 1) enemyHpUIBackCover[characterIdx-4].GetComponent<Animator>().Play("ArmorBreak", -1, 0f);
        }
    }

    public string hpToString(long hpVal)
    {
        if (hpVal > 1000000000000000000)
        {
            return (hpVal / 1000000000000000000).ToString() + "Qi";
        }
        else if (hpVal > 1000000000000000)
        {
            return (hpVal / 1000000000000000).ToString() + "Qa";
        }
        else if (hpVal > 1000000000000)
        {
            return (hpVal / 1000000000000).ToString() + "T";
        }
        else if (hpVal > 1000000000)
        {
            return (hpVal / 1000000000).ToString() + "B";
        }
        else if (hpVal > 1000000)
        {
            return (hpVal / 1000000).ToString() + "M";
        }
        else if (hpVal>1000)
        {
            return (hpVal / 1000).ToString() + "K";
        }
        return hpVal.ToString();
    }

    public void updateHp()
    {
        //아이템 창 나오는 중에는 안보이게
        if (curPhase == 6 && winningCheck() == 1)
        {
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
            {
                myHpUI[i].GetComponent<TextMeshPro>().text = hpToString(myCharacter[i].getHp());
                if (myCharacter[i].getArmor() > 0)
                {
                    if (myCharacter[i].getArmor() > 9) myHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_armor_full");
                    else myHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_armor_" + myCharacter[i].getArmor());
                }
                else if (myCharacter[i].getHp() <= 0)
                {
                    myHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_hp_0");
                }
                else
                {
                    long hpTemp = myCharacter[i].getMaxHp() * 2;
                    long hpTemp2 = myCharacter[i].getHp() * 10 / hpTemp;
                    if (hpTemp2 == 5) hpTemp2 = 4; 
                    myHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_hp_" + (hpTemp2 +1).ToString());
                }
            }
            else
            {
                myHpUI[i].GetComponent<TextMeshPro>().text = "";
                myHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_hp_0");
            }

            if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0)
            {
                enemyHpUI[i].GetComponent<TextMeshPro>().text = hpToString(enemyCharacter[i].getHp());
                if (enemyCharacter[i].getArmor() > 0)
                {
                    if (enemyCharacter[i].getArmor() > 9) enemyHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_armor_full");
                    else enemyHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_armor_" + enemyCharacter[i].getArmor());
                }
                else if (enemyCharacter[i].getHp() <= 0)
                {
                    enemyHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_hp_0");
                }
                else
                {
                    long hpTemp = enemyCharacter[i].getMaxHp() * 2;
                    long hpTemp2 = (enemyCharacter[i].getHp() * 10/ hpTemp);
                    if (hpTemp2 == 5) hpTemp2 = 4;
                    enemyHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_hp_" + (hpTemp2 + 1).ToString());
                }
            }
            else
            {
                enemyHpUI[i].GetComponent<TextMeshPro>().text = "";
                enemyHpUIBack[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/hpUI/spr_hp_0");
            }
        }
    }
    private void InitSetOfEnemySkill() //추후 적군 스킬 자동 발사를 위해 스킬을 미리 받아둔다.
    {

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 2; j++)
            {

                if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0)
                {
                    enemySkill[i + j * 4] = enemyCharacter[i].skillUse(j);
                    enemySkillDiceNum[i + j * 4] = enemySkill[i + j * 4].getNeedDiceNum();
                    for (int k = 0; k < 4; k++)
                    {
                        enemySkillDiceVal[i + j * 4, k] = enemySkill[i + j * 4].getNeedDice(k);
                    }
                }
                else // 스킬을 받아올 수 없는 경우 -999(의미없는 값 넣기)  스킬에 대해서 접근 안하게 조심할것(추후에 빈 스킬 추가하는 방법도?)
                {
                    enemySkillDiceNum[i + j * 4] = -999;
                    for (int k = 0; k < 4; k++)
                    {
                        enemySkillDiceVal[i + j * 4, k] = -999;
                    }
                }
            }
        }
    }

    //현재 주사위 값들을 기반으로 스킬을 할당한다.
    private void MakeEnemyAttackSet() 
    {
        List<int> liveCharacterList = new List<int>();
        List<int> liveSkillList = new List<int>();
        for (int i = 0; i < 4; i++)
        {
            enemyFireObj[i, 0].Stop();
            enemyFireObj[i, 1].Stop();
            enemyDiceChange(i, -999);
        }
        for (int i = 0; i < 4; i++)
        {
            if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0)
            {
                liveCharacterList.Add(i);
            }
        }
        for (int i = 0; i < 8; i++)
        {
            if (enemyCharacter[i%4] != null && enemyCharacter[i%4].getCurState() == 0 &&
                //enemySkillDiceNum[i/2] != -999 && 
                enemyCoolTimeArr[i] == 0) {
               
                liveSkillList.Add(i);

            }
        }

        for (int skillIdx0 = liveSkillList.Count - 1; skillIdx0 >= 0; skillIdx0--)
        {
            //특수 변수 확인
            int characterIdxTemp = liveSkillList[skillIdx0] % 4;
            int skillIdxTemp = liveSkillList[skillIdx0] / 4;
            //만약 special한 공격이고(스택사용)

            int skillIdx = liveSkillList[skillIdx0];
            for (int diceIdx = 0; diceIdx <= liveCharacterList.Count - enemySkillDiceNum[skillIdx]; diceIdx++)
            {

                //필요 주사위가 1칸인 경우
                if (enemySkillDiceNum[skillIdx] == 1)
                {
                    if (enemyDiceTake[liveCharacterList[diceIdx]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 0], enemyDiceNum[liveCharacterList[diceIdx]])) { // 첫번쨰주사위가 겹치는 경우
                        enemyDiceChange(liveCharacterList[diceIdx], skillIdx);
                        //liveCharacterList.RemoveAt(diceIdx);
                        break;
                    }

                }
                //필요 주사위가 2칸인 경우
                else if (enemySkillDiceNum[skillIdx] == 2)
                {
                    if (enemyDiceTake[liveCharacterList[diceIdx]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 0], enemyDiceNum[liveCharacterList[diceIdx]]) &&
                        enemyDiceTake[liveCharacterList[diceIdx + 1]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 1], enemyDiceNum[liveCharacterList[diceIdx + 1]]))
                    { // 첫번쨰주사위가 겹치는 경우
                        enemyDiceChange(liveCharacterList[diceIdx], skillIdx);
                        enemyDiceChange(liveCharacterList[diceIdx + 1], skillIdx);
                        //liveCharacterList.RemoveAt(diceIdx);
                        //liveCharacterList.RemoveAt(diceIdx);
                        break;
                    }

                }
                else if (enemySkillDiceNum[skillIdx] == 3) //필요 주사위가 3칸인 경우
                {
                    if (enemyDiceTake[liveCharacterList[diceIdx]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 0], enemyDiceNum[liveCharacterList[diceIdx]]) &&
                        enemyDiceTake[liveCharacterList[diceIdx + 1]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 1], enemyDiceNum[liveCharacterList[diceIdx + 1]]) &&
                        enemyDiceTake[liveCharacterList[diceIdx + 2]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 2], enemyDiceNum[liveCharacterList[diceIdx + 2]]))
                    {
                        enemyDiceChange(liveCharacterList[diceIdx], skillIdx);
                        enemyDiceChange(liveCharacterList[diceIdx + 1], skillIdx);
                        enemyDiceChange(liveCharacterList[diceIdx + 2], skillIdx);
                        /*liveCharacterList.RemoveAt(diceIdx);
                        liveCharacterList.RemoveAt(diceIdx);
                        liveCharacterList.RemoveAt(diceIdx);*/
                        break;

                    }

                }
                else if (enemySkillDiceNum[skillIdx] == 4) //필요 주사위가 4칸인 경우
                {
                    if (enemyDiceTake[liveCharacterList[diceIdx]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 0], enemyDiceNum[liveCharacterList[diceIdx]]) &&
                        enemyDiceTake[liveCharacterList[diceIdx + 1]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 1], enemyDiceNum[liveCharacterList[diceIdx + 1]]) &&
                        enemyDiceTake[liveCharacterList[diceIdx + 2]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 2], enemyDiceNum[liveCharacterList[diceIdx + 2]]) &&
                        enemyDiceTake[liveCharacterList[diceIdx + 3]] == -999 && condition_diceSkillCheck(enemySkillDiceVal[skillIdx, 3], enemyDiceNum[liveCharacterList[diceIdx + 3]]))
                    {
                        enemyDiceChange(liveCharacterList[diceIdx], skillIdx);
                        enemyDiceChange(liveCharacterList[diceIdx + 1], skillIdx);
                        enemyDiceChange(liveCharacterList[diceIdx + 2], skillIdx);
                        enemyDiceChange(liveCharacterList[diceIdx + 3], skillIdx);
                        /*liveCharacterList.RemoveAt(diceIdx);
                        liveCharacterList.RemoveAt(diceIdx);
                        liveCharacterList.RemoveAt(diceIdx);
                        liveCharacterList.RemoveAt(diceIdx);*/
                        break;
                    }

                }
            }
        }
    }
    public int MakeMyAttackSet(bool onlyChk, int characterIdx, int skillSelIdx, int selDiceIdx)//0 : 불가능 1 : 가능 2 : 가능하지만, 이미 다른 스킬이 배치되어있음.
    {
        if (myCharacter[characterIdx] == null || myDice[selDiceIdx] == null) return 0;

        Skill skill = myCharacter[characterIdx].skillUse(skillSelIdx);
        List<int> liveCharacterList = new List<int>();
        for (int i = selDiceIdx; i < 4; i++)
        {
            if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
            {
                liveCharacterList.Add(i);
            }
        }
        if (skill.getNeedDiceNum() > liveCharacterList.Count)
        {
            return 0;
        }

        //필요 주사위가 1칸인 경우
        if (skill.getNeedDiceNum() == 1)
        {
            if (condition_diceSkillCheck(skill.getNeedDice(0), myDiceNum[liveCharacterList[0]]))
            { // 첫번쨰주사위가 겹치는 경우
                if (myDiceTake[liveCharacterList[0]] == -999 )
                {
                    if (!onlyChk) myDiceChange(liveCharacterList[0], characterIdx, skillSelIdx);
                    return 1;
                }
                else
                {
                    return 2;
                }
                
            }
        }
        //필요 주사위가 2칸인 경우
        else if (skill.getNeedDiceNum() == 2)
        {
            if ( condition_diceSkillCheck(skill.getNeedDice(0), myDiceNum[liveCharacterList[0]]) 
                && condition_diceSkillCheck(skill.getNeedDice(1), myDiceNum[liveCharacterList[1]]))
            { // 첫번쨰주사위가 겹치는 경우
                if (myDiceTake[liveCharacterList[0]] == -999 && myDiceTake[liveCharacterList[1]] == -999)
                {
                    if (!onlyChk)
                    {
                        myDiceChange(liveCharacterList[0], characterIdx, skillSelIdx);
                        myDiceChange(liveCharacterList[1], characterIdx, skillSelIdx);
                    }
                    return 1;
                }
                else { return 2; }
            }

        }
        else if (skill.getNeedDiceNum() == 3)
        {
            if ( condition_diceSkillCheck(skill.getNeedDice(0), myDiceNum[liveCharacterList[0]]) &&
                 condition_diceSkillCheck(skill.getNeedDice(1), myDiceNum[liveCharacterList[1]]) &&
                condition_diceSkillCheck(skill.getNeedDice(2), myDiceNum[liveCharacterList[2]]))
            { // 첫번쨰주사위가 겹치는 경우
                if (myDiceTake[liveCharacterList[0]] == -999 &&
                    myDiceTake[liveCharacterList[1]] == -999 &&
                    myDiceTake[liveCharacterList[2]] == -999)
                {
                    if (!onlyChk)
                    {
                        myDiceChange(liveCharacterList[0], characterIdx, skillSelIdx);
                        myDiceChange(liveCharacterList[1], characterIdx, skillSelIdx);
                        myDiceChange(liveCharacterList[2], characterIdx, skillSelIdx);
                    }
                    return 1;
                }
                else { return 2; }
            }
        }
        else if (skill.getNeedDiceNum() == 4)
        {
            if (condition_diceSkillCheck(skill.getNeedDice(0), myDiceNum[liveCharacterList[0]]) &&
                condition_diceSkillCheck(skill.getNeedDice(1), myDiceNum[liveCharacterList[1]]) &&
                 condition_diceSkillCheck(skill.getNeedDice(2), myDiceNum[liveCharacterList[2]]) &&
                 condition_diceSkillCheck(skill.getNeedDice(3), myDiceNum[liveCharacterList[3]]))
            { // 첫번쨰주사위가 겹치는 경우
                if (myDiceTake[liveCharacterList[0]] == -999 &&
                    myDiceTake[liveCharacterList[1]] == -999 &&
                    myDiceTake[liveCharacterList[2]] == -999 &&
                    myDiceTake[liveCharacterList[3]] == -999)
                {
                    if (!onlyChk)
                    {
                        myDiceChange(liveCharacterList[0], characterIdx, skillSelIdx);
                        myDiceChange(liveCharacterList[1], characterIdx, skillSelIdx);
                        myDiceChange(liveCharacterList[2], characterIdx, skillSelIdx);
                        myDiceChange(liveCharacterList[3], characterIdx, skillSelIdx);
                    }
                    return 1;
                }
                else
                {
                    return 2;
                }
            }
        }

        return 0;
    }


    public bool skillEmptyChk()
    {
        return 
            myDiceTake[0] == -999 &&
            myDiceTake[1] == -999 &&
            myDiceTake[2] == -999 &&
            myDiceTake[3] == -999 ;
    }

    public void click_dice(int diceIdx)
    {
        if (currentLightUI == 0 && currentMoveUI == 0)
        {
            if (curPhase == 3)
            {
                SoundManager_Sfx.Instance.playSound(4);
                if (diceIdx >= 0 && diceIdx < 4) click_characterSkill_Dice(diceIdx); //아군 스킬 배정용
                else if (diceIdx >= 4 && diceIdx < 8) click_enemySkill_Dice(diceIdx);
            }
            else if (curPhase == 5)
            {
                SoundManager_Sfx.Instance.playSound(3);
                if (diceIdx >= 0 && diceIdx < 4) click_BattleSkill_dice(diceIdx); //아군 스킬 사용
            }
        }
    }

    //주사위 UI를 해당 높이로 변경한다
    private IEnumerator MoveUI(GameObject gameObjTemp, float inputY)
    {
        currentMoveUI++;
        float termY = 0.2f;
        Vector3 destination = new Vector3(gameObjTemp.transform.position.x, inputY, 0);
        if (gameObjTemp.transform.position.y < inputY)
        {
            termY *= -1;

            while (gameObjTemp.transform.position.y < inputY + termY)
            {
                gameObjTemp.transform.position = Vector3.Lerp(gameObjTemp.transform.position, destination, 0.05f);
                yield return new WaitForSeconds(0.01f);
            }
        }
        else
        {
            while (gameObjTemp.transform.position.y > inputY + termY)
            {
                gameObjTemp.transform.position = Vector3.Lerp(gameObjTemp.transform.position, destination, 0.05f);
                yield return new WaitForSeconds(0.01f);
            }
        }
        gameObjTemp.transform.position = destination;


        currentMoveUI--;
    }
    private IEnumerator MoveUI(GameObject gameObjTemp, float inputY, float delayTemp)
    {
        currentMoveUI++;
        yield return new WaitForSeconds(delayTemp);
        float termY = 0.2f;
        Vector3 destination = new Vector3(gameObjTemp.transform.position.x, inputY, 0);
        if (gameObjTemp.transform.position.y < inputY)
        {
            termY *= -1;

            while (gameObjTemp.transform.position.y < inputY + termY)
            {
                gameObjTemp.transform.position = Vector3.Lerp(gameObjTemp.transform.position, destination, 0.05f);
                yield return new WaitForSeconds(0.01f);
            }
        }
        else
        {
            while (gameObjTemp.transform.position.y > inputY + termY)
            {
                gameObjTemp.transform.position = Vector3.Lerp(gameObjTemp.transform.position, destination, 0.05f);
                yield return new WaitForSeconds(0.01f);
            }
        }
        gameObjTemp.transform.position = destination;
        
        currentMoveUI--;
    }

    //스킬 선택 시 주사위UI를 업데이트 하는 함수
    void updateMyDiceUI()
    {
        int curSkillVal = -999;
        int startIdx = -999;
        int endIdx = -999;

        //초기화
        for (int i = 0; i < 4; i++)
        {
            if (i < 3) diceUIChain[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            diceUIChk[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            setLineConnect(i, -1);
        }
        for (int i = 0; i < 4; i++)
        {
            if (myCharacter[i] == null || myCharacter[i].getCurState() != 0) continue;
            if (curSkillVal != -999)// 이미 시작점이 있는 경우
            {
                if (myDiceTake[i] != -999) // 해당 주사위가 빈칸이 아니면
                {
                    if (myDiceTake[i] == curSkillVal)  //같은 값을 받았을때
                    {
                        updateDiceUI_draw(curSkillVal / 10, curSkillVal % 10, i, false, true); //서브그리기
                    }
                    else // 다른 값을 받았을때
                    {
                        updateDiceUI_draw_chain(curSkillVal / 10, curSkillVal % 10, startIdx, endIdx); //이전 기반으로 chain 걸기
                        curSkillVal = myDiceTake[i];
                        updateDiceUI_draw(curSkillVal / 10, curSkillVal % 10, i, true, true); //스타트 그리기
                        startIdx = i;
                    }
                    endIdx = i;   //end 업데이트
                }

            }
            else // 시작점을 찾고 있는 경우
            {
                if (myDiceTake[i] != -999) // 해당 주사위가 빈칸이 아니면
                {
                    curSkillVal = myDiceTake[i];
                    updateDiceUI_draw(curSkillVal / 10, curSkillVal % 10, i, true, true); //스타트 그리기
                    startIdx = i; endIdx = i;
                }
            }

        }
        if (curSkillVal != -999) //끝에 도달했지만 chain이 필요한 경우
        {
            updateDiceUI_draw_chain(curSkillVal / 10, curSkillVal % 10, startIdx, endIdx); //이전 기반으로 chain 걸기
        }
    }

    //적팀 조합에 대한 주사위 UI를 업데이트 하는 함수 : 아직 테스트 못해봄
    void updateEnemyDiceUI()
    {
        int curSkillVal = -999;
        int startIdx = -999;
        int endIdx = -999;
        for (int i = 4; i < 8; i++)
        {
            if (i < 7) diceUIChain[i - 1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            diceUIChk[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            setLineConnect(i, -1);
        }
        for (int i = 4; i < 8; i++)
        {
            if (enemyCharacter[i - 4] == null || enemyCharacter[i - 4].getCurState() != 0) continue;

            if (curSkillVal != -999)// 이미 시작점이 있는 경우
            {

                if (enemyDiceTake[i - 4] != -999) // 해당 주사위가 빈칸이 아니면
                {
                    if (enemyDiceTake[i - 4] == curSkillVal)  //같은 값을 받았을때
                    {
                        updateDiceUI_draw(curSkillVal / 10, curSkillVal % 10, i, false, false); //서브그리기
                    }
                    else // 다른 값을 받았을때
                    {
                        updateDiceUI_draw_chain(curSkillVal / 10, curSkillVal % 10, startIdx - 1, endIdx - 1); //이전 기반으로 chain 걸기 (chain은 6개자리 사이즈를 사용하므로 1씩 빼주었다)
                        curSkillVal = enemyDiceTake[i - 4];
                        updateDiceUI_draw(curSkillVal / 10, curSkillVal % 10, i, true, false); //스타트 그리기
                        startIdx = i;
                    }
                    endIdx = i;   //end 업데이트
                }

            }
            else // 시작점을 찾고 있는 경우
            {
                if (enemyDiceTake[i - 4] != -999) // 해당 주사위가 빈칸이 아니면
                {
                    curSkillVal = enemyDiceTake[i - 4];
                    updateDiceUI_draw(curSkillVal / 10, curSkillVal % 10, i, true, false); //스타트 그리기
                    startIdx = i; endIdx = i;
                }
            }

        }
        if (curSkillVal != -999) //끝에 도달했지만 chain이 필요한 경우
        {
            updateDiceUI_draw_chain(curSkillVal / 10, curSkillVal % 10, startIdx - 1, endIdx - 1); //이전 기반으로 chain 걸기 chain은 6개자리 사이즈를 사용하므로 1씩 빼주었다)
        }
    }

    //주사위를 그리기 위한 함수
    void updateDiceUI_draw(int characterIdx, int skillIdx, int diceIdx, bool startPoint, bool myTeam)
    {
        string strTemp = "dice_skillChk_";
        strTemp += "full_";
        //if (skillIdx == 0) strTemp += "up_"; else strTemp += "down_";
        strTemp += (characterIdx + 1).ToString();

        

        if (startPoint)
        {
            diceUIChk[diceIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/" + strTemp);
            if(myTeam)setLineConnect(characterIdx, diceIdx, skillIdx);
            else setLineConnect(characterIdx + 4, diceIdx, skillIdx);
        }
        else
        {
            diceUIChk[diceIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/" + strTemp);// + "_sub");
            //if (myTeam) setLineConnect(characterIdx, -1, skillIdx);
            //else setLineConnect(characterIdx + 4, -1, skillIdx);
        }
        /*
        if (characterIdx < 4)
        {
            mySkillUsed[characterIdx, skillIdx] = true;
        }
        else //적군이 사용할 경우 적군 주사위에 적용
        {
            enemySkillUsed[characterIdx, skillIdx] = true;
        }*/
    }
    //주사위간 chain을 그리기 위한 함수
    void updateDiceUI_draw_chain(int characterIdx, int skillIdx, int diceStartIdx, int diceEndIdx)
    {
        string strTemp = "dice_skillChk_";
        //strTemp += "full_";
        if (skillIdx == 0) strTemp += "up_"; else strTemp += "down_";
        strTemp += (characterIdx + 1).ToString();
        for (int i = diceStartIdx; i < diceEndIdx; i++)
        {
            diceUIChain[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/" + strTemp + "_chain");
        }
    }

    public void updateBattleBackground(string backgroundStr)
    {
        if (Resources.Load<Sprite>("sprite/battleUI/spr_field_" + backgroundStr) == null)
        {
            backGroundObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/battleUI/originalVersion/spr_field_" + backgroundStr);
        }
        else {
            backGroundObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/battleUI/spr_field_" + backgroundStr);
        } 
    }
    public void updateBattleFieldBack(int opt)
    {
        if(opt == 0) backGroundObj[2].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/battleUI/spr_background_test");
        if(opt == 1) backGroundObj[2].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/battleUI/originalVersion/spr_fieldBack_grinBoss_1");
        if(opt == 2) backGroundObj[2].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/battleUI/originalVersion/spr_fieldBack_grinBoss_2");
    }

    //phase관리를 위한 코루틴
    //(코루틴이 너무 중첩해서 생기는 거 방지를 위해 만들어둠)
    bool phaseMoveChk(int phaseIdx)
    {
        return (curPhase == phaseIdx && currentLightUI == 0 && currentMoveUI == 0);
    }


    private bool tutorialBattleStartButtonCheck = false;
    private IEnumerator startPhaseManage()
    {
        initSkillCoolTime();

        setBattleFontSize(0,0);
        witchHatButton.SetActive(false);
        upDownManager.Instance.setItemTypeButtonLock(false);
        startBattlePhase();
        itemManager.Instance.enterBattlePhase();
        initTransBySkillUser();
        upDownManager.Instance.activeBattleStart(false);
        if (AdventureManager.Instance.getTutorial() > 0 && AdventureManager.Instance.getTutorial() < 16) tutorialBattleStartButtonCheck = true;
        else tutorialBattleStartButtonCheck = false;

        

        do {
            InitSetOfEnemySkill();
            infoBtn.GetComponent<BoxCollider2D>().enabled = true;
            yield return new WaitUntil(() => phaseMoveChk(1));
            StartCoroutine(diceThrowPhase());
            yield return new WaitUntil(() => phaseMoveChk(2));
            curPhase = 3;
            AdventureManager.Instance.giveUpBtnAble(true);
            //StartCoroutine(witchPowerPhase());
            yield return new WaitUntil(() => phaseMoveChk(3));

            if (AdventureManager.Instance.getTutorial() > 0 && AdventureManager.Instance.getTutorial() <16)
            {
                upDownManager.Instance.activeBattleStart(false);
            }
            StartCoroutine(skillSelectPhase());
            yield return new WaitUntil(() => phaseMoveChk(4) || giveUpChk);
            tutorialBattleStartButtonCheck = false;
            TalkManager.Instance.resetTutorialArrow();
            upDownManager.Instance.activeBattleStart(false);
            AdventureManager.Instance.giveUpBtnAble(false);
            if (!giveUpChk)
            {
                StartCoroutine(readyBattlePhase());
                yield return new WaitUntil(() => phaseMoveChk(5));
                StartCoroutine(battlePhase());
                yield return new WaitUntil(() => phaseMoveChk(6));
                upDownManager.Instance.setItemTypeButtonLock(false);
            }
            StartCoroutine(endPhase());

            yield return new WaitUntil(() => curPhase != 6 && currentLightUI == 0 && currentMoveUI == 0);
            //페이즈가 1로 돌아가지 않았다면(승패 결정) 전투 종료로 반복문 탈출.
        } while (curPhase == 1);

        upDownManager.Instance.setItemTypeButtonLock(false);
        setCurClickSkill(-1);
        deleteSkillCommand();

        //정면 보는 마녀
        updateMoveUI(0);
        upDownManager.Instance.resetUI();

        
    }

    //DiceThrow Phase  Start (phase 1- dice throw start)//
    private IEnumerator diceThrowPhase()
    {
        upDownManager.Instance.activeBattleStart(false);
        for (int i = 0; i < 16; i++){
            updateEquipUI(i / 2, i % 2);
        }
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                myFireObj[i, j] = battleFireObject[i * 2 + j].GetComponent<ParticleSystem>(); myFireObj[i, j].Stop();
                enemyFireObj[i, j] = battleFireObject[i * 2 + j + 8].GetComponent<ParticleSystem>(); enemyFireObj[i, j].Stop();
            }
        }
        witchPowerObj[0].GetComponent<hoverRotate>().expandEnd();
        witchPowerObj[1].GetComponent<hoverRotate>().expandEnd();
        witchPowerObj[2].GetComponent<hoverRotate>().expandEnd();

        for (int i = 0; i < 4; i++)
        { //처음에는 건들여도 별 변화 없도록
            hoverRotateAble(myDiceUI[i], 0, false);
            hoverRotateAble(enemyDiceUI[i], 0, false);
            hoverRotateAble(myDiceUI[i], 1, false);
            hoverRotateAble(enemyDiceUI[i], 1, false);
        }
        for (int i = 0; i < 4; i++)
        {
            myDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            enemyDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        }

        //주사위 굴리기 UI(ui 초기화)

        /*
        for (int i = 0; i < 4; i++)
        {
            StartCoroutine(makeDark(myCharacterObjUI[i], 0.7f));
            StartCoroutine(makeDark(enemyCharacterObjUI[i], 0.7f));
        }
        */
        //updateMoveUI(4);
        /*
        StartCoroutine(MoveUI(characterUI, -75.0f));
        StartCoroutine(MoveUI(diceFullUI, -58.0f));
        StartCoroutine(MoveUI(backGroundObj[0], -78.0f)); // 78f : skillSelect  62f: battle

        StartCoroutine(MoveUI(backGroundObj[3], -250.0f));
        */
        updateBlackAlpha(0);

        diceThrowChk = false;
        StartCoroutine(Dice_Throw_Phase());
        yield return new WaitUntil(() => diceThrowChk);

        
        //yield return new WaitForSeconds(1f);
        curPhase = 2;
    }
    private bool diceThrowChk = false;

    public GameObject[] diceCoverAnimation = new GameObject[8];

    public IEnumerator Dice_Throw_Phase()
    {
        if (curPhase == 1)
        {
            if (AdventureManager.Instance.getTutorial() == 7) {//만약 튜토리얼 중인경우 5번 대화(당황하는 남주인공)
                TalkManager.Instance.startTalk(5);
                yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                TalkManager.Instance.setTutorialArrow(9);
                upDownManager.Instance.activeBattleStart(false);
            }
            else if (AdventureManager.Instance.getTutorial() == 11) //만약 튜토리얼 중인경우 7번 대화(마녀의 운명 마법 사용)
            {
                TalkManager.Instance.startTalk(7);
                yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                upDownManager.Instance.activeBattleStart(false);
            }
            //아군 모든 주사위 던지기
            for (int i = 0; i < 4; i++)
            {
                
                if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
                {
                    myDice[i] = myCharacter[i].dice;
                    diceCoverAnimation[i].GetComponent<Animator>().Play("diceRoll", -1, 0f);
                    diceCoverAnimation[i].transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 4) * -90);
                    //Instantiate(diceRollEff, myDiceUI[i].transform.position, Quaternion.Euler(0, 0, Random.Range(0, 4) * -90)); //사용된 아이템에 대해 effect
                    
                    SoundManager_Sfx.Instance.playSound(2);
                    yield return new WaitForSeconds(0.25f);
                    
                    myDice[i].throwDice();
                    myDiceNum[i] = myDice[i].getNum();
                    //임시 주사위 UI 변경
                    myDiceUI[i].transform.rotation = Quaternion.Euler(0, 0, myDice[i].getDir() * -90);
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = diceSprite[myDice[i].getNum() - 1];
                }
                else
                {
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                }
            }

            //적군 모든 주사위 던지기
            for (int i = 0; i < 4; i++)
            {
                if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0)
                {
                    enemyDice[i] = enemyCharacter[i].dice;
                    diceCoverAnimation[i+4].GetComponent<Animator>().Play("diceRoll", -1, 0f);
                    diceCoverAnimation[i+4].transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 4) * -90);
                    //Instantiate(diceRollEff, enemyDiceUI[i].transform.position, Quaternion.Euler(0, 0, Random.Range(0, 4) * -90)); //사용된 아이템에 대해 effect
                    SoundManager_Sfx.Instance.playSound(2);
                    yield return new WaitForSeconds(0.25f);
                    enemyDice[i].throwDice();
                    if(AdventureManager.Instance.getTutorial() == 11)
                    {
                        enemyDice[i].throwDice(5);
                    }

                    enemyDiceNum[i] = enemyDice[i].getNum();

                    enemyDiceUI[i].transform.rotation = Quaternion.Euler(0, 0, enemyDice[i].getDir() * -90);
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = diceSprite[enemyDice[i].getNum() - 1];
                }
                else
                {
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                }
            }
            if (myDiceState[0] != 0 || myDiceState[1] != 0 || myDiceState[2] != 0 || myDiceState[3] != 0 ||
                enemyDiceState[0] != 0 || enemyDiceState[1] != 0 || enemyDiceState[2] != 0 || enemyDiceState[3] != 0) {
                yield return new WaitForSeconds(0.2f);

                //주사위 상태 배치
                for (int i = 0; i < 4; i++)
                {
                    if (myDiceState[i] != 0) {
                        
                        SoundManager_Sfx.Instance.playSound(73);
                        myDiceNum[i] = myDiceState[i];
                        //임시 주사위 UI 변경
                        myDiceUI[i].transform.rotation = Quaternion.Euler(0, 0, myDice[i].getDir() * -90);
                        myDiceUI[i].GetComponent<SpriteRenderer>().sprite = diceSprite[myDiceNum[i] - 1];
                        changeDiceState(i, -999);
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                for (int i = 0; i < 4; i++)
                {
                    if (enemyDiceState[i] != 0)
                    {
                        SoundManager_Sfx.Instance.playSound(73);
                        enemyDiceNum[i] = enemyDiceState[i];
                        //임시 주사위 UI 변경
                        enemyDiceUI[i].transform.rotation = Quaternion.Euler(0, 0, enemyDice[i].getDir() * -90);
                        enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = diceSprite[enemyDiceNum[i] - 1];
                        changeDiceState(i + 4, -999);
                        yield return new WaitForSeconds(0.1f);
                    }
                }
            }


            if (AdventureManager.Instance.getTutorial() != 0 && AdventureManager.Instance.getTutorial() < 11)
            {
                witchHatButton.SetActive(false);
            }
            else if (bossPhase == 110 || bossPhase == 111 || bossPhase == 112)
            {
                witchHatButton.SetActive(false);
            }
            else
            {
                witchHatButton.SetActive(true);
            }
            //임시로 넣어둠. 이곳에 적군 스킬 자동배치 함수가 들어가야 한다!
            MakeEnemyAttackSet();
            updateEnemyDiceUI();

           

            diceThrowChk = true;
        }
    }

    //DiceThrow Phase End (phase 1- dice throw finish)//

    /// Witch Power Start (Phase 2- witch Power Select)///

    private int witchPowerState = 0;       //현재 보고 있는 마녀 능력의 index를 담는 변수

    private int witchPowerClickState = -1; //현재 마녀 능력 사용에 필요한 dice 수를 담는다 

    public bool witchPowerAble(int powerIdx)
    {
        if (AdventureManager.Instance.getAdminMode() != 0) {
            return true;
        }
        // 0 : reroll 자유 추가 필요
        if (powerIdx == 0) return true;
        if (powerIdx == 1) return true;
        if ((powerIdx == 2) && jsonDataManager.Instance.getChapterRead(0, 2) == 2) return true;
        if ((powerIdx == 3) && jsonDataManager.Instance.getChapterRead(1, 2) == 2) return true;
        if ((powerIdx == 4) && jsonDataManager.Instance.getChapterRead(2, 2) == 2) return true;
        if ((powerIdx == 5) && jsonDataManager.Instance.getChapterRead(3, 2) == 2) return true;
        if ((powerIdx == 6) && jsonDataManager.Instance.getChapterRead(4, 2) == 2) return true;
        return false;
    }
    //witch Power 선택 시작!
    public void witchPowerEffDestroy()
    {
        GameObject witchPowerDestroyObj = Instantiate(hitEff, witchPowerObj[0].transform.position, Quaternion.Euler(0, 0, 0));
        witchPowerDestroyObj.GetComponent<Animator>().Play("witchPowerDestroy", -1, 0f);
    }
    public void witchPowerPhase()
    {
        /*
        //첫 튜토리얼에서는 마녀의 능력을 사용하지 않는다. X
        
        if (AdventureManager.Instance.getTutorial() == 1 || AdventureManager.Instance.getTutorial() == 2) { curPhase = 3; }
        else
        {
        */

        for (int i=0;i<7;i++)
        {
            if (witchPowerAble(i)) //나중에 챕터별 unlock 추가 필요
            {
                witchPowerSelectButton[i].GetComponent<SpriteRenderer>().sprite =
                    Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerNum/spr_witchPowerSelectNum_" + i.ToString());
            }
            else
            {
                witchPowerSelectButton[i].GetComponent<SpriteRenderer>().sprite =
                    Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerNum/spr_witchPowerSelectNum_lock");
            }
        }
        
        backGroundObj[3].GetComponent<Animator>().Play("ChangeBattleToPower", -1, 0f);
        backGroundObj[4].GetComponent<Animator>().Play("ChangeBattleToPower", -1, 0f);

        for (int i=0;i<4;i++)
        {
            myDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            enemyDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
        }
        

            witchPowerObj[0].SetActive(true);
            witchPowerObj[1].SetActive(true);
            witchPowerObj[2].SetActive(true);
            witchPowerSelectObjEntity.SetActive(true);
            hoverInWitchPowerNum(1);
           witchPowerObj[0].GetComponent<Animator>().Play("Create", -1, 0f);
            //witchPowerObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPower_noUse");
            for (int i = 0; i < 3; i++) witchPowerObj[i].transform.position = new Vector3(witchPowerObj[i].transform.position.x, 30, witchPowerObj[i].transform.position.z);

            /*
            if (AdventureManager.Instance.getTutorial() == 3) //만약 튜토리얼 중인경우 7번 대화(마녀의 운명 마법 사용)
            {
                TalkManager.Instance.startTalk(8);
                yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
            }
            */
            witchPowerState = 1;
            witchPowerClickState = -1;

            witchPowerState_Change(0);
        //}
    }
    public int getCurWitchPower()
    {
        return witchPowerState;
    }
    public int getCurWitchPowerNeedJewel()
    {
        return needJewel[witchPowerState];
    }
    public void hoverInWitchPowerNum(int idx)
    {

        if (!witchPowerAble(idx)) //챕터상 아직 쓸 수 없는 경우 통과 
        {
            return;
        }

        for (int i=0;i<7;i++)
        {
            witchPowerSelectObjOutline[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        witchPowerSelectObjOutline[idx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerNum/spr_witchPowerSelectNum_outline");

        witchPowerClickState = 6;
        int witchPowerTemp = idx;
        int diceNum = 6;
        if (witchPowerTemp >= 0 && witchPowerTemp <= 3) diceNum = 1; // 능력이 reroll0, reroll, add, sub, 이어서 주사위 하나만 쓰는 경우
        if (witchPowerTemp == 4 || witchPowerTemp == 6) diceNum = 2; // 능력이 copy, swap, 여서 주사위 2개를 쓰는 경우
        if (witchPowerTemp == 5) diceNum = 1; //능력이 저장이라서 주사위 하나만 쓰는 경우.

        upDownManager.Instance.activeWitchPowerDice(-1, clickedDice[1]);
        upDownManager.Instance.activeWitchPowerDice(-1, clickedDice[0]);
        clickedDice[0] = -1;
        clickedDice[1] = -1; //이거 1차 선택한 주사위에 대해 없어지는것도 출력필요
       
        witchPowerClickState = diceNum;
        witchPowerState = idx;
        witchPowerObj[0].GetComponent<Animator>().Play(witchPowerTemp.ToString(), -1, 0f);

    }
    public void hoverOutWitchPowerNum()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void witchPowerLookUpdate(int idx)
    {
        if (idx < 0) backGroundObj[4].GetComponent<Animator>().Play("eyeMove 1", -1, 0f);
        else backGroundObj[4].GetComponent<Animator>().Play("look" + idx.ToString(), -1, 0f);
    }

    //마녀 파워 선택 (좌우)
    public void hoverInWitchPowerNextButton(int idx)
    {
        witchPowerObj[idx+1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutWitchPowerNextButton() {
        witchPowerObj[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        witchPowerObj[2].GetComponent<SpriteRenderer>().material.SetInt("_Radius",0);
    }
    public void witchPowerState_Change(int dir)
    {
        SoundManager_Sfx.Instance.playSound(0);

        //);
        witchPowerClickState = 6;
        int preState = witchPowerState;
        if (dir == 1)
        {
            do
            {
                witchPowerState++;
                if (witchPowerState > 6) witchPowerState = 0;
                hoverInWitchPowerNum(witchPowerState);
            } while (!witchPowerAble(witchPowerState));

        }
        else if(dir == -1)
        {
            do
            {
                witchPowerState--;
                if (witchPowerState < 0) witchPowerState = 6;
                hoverInWitchPowerNum(witchPowerState);
            } while (!witchPowerAble(witchPowerState));
        }
        if (preState != witchPowerState) {
            shakeObject(witchPowerObj[0]);
            if (dir == -1) shakeObject(witchPowerObj[1]);
            else if (dir == 1) shakeObject(witchPowerObj[2]);
        }
    }

    private int[] needJewel = {0, 1, 3, 3, 0, 0, 0};
    //주사위 고르기. 마녀 스킬 추가되면 여기서 작업할것

    public Sprite getDiceSprite(int opt, int idx)
    {
        if (opt == 0) {
            if (idx < 4) {
                return myDiceUI[idx].GetComponent<SpriteRenderer>().sprite; 
            }
            else
            {
                return enemyDiceUI[idx-4].GetComponent<SpriteRenderer>().sprite;
            }
        }
        if (opt == 1) {
            return diceUIChk[idx].GetComponent<SpriteRenderer>().sprite;
         }
        if (opt == 2) {
             return diceUIChain[idx].GetComponent<SpriteRenderer>().sprite;
        }

        return null;
    }
    public void select_witchPower_Dice(int idx) {

        if (getCharacter(idx) == null || getCharacter(idx).getCurState() != 0) {
            return;
        }
        if (idx<4 && AdventureManager.Instance.getTutorial() == 15)
        {
            fullUI.showFull(65);
            return;
        }
        if (witchPowerClickState == 2) { //다중 선택일 경우, 다음거 선택할수 있도록 설정.
            witchPowerClickState = 1;
            clickedDice[1] = idx;
            upDownManager.Instance.activeWitchPowerDice(-2, clickedDice[1]);
            return;
        }

        if (witchPowerClickState == 1 && clickedDice[1] != -1 && clickedDice[0] == clickedDice[1]) {//같은 거 선택 금지
            hoverInWitchPowerNum(witchPowerState); //같은거 선택 시 취소
            return;
        }


        if (AdventureManager.Instance.getTutorial() == 15) AdventureManager.Instance.setTutorial(16);
        clickedDice[0] = idx;
        int witchPowerTemp = witchPowerState;

        if (needJewel[witchPowerTemp] > AdventureManager.Instance.getAdventureJewel()) {
            //마녀 능력 값이 부족한 경우
            fullUI.showFull(70);
            return;
        }

        AdventureManager.Instance.addMoney(1, needJewel[witchPowerTemp] * -1);
        //backGroundObj[4].GetComponent<Animator>().Play("DiceUse");
        if (witchPowerTemp == 0) //reroll 스킬 사용시 
        {
            rerollDice(clickedDice[0]);
            SoundManager_Sfx.Instance.playSound(96);
            upDownManager.Instance.activeWitchPowerDice(0,clickedDice[0]);
        }
        if (witchPowerTemp == 1) //reroll 스킬 사용시 
        {
            rerollDice(clickedDice[0]);
            SoundManager_Sfx.Instance.playSound(2);
            upDownManager.Instance.activeWitchPowerDice(1, clickedDice[0]);
        }
        if (witchPowerTemp == 2) //add 스킬 사용시 
        {
            addDice(clickedDice[0], true);
            SoundManager_Sfx.Instance.playSound(20);
            upDownManager.Instance.activeWitchPowerDice(2, clickedDice[0]);
        }
        if (witchPowerTemp == 3) //sub 스킬 사용시 
        {
            addDice(clickedDice[0], false);
            SoundManager_Sfx.Instance.playSound(16);
            upDownManager.Instance.activeWitchPowerDice(3, clickedDice[0]);
        }

        if (witchPowerTemp == 4)  //copy 스킬 사용시
        {
            copyDice(clickedDice[1], clickedDice[0]);
            SoundManager_Sfx.Instance.playSound(72);
            upDownManager.Instance.activeWitchPowerDice(4, clickedDice[1]);
            upDownManager.Instance.activeWitchPowerDice(4, clickedDice[0]);
            clickedDice[0] = -1;
            clickedDice[1] = -1;
            witchPowerClickState = 2;
        }
        if (witchPowerTemp == 5)  //memory 스킬 사용시
        {
            memoryDice(clickedDice[0]);
            SoundManager_Sfx.Instance.playSound(93);
            upDownManager.Instance.activeWitchPowerDice(5, clickedDice[0]);
        }
        if (witchPowerTemp == 6)  //swap 스킬 사용시
        {
            swapDice(clickedDice[1], clickedDice[0]);
            SoundManager_Sfx.Instance.playSound(95);
            upDownManager.Instance.activeWitchPowerDice(6, clickedDice[1]);
            upDownManager.Instance.activeWitchPowerDice(6, clickedDice[0]);
            clickedDice[0] = -1;
            clickedDice[1] = -1;
            witchPowerClickState = 2;
        }

        /*
        //스킬 사용되었으니 변경 값에 대하여 이펙트 생성
        for (int i = 0; i < 2; i++)
        {
            if (clickedDice[i] >= 0 && clickedDice[i] <= 3)
            {
                Instantiate(diceRollEff, myDiceUI[clickedDice[i]].transform.position, Quaternion.Euler(0, 0, Random.Range(0, 4) * -90)); //사용된 아이템에 대해 effect
                SoundManager_Sfx.Instance.playSound(2);
            }
            if (clickedDice[i] >= 4 && clickedDice[i] <= 7)
            {
                Instantiate(diceRollEff, enemyDiceUI[clickedDice[i] - 4].transform.position, Quaternion.Euler(0, 0, Random.Range(0, 4) * -90)); //사용된 아이템에 대해 effect
                SoundManager_Sfx.Instance.playSound(2);
            }
        }
        */
        //yield return new WaitForSeconds(1f);

        GameObject witchPowerDestroyObj = Instantiate(hitEff, witchPowerObj[0].transform.position, Quaternion.Euler(0, 0, 0));
        witchPowerDestroyObj.GetComponent<Animator>().Play("witchPowerDestroy", -1, 0f);

        //바뀐 아군 주사위 스킬 배치 변경
        for (int clickIdx = 0; clickIdx < 2; clickIdx++)
        {
            if (clickedDice[clickIdx] != -1 && clickedDice[clickIdx] >= 0 && clickedDice[clickIdx] < 4)
            {
                int skillTemp = myDiceTake[clickedDice[clickIdx]];
                for (int i = 0; i < 4; i++) if (myDiceTake[i] == skillTemp) myDiceTake[i] = -999;
            }
        }

        MakeEnemyAttackSet();
       
        updateMyDiceUI();
        updateEnemyDiceUI();

        //setCurClickSkill(-1);

        clickedDice[0] = -1;
        clickedDice[1] = -1;
        upDownManager.Instance.updateBigDicePower();

        //ToolBarManager.Instance.toolBarOnOff(0);
        upDownManager.Instance.hoverInBigDicePowerButton(idx);
        //주사위 선택 종료시 버튼 이동
        //직관성을 위해 나눔

        //다음 페이즈로 넘어가는 부분


    }
    public void setCurClickSkill(int input) {
        if (input == -1 && AdventureManager.Instance.getTutorial() == 8)
        {
            if (BattleManager.Instance.getDiceTake(0) == -999 && BattleManager.Instance.getDiceTake(1) == -999 && BattleManager.Instance.getDiceTake(2) == -999 && BattleManager.Instance.getDiceTake(3) == -999)
            {
                fullUI.showFull(205);
                return;
            }
        }
        curClickSkill = input;
        upDownManager.Instance.clickSkill(curClickSkill);
    }
    private void memoryDice(int idx)
    {
        int num;
        if (idx < 4) num = myDiceNum[idx];
        else num = enemyDiceNum[idx - 4];
        changeDiceState(idx, num);
    }
   
    private void addDice(int idx, bool add)
    {
        int num;
        if (idx < 4)
        {
            if (myDice[idx] != null)
            {
                num = myDiceNum[idx];
                if (add) num++; else num--;
                if (num == 0) num = 6;
                if (num == 7) num = 1;
                myDiceNum[idx] = num;
                myDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, 0);
                myDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[num - 1];
            }
        }
        else
        {
            idx -= 4;
            if (enemyDice[idx] != null)
            {
                num = enemyDiceNum[idx];
                if (add) num++; else num--;
                if (num == 0) num = 6;
                if (num == 7) num = 1;
                enemyDiceNum[idx] = num;
                enemyDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, 0);
                enemyDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[num - 1];
            }
        }
        witchPowerClickState = -1;
    }
    private void copyDice(int idx, int idx2)
    {
        int num;
        if (idx < 4) num = myDiceNum[idx];
        else num = enemyDiceNum[idx - 4];

        if (idx2 < 4)
        {
            if (myDice[idx2] != null)
            {
                myDiceNum[idx2] = num;
                myDiceUI[idx2].transform.rotation = Quaternion.Euler(0, 0, 0);
                myDiceUI[idx2].GetComponent<SpriteRenderer>().sprite = diceSprite[num - 1];
            }
        }
        else
        {
            idx2 -= 4;
            if (enemyDice[idx2] != null)
            {
                enemyDiceNum[idx2] = num;
                enemyDiceUI[idx2].transform.rotation = Quaternion.Euler(0, 0, 0);
                enemyDiceUI[idx2].GetComponent<SpriteRenderer>().sprite = diceSprite[num - 1];
            }
        }

        witchPowerClickState = -1;
    }
    private void swapDice(int idx, int idx2)
    {
        int num, num2;
        if (idx < 4) num = myDiceNum[idx];
        else num = enemyDiceNum[idx - 4];

        if (idx2 < 4) num2 = myDiceNum[idx2];
        else num2 = enemyDiceNum[idx2 - 4];
        
        if (idx < 4)
        {
            if (myDice[idx] != null)
            {
                myDiceNum[idx] = num2;
                myDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, 0);
                myDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[num2 - 1];
            }
        }
        else
        {
            idx -= 4;
            if (enemyDice[idx] != null)
            {
                enemyDiceNum[idx] = num2;
                enemyDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, 0);
                enemyDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[num2 - 1];
            }
        }

        if (idx2 < 4)
        {
            if (myDice[idx2] != null)
            {
                myDiceNum[idx2] = num;
                myDiceUI[idx2].transform.rotation = Quaternion.Euler(0, 0, 0);
                myDiceUI[idx2].GetComponent<SpriteRenderer>().sprite = diceSprite[num - 1];
            }
        }
        else
        {
            idx2 -= 4;
            if (enemyDice[idx2] != null)
            {
                enemyDiceNum[idx2] = num;
                enemyDiceUI[idx2].transform.rotation = Quaternion.Euler(0, 0, 0);
                enemyDiceUI[idx2].GetComponent<SpriteRenderer>().sprite = diceSprite[num - 1];
            }
        }

        witchPowerClickState = -1;
    }

    private void rerollDice(int idx)
    {
        if (idx < 4)
        {
            if (myCharacter[idx] != null && myCharacter[idx].getCurState() == 0)
            {
                myDice[idx] = myCharacter[idx].dice;
                myDiceNum[idx] = myCharacter[idx].dice.throwDiceExcept();
                
                myDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, myDice[idx].dir * -90);
                myDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[myDice[idx].getNum() - 1];
            }
        }
        else
        {
            idx -= 4;
            if (enemyCharacter[idx] != null && enemyCharacter[idx].getCurState() == 0)
            {
                enemyDice[idx] = enemyCharacter[idx].dice;
                enemyDiceNum[idx] = enemyCharacter[idx].dice.throwDiceExcept();
                enemyDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, enemyDice[idx].dir * -90);
                enemyDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[enemyDice[idx].getNum() - 1];
            }
        }
        witchPowerClickState = -1;
    }


    //turn Dice는 직관성 문제로 인해 제거됨.
    public void turnDice(int input)
    {
        int idx = input / 10;
        int dir = input % 10;
        if (idx < 4)
        {
            if (myDice[idx] != null)
            {
                myDice[idx].turnDice(dir);
                myDiceNum[idx] = myDice[idx].getNum();
                myDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, myDice[idx].dir * -90);
                myDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[myDice[idx].getNum() - 1];
                SoundManager_Sfx.Instance.playSound(2);
            }
        }
        else
        {
            idx -= 4;
            if (enemyDice[idx] != null)
            {
                enemyDice[idx].turnDice(dir);
                enemyDiceNum[idx] = enemyDice[idx].getNum();
                enemyDiceUI[idx].transform.rotation = Quaternion.Euler(0, 0, enemyDice[idx].dir * -90);
                enemyDiceUI[idx].GetComponent<SpriteRenderer>().sprite = diceSprite[enemyDice[idx].getNum() - 1];
                SoundManager_Sfx.Instance.playSound(2);
            }
        }
        witchPowerClickState = -1;
    }

    //마녀 좌우 선택 UI 천천히 제거
    public void deleteWitchPowerUI()
    {
        for (int i = 0; i < 4; i++)
        {
            myDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            enemyDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        }
        backGroundObj[3].GetComponent<Animator>().Play("ChangePowerToBattle", -1, 0f);
        backGroundObj[4].GetComponent<Animator>().Play("ChangePowerToBattle", -1, 0f);
        for (int i = 1; i < 3; i++) witchPowerObj[i].transform.position = new Vector3(witchPowerObj[i].transform.position.x, 300, witchPowerObj[i].transform.position.z);

            witchPowerObj[0].SetActive(false);
            witchPowerObj[1].SetActive(false);
            witchPowerObj[2].SetActive(false);
        witchPowerSelectObjEntity.SetActive(false);
    }
    //마녀 좌우 선택 UI 천천히 생성

    /// Witch Power End (Phase 2- witch Power Select)///



    // Character Skill Select Start (Phase 3 - Character Skill Select)///

    private int curClickSkill = -1; //마지막으로 클릭한 스킬 정보를 저장한다. 저장형식은 characterIdx * 10 + skillIdx의 형태를 띈다. 선택된게 없으면 -1을 갖는다.

    private IEnumerator skillSelectPhase()
    {
        if (!tutorialBattleStartButtonCheck)
        {
            upDownManager.Instance.activeBattleStart(true);
        }
        else
        {
            upDownManager.Instance.activeBattleStart(false);
        }
        setCurClickSkill(-1);
        deleteSkillCommand();

        //정면 보는 마녀


        updateMoveUI(0);
        /*
        StartCoroutine(MoveUI(diceFullUI, 60.0f));
        StartCoroutine(MoveUI(backGroundObj[0], 0.0f)); // 78f : skillSelect  62f: battle
        StartCoroutine(MoveUI(backGroundObj[1], -300f));
        StartCoroutine(MoveUI(backGroundObj[3], 140f, 0.5f)); //59f

        StartCoroutine(MoveUI(characterUI, 0.0f)); //
        StartCoroutine(MoveUI(skillSelectUI[8], -50.0f)); //
        */

        for (int i = 0; i < 4; i++)
        {
            hoverRotateAble(myDiceUI[i], 0, false);
            hoverRotateAble(myDiceUI[i], 1, false);

            if (enemyDiceTake[i] != -999) hoverRotateAble(enemyDiceUI[i], 1, true);
            else hoverRotateAble(enemyDiceUI[i], 1, false);

        }
        if (AdventureManager.Instance.getTutorial() == 9)
        {
            TalkManager.Instance.startTalk(35);
            yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
            AdventureManager.Instance.setTutorial(10);
        }
        else if (AdventureManager.Instance.getTutorial() == 7)
        {//만약 튜토리얼 중인경우 5번 대화(당황하는 남주인공)
            //TalkManager.Instance.startTalk(39);
            //yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
            TalkManager.Instance.setTutorialArrow(9);
            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 8);
            TalkManager.Instance.resetTutorialArrow();
            
            TalkManager.Instance.startTalk(40);
            yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
            TalkManager.Instance.setTutorialArrow(10);
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(204);
            
            yield return new WaitUntil(() => myDiceTake[0] >= 0 || myDiceTake[1] >= 0 || myDiceTake[2] >= 0 || myDiceTake[3] >= 0);
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.setTutorialArrow(999);
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(64);
            

            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 9);
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.setDescClickLock(false);
            TalkManager.Instance.setDescIdx(-1);
            
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.startTalk(41);
            yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
            TalkManager.Instance.setTutorialArrow(11);
            upDownManager.Instance.activeBattleStart(true);
        }
        
        if (AdventureManager.Instance.getTutorial() == 11)
        {//주사위 변경, 운명 마법 사용 관련
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(59);
            itemManager.Instance.getItemResult(1, 9);
            TalkManager.Instance.setTutorialArrow(13);
            //TalkManager.Instance.startTalk(43);
            //yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());


            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 12);
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.setTutorialArrow(20);
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(60); //주사위 사용 지점
            //TalkManager.Instance.startTalk(44);
            //yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());

            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 13);
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.setTutorialArrow(999);
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(61);

            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 14);
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(62);
            TalkManager.Instance.setTutorialArrow(14);
            //TalkManager.Instance.startTalk(45);
            //yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());

            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 15);
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(63);
            TalkManager.Instance.setTutorialArrow(15);
            //TalkManager.Instance.startTalk(46);
            //yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());

            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 16);
            TalkManager.Instance.resetTutorialArrow();
            TalkManager.Instance.setTutorialArrow(999);
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(64);

            yield return new WaitUntil(() => AdventureManager.Instance.getTutorial() == 17);
            TalkManager.Instance.resetTutorialArrow();
            upDownManager.Instance.activeBattleStart(true);
            TalkManager.Instance.setDescClickLock(false);
            TalkManager.Instance.setDescIdx(-1);
        }
        /*
        if (AdventureManager.Instance.getTutorial() == 1)
        {
            TalkManager.Instance.startTalk(6);
            yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());

        } //튜토리얼에서 주사위 굴리기를 알려주기 위한 대화
        */
        yield return new WaitUntil(() => currentMoveUI == 0 && currentLightUI == 0); //
    }



    //스킬 선택 중 버튼 클릭에 대한 코드
    public void click_characterSkill_Button(int input)
    {
        
        if (AdventureManager.Instance.getTutorial() == 7) {
            if (BattleManager.Instance.getCharacter(input / 10) == null || BattleManager.Instance.getCharacter(input / 10).getCurState() != 0 ) {
                return;
            }
            if ( BattleManager.Instance.getCharacter(input / 10).getDestiny().getDestinyIdx() != 0 || input % 2 == 0 )
            {
                fullUI.showFull(65);
                return;
            }
        }
        if (curPhase == 3 && currentLightUI == 0 && currentMoveUI == 0)
        {
            upDownManager.Instance.clickUpperItemTypeInit(false);

            int characterIdx = input / 10;
            int skillIdx = input % 10;
            for (int i = 0; i < 4; i++) {
                hoverRotateAble(myDiceUI[i], 1, false);
            }
            if (myCharacter[characterIdx] != null && myCharacter[characterIdx].getCurState() == 0)
            {
                if (AdventureManager.Instance.getTutorial() == 7) {
                    AdventureManager.Instance.setTutorial(8);
                }
                for (int diceIdx = 0; diceIdx < 4; diceIdx++)
                {
                    int tempAttackMakeResult = MakeMyAttackSet(true, input / 10, input % 10, diceIdx);
                    if (tempAttackMakeResult == 1)
                    {
                        //스킬 배치 가능한 곳이 흔들림.
                        hoverRotateAble(myDiceUI[diceIdx], 1, true);
                        shakeObject(myDiceUI[diceIdx]);
                        upDownManager.Instance.underSkillClickAble(diceIdx, 1);
                    }
                    else if (tempAttackMakeResult == 2)
                    {
                        upDownManager.Instance.underSkillClickAble(diceIdx, 2);
                    }
                    else if(myCharacter[diceIdx] != null && myCharacter[diceIdx].getCurState() == 0)
                    {
                        upDownManager.Instance.underSkillClickAble(diceIdx, 0);
                    }
                    else
                    {
                        upDownManager.Instance.underSkillClickAble(diceIdx, -1);
                    }
                }
                
                setCurClickSkill(input);
                makeSkillCommand(characterIdx, skillIdx);
                SoundManager_Sfx.Instance.playSound(0);
            }
            

            for (int i = 0; i < 4; i++) //이미 스킬이 있는 경우는 해제할 수 있어야 하므로
            {
                if (myDiceTake[i] != -999)
                {
                    hoverRotateAble(myDiceUI[i], 1, true);
                }
            }
        }
    }

    //조건과 주사위 일치 여부 확인
    private bool condition_diceSkillCheck(int condition, int diceVal) {
        if (condition == 0) return false; //사용하지 않는 값이 들어온 오류
        if (condition >= 1 && condition <= 6) return diceVal == condition;
        if (condition == 7) return diceVal % 2 == 1;
        if (condition == 8) return diceVal % 2 == 0;
        if (condition == 9) return true;

        if (condition > 10 && condition <= 16) {
            return (diceVal <= condition % 10);
        }

        if (condition > 20 && condition <= 26)
        {
            return (diceVal >= condition % 10);
        }
        return false;
    }
    public int getCurClickSkill()
    {
        return curClickSkill;
    }
    public int getCurClickNeedDiceNum()
    {
        if (curClickSkill < 0) return 1;
        else
        {
            return getCharacter(curClickSkill / 10).skillUse(curClickSkill % 10).getNeedDiceNum();
        }
        return 1;
    }
    //스킬 선택 중 주사위 클릭에 대한 코드
    private void click_characterSkill_Dice(int diceIdx)
    {
        if (curPhase == 3 && (myCharacter[diceIdx] == null || myCharacter[diceIdx].getCurState() != 0))
        {
            //setCurClickSkill(-1);
            return;
        }
        if (curPhase == 3 && myCharacter[diceIdx] != null && myCharacter[diceIdx].getCurState() == 0 && currentLightUI == 0 && currentMoveUI == 0)
        {

            if (myDiceTake[diceIdx] != -999)
            {
                int deleteSkill = myDiceTake[diceIdx];
                for (int i = 0; i < 4; i++)
                {   //해당 스킬에 대한 모든 주사위 해제
                    if (myDiceTake[i] == deleteSkill)
                    {
                        myDiceChange(i, 0, -999);
                        //현재 클릭한 스킬이 있고 ,만약 삭제했음에도 현재 스킬을 받아드릴수 있는 경우. 얘도 마우스 겹쳤을때 확대 가능하도록
                        if (curClickSkill != -1 && MakeMyAttackSet(true, curClickSkill / 10, curClickSkill % 10, i) == 1)
                        {
                            hoverRotateAble(myDiceUI[diceIdx], 1, true);
                        }
                    }
                }

                updateMyDiceUI();
                //해당 스킬에 대한 버튼 해제
                mySkillUsed[(deleteSkill / 10), (deleteSkill % 10)] = false;

                //종료 후에 스킬을 가지고 있는 곳들은 댓을때 확대가 가능하도록.
                for (int i = 0; i < 4; i++)
                {
                    if (myDiceTake[i] != -999) hoverRotateAble(myDiceUI[i], 1, true);
                }

            }
            else if (curClickSkill != -1) //스킬 선택을 했으며 해당 주사위가 비어있는 경우.
            {
                int characterIdx = curClickSkill / 10;
                int skillIdx = curClickSkill % 10;

                Skill useSkill = myCharacter[characterIdx].skillUse(skillIdx);
                int needDiceNum = useSkill.getNeedDiceNum();
                //가능한지 확인
                if (MakeMyAttackSet(true, characterIdx, skillIdx, diceIdx) == 1)
                {   //가능한 경우 중복 스킬 제거, 배치, 주사위의 ui 업데이트

                    for (int i = 0; i < 4; i++)
                    {
                        if (myDiceTake[i] == curClickSkill)
                        {
                            shakeObject(myDiceUI[i]);
                            diceUIChk[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                            setLineConnect(i, -1);
                            if (i < 3) diceUIChain[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");//연결 체인도 제거
                                                                                                                                                               //myDiceTake[i] = -999;
                            myDiceChange(i, 0, -999);
                        }
                    }
                    MakeMyAttackSet(false, characterIdx, skillIdx, diceIdx);
                    updateMyDiceUI();
                    mySkillUsed[characterIdx, skillIdx] = true;
                }
                else //불가능한 경우
                {
                    makeSkillCommand(characterIdx, skillIdx);
                    Debug.Log("It can't! - wrong Dice Problem");
                }
                //setCurClickSkill(-1);
                for (int i = 0; i < 4; i++)
                {
                    if (myDiceTake[i] != -999) hoverRotateAble(myDiceUI[i], 1, true);
                    else hoverRotateAble(myDiceUI[i], 1, false);
                }
            }
            //주사위에 할당된 스킬도 클릭된 스킬도 없다면 아무것도 하지 않는다.

            upDownManager.Instance.updateBigDiceSkill();

            //skill use able update
            if (curClickSkill != -1) {
                int characterIdxTemp = curClickSkill / 10;
                int skillIdxTemp = curClickSkill % 10;
                for (int idx = 0; idx < 4; idx++)
                {
                    if (myCharacter[idx] != null && myCharacter[idx].getCurState() == 0)
                    {
                        int tempAttackMakeResult = MakeMyAttackSet(true, characterIdxTemp, skillIdxTemp, idx);
                        upDownManager.Instance.underSkillClickAble(idx, tempAttackMakeResult);
                    }
                    else
                    {
                        upDownManager.Instance.underSkillClickAble(idx, -1);
                    }
                }
            }
            upDownManager.Instance.hoverOutBigDiceSkill(diceIdx);
            upDownManager.Instance.hoverInBigDiceSkill(diceIdx);
        }
    }

    private void click_enemySkill_Dice(int diceIdx)
    {
        diceIdx -= 4;
        if (curPhase == 3 && enemyCharacter[diceIdx] != null && enemyCharacter[diceIdx].getCurState() == 0 && currentLightUI == 0 && currentMoveUI == 0)
        {
            if (enemyDiceTake[diceIdx] != -999) //해당 주사위가 비어있지 않은 경우
            {
                if (curClickSkill != -1) { //현재 선택한 스킬이 있는 경우
                    int characterIdx = curClickSkill / 10;
                    int skillIdx = curClickSkill % 10;
                    makeSkillCommand(characterIdx, skillIdx);
                    setCurClickSkill(-1);
                    for (int i = 0; i < 4; i++) //이미 스킬이 있는 경우는 해제할 수 있어야 하므로
                    {
                        if (myDiceTake[i] != -999)
                        {
                            hoverRotateAble(myDiceUI[i], 1, true);
                        }
                        else hoverRotateAble(myDiceUI[i], 1, false);
                    }

                }

                shakeObject(enemyDiceUI[diceIdx]);
                int enemyCharacterIdx = enemyDiceTake[diceIdx] / 10;
                int enemySkillIdx = enemyDiceTake[diceIdx] % 10;
                makeSkillCommand(enemyCharacterIdx + 4, enemySkillIdx);
                //Skill useSkill = enemyCharacter[enemyCharacterIdx].skillUse(enemySkillIdx);
                //int needDiceNum = useSkill.getNeedDiceNum();
            }
            //주사위에 할당된 스킬도 클릭된 스킬도 없다면 아무것도 하지 않는다.
        }
    }
    //스킬이 눌려서 해당 skill에 대한 내용을 출력해야하는 경우
    public Skill getSkillTake(int idx) {
        
        Skill thisSkill = null;
        int characterIdx = 0;
        int skillIdx = 0;
        if (idx < 4) {
            characterIdx = myDiceTake[idx] / 10;
            skillIdx = myDiceTake[idx] % 10;
            thisSkill = myCharacter[characterIdx].skillUse(skillIdx);
        
        }
        else if (idx < 8)
        {
            characterIdx = enemyDiceTake[idx-4] / 10;
            skillIdx = enemyDiceTake[idx-4] % 10;
            thisSkill = enemyCharacter[characterIdx].skillUse(skillIdx);
        }
        return thisSkill;
    }
    public void makeSkillCommand(int characterIdx, int skillIdx)
    {
        Skill thisSkill = null;
        if (characterIdx >= 0 && characterIdx < 4) { thisSkill = myCharacter[characterIdx].skillUse(skillIdx); }
        else if (characterIdx >= 4 && characterIdx < 8) { thisSkill = enemyCharacter[characterIdx - 4].skillUse(skillIdx); }

        ToolBarManager.Instance.toolbar2Update(thisSkill);
        upDownManager.Instance.skillDescUpdate(thisSkill);
        
        /*
        else
        {
            upDownManager.Instance.skillDescUpdate("noImage", thisSkill.getNeedDice(0), thisSkill.getNeedDice(1),
            thisSkill.getNeedDice(2), thisSkill.getNeedDice(3), thisSkill.getSkillName(), thisSkill.getCommand());
        }
        */
    }
    void deleteSkillCommand()
    {
        upDownManager.Instance.skillDescUpdate("none", 0, 0, 0, 0, "", "");
    }

    //phase넘어가기
    public void moveToBattlePhase()
    {
        if (AdventureManager.Instance.getTutorial() == 7 ||
            AdventureManager.Instance.getTutorial() == 8) {
            fullUI.showFull(58);
            return;
        }
        if (curPhase == 3 && currentLightUI == 0 && currentMoveUI == 0)
        {
            curPhase = 4;

        }
    }

    private IEnumerator readyBattlePhase()
    {
        if (curPhase == 4 && currentLightUI == 0 && currentMoveUI == 0)
        {
            upDownManager.Instance.clickItemTypeButton(3);
            upDownManager.Instance.setItemTypeButtonLock(true);
            witchHatButton.SetActive(false);
            battleBagBtn.GetComponent<CircleCollider2D>().enabled = false;
            for (int i = 0; i < 4; i++)
            {
                //이전에 달려있던 돌아가는 거 다 막아버리기
                hoverRotateAble(myDiceUI[i], 0, false);
                hoverRotateAble(myDiceUI[i], 1, false);

                hoverRotateAble(enemyDiceUI[i], 0, false);
                hoverRotateAble(enemyDiceUI[i], 1, false);
            }


            //curPhase = -999;

            //updateMoveUI(3);



            //다음 페이즈로 넘어가는 부분
            yield return new WaitUntil(() => currentMoveUI == 0 && currentLightUI == 0); //

            //스킬 이미지를 각 주사위에 배치
            int curDiceNum = 0;
            for (int i = 0; i < 4; i++)  //아군 주사위 배치
            {
                if (myDice[i] == null || getCharacter(i) == null || getCharacter(i).getCurState() != 0) continue;
                myDiceUI[i].transform.rotation = Quaternion.Euler(0, 0, 0);
                curDiceNum = myDiceTake[i];
                if (curDiceNum == -999)
                {
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                }
                else
                {
                    myFireObj[curDiceNum / 10, curDiceNum % 10].Play(true);
                    shakeObject(myDiceUI[i]);
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = myCharacter[curDiceNum / 10].skillUse(curDiceNum % 10).getSprite(2);
                    yield return new WaitForSeconds(0.2f);
                }

            }
            for (int i = 0; i < 4; i++) //적군 주사위 배치
            {
                if (enemyDice[i] == null || getCharacter(i+4) == null || getCharacter(i+4).getCurState() != 0) continue;
                enemyDiceUI[i].transform.rotation = Quaternion.Euler(0, 0, 0);
                curDiceNum = enemyDiceTake[i];
                if (curDiceNum == -999)
                {
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                }
                else
                {
                    enemyFireObj[curDiceNum / 10, curDiceNum % 10].Play(true);
                    shakeObject(enemyDiceUI[i]);
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = enemyCharacter[curDiceNum / 10].skillUse(curDiceNum % 10).getSprite(2);
                    yield return new WaitForSeconds(0.2f);
                }
            }
            yield return new WaitForSeconds(0.3f);

            upDownManager.Instance.clickCharacterButton(-1);
            curPhase = 5;
        }
    }



    // Character Skill Select End (Phase 3 - Character Skill Select)//////


    // Character Battle Start (Phase 5 - true battle phase)//////
    private int clickDice_battlePhase = -999;

    private int[] clickCharacter = new int[8];         //클릭된 캐릭터 종류
    //private bool endClickEnemy;
    private bool[] characterClickAble = new bool[8]; //스킬 타겟 설정시 클릭이 가능한지
    private int characterTargetIdx = -999;                           //지금까지 스킬 타겟팅을 위해 클릭한 character의 수

    public void drawDiceSkillForTarget(int opt)
    {
        if(opt == 0) //diceNum
        {
            for (int i = 0; i < 4; i++)
            {
                shakeObject(myDiceUI[i]);
                shakeObject(enemyDiceUI[i]);

                if (myCharacter[i] == null || myCharacter[i].getCurState() != 0) myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                else if (myDiceNum[i] >= 1 && myDiceNum[i] <= 6) myDiceUI[i].GetComponent<SpriteRenderer>().sprite = diceSprite[myDiceNum[i] - 1];
                else myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");

                if (enemyCharacter[i] == null || enemyCharacter[i].getCurState() != 0) enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                else if (enemyDiceNum[i] >= 1 && enemyDiceNum[i] <= 6) enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = diceSprite[enemyDiceNum[i] - 1];
                else enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
        }
        if(opt == 1) //skill image
        {
            for (int i = 0; i < 4; i++)
            {
                shakeObject(myDiceUI[i]);
                shakeObject(enemyDiceUI[i]);

                if (myCharacter[i] == null || myCharacter[i].getCurState() != 0) myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                else if (myDiceTake[i] < 0) myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                else
                {
                    int curDiceNum = myDiceTake[i];
                    //string skillNameTake = myCharacter[curDiceNum / 10].skillUse(curDiceNum % 10).getSkillName();
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = myCharacter[curDiceNum / 10].skillUse(curDiceNum % 10).getSprite(2);
                        //Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + skillNameTake);
                }

                if (enemyCharacter[i] == null || enemyCharacter[i].getCurState() != 0) enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                else if (enemyDiceTake[i] < 0) enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                else
                {
                    int curDiceNum = enemyDiceTake[i];
                   // string skillNameTake = enemyCharacter[curDiceNum / 10].skillUse(curDiceNum % 10).getSkillName();
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = enemyCharacter[curDiceNum / 10].skillUse(curDiceNum % 10).getSprite(2);
                        //Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + skillNameTake);
                }
            }
        }
    }
    
    public void hoverInTarget(int idx)
    {
        
        for (int i=0;i<4;i++){
            if (battleTargetUI[i].activeSelf)
            {
                if (i != idx)
                {
                    if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
                    {
                        myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
                    }
                    else
                    {
                        myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                    }
                    battleTargetUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 1.0f);
                }
                else
                {
                    myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                    battleTargetUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.3f);
                }
                if (i == idx)
                {
                    targetHoverChk = false;
                    setBattleFontSize(preDamageArr[i], 0);
                }
            }
            if (battleTargetUI[i + 4].activeSelf)
            {
                if (i + 4 != idx)
                {
                    if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0)
                    {
                        enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
                    }
                    else
                    {
                        enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                    }
                    battleTargetUI[i + 4].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 1.0f);
                }
                else
                {
                    enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                    battleTargetUI[i + 4].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.3f);
                }

                if (i+4 == idx )
                {
                    targetHoverChk = false;
                    setBattleFontSize(preDamageArr[i+4], 0);
                }
            }
        }

        int usedDiceIdx = -1;
        for (int i = 0; i < 4; i++)
        {
            if (myDiceTake[i] == battlePhaseCurSkill)
            {
                usedDiceIdx = i;
                break;
            }
        }

        int[] tempArr = itemManager.Instance.passiveItemActiveByHover(battlePhaseCurSkill / 10, battlePhaseCurSkill % 10, usedDiceIdx, 1, idx);
        upDownManager.Instance.printHoverPassive(tempArr, 1);
        if (curSkill != null) ToolBarManager.Instance.setToolBar(curSkill);
        drawDiceSkillForTarget(0);
    }
    public void hoverOutTarget(int idx)
    {
        
        for (int i = 0; i < 4; i++)
        {
            if (battleTargetUI[i].activeSelf)
            {
                myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                battleTargetUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            }
            if (battleTargetUI[i + 4].activeSelf)
            {
                enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                battleTargetUI[i+4].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            }
        }
        if (passiveBeforeCo != null)
        {
            targetHoverChk = true;
        }
        setBattleFontSize(passiveCoroutineDamage, 0);
        upDownManager.Instance.hoverOutTarget();
        ToolBarManager.Instance.toolBarOnOff(0);
        setTransBySkillUser(curSkillMyUseCharacter);
        drawDiceSkillForTarget(1);
    }
    public void targetOn(int idx)
    {
        battleTargetUI[idx].SetActive(true);
        battleTargetUI[idx].GetComponent<Animator>().Play("Create", -1, 0f);
        battleTargetUI[idx].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        characterClickAble[idx] = true;

    }
    public void targetOff(int idx)
    {
        battleTargetUI[idx].SetActive(false);
        characterClickAble[idx] = false;
    }

    private IEnumerator clickEnemy_Coroutine(int clickEnemyNum, int clickAbleTeam) //clickAbleTeam은 0 : 아군 대상 / 1: 적군대상 / 2 : 전체 대상을 의미한다.
    { //캐릭터 클릭을 위한 코루틴(입력된 갯수만큼 반복될 예정)
        characterTargetIdx = 0;   //character인덱스 초기화

        for (int i = 0; i < clickCharacter.Length; i++) { //모든 클릭된 캐릭터 초기화
            clickCharacter[i] = -999;
        }
        if (clickEnemyNum > 0) // chihuahua test
        {
            //지금 고민중인거는 죽은 캐릭터 위치 클릭가능하게 하나? -> 일단 null일때 조건문 없애놈 -> 근데 아닌거 같아서 걍 null일때 안생기게 해둠
            if (clickAbleTeam != 2)
            {//아군 선택만 가능한 경우
                for (int i = 0; i < 4; i++)
                {
                    if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
                    {
                        targetOn(i);
                    }
                }
            }
            if(clickAbleTeam != 1)
            {//적군 선택만 가능한 경우
                for (int i = 4; i < 8; i++)
                {
                    if (enemyCharacter[i-4] != null && enemyCharacter[i-4].getCurState() == 0)
                    {
                        targetOn(i);
                    }
                }
            }

            while (characterTargetIdx < clickEnemyNum) //클릭된 캐릭터 값을 선택수만큼 배열에 저장
            {
                yield return new WaitUntil(() => clickCharacter[characterTargetIdx] != -999);
                characterTargetIdx++;
            }

            //클릭하지 못하게 바꾸기
            for (int i = 0; i < 8; i++)
            {
                targetOff(i);
            }
        }

        //해제해버리면 밖에서 못쓰니 밖에서 해제해줘야합니다!
    }



    public void click_battle_character(int characterIdxInput)
    {   //캐릭터를 누르면 해당 캐릭터 클릭이 비활성화되고
        if (curPhase == 5 && characterTargetIdx != -999 && characterClickAble[characterIdxInput] && !KillAnimationManager.Instance.getKillAnimationPlay())
        {
            clickCharacter[this.characterTargetIdx] = characterIdxInput; //누른 캐릭터 저장
            targetOff(characterIdxInput);
            ToolBarManager.Instance.toolBarOnOff(0);
        }
    }
    //적군의 clickArray를 자동으로 만들어준다. (아직 테스트 안해봄)
    private void makeEnemyClick(int clickEnemyNum, int clickAbleTeam)
    {
        for (int i = 0; i < clickCharacter.Length; i++)
        { //모든 클릭된 캐릭터 초기화
            clickCharacter[i] = -999;
        }
        //지금 고민중인거는 죽은 캐릭터 위치 클릭가능하게 하나? -> 일단 null일때 조건문 없애놈


        if (clickAbleTeam == 1)
        {//아군에 대한 스킬인 경우
            for (int i = 4; i < 8; i++)
            {
                if (enemyCharacter[i - 4] != null && enemyCharacter[i - 4].getCurState() == 0) {
                    characterClickAble[i] = true;
                }
            }
            for (int i = 0; i < clickEnemyNum; i++)
            {
                int temp = enemy_target_auto_random(1);
                clickCharacter[i] = temp;
                characterClickAble[temp] = false;
            }
        }
        else if (clickAbleTeam == 2)
        {//적군 선택만 가능한 경우
            for (int i = 0; i < 4; i++)
            {
                if (myCharacter[i] != null && myCharacter[i].getCurState() == 0) {
                    characterClickAble[i] = true;
                }
            }
            for (int i = 0; i < clickEnemyNum; i++) {
                int temp = enemy_target_auto(1);
                clickCharacter[i] = temp;
                characterClickAble[temp] = false;
            }

        }
        else if (clickAbleTeam == 0)
        {//전체 대상인 경우
            for (int i = 0; i < 4; i++)
            {
                if (myCharacter[i] != null && myCharacter[i].getCurState() == 0) {
                    characterClickAble[i] = true;
                }
            }
            for (int i = 4; i < 8; i++)
            {
                if (enemyCharacter[i - 4] != null && enemyCharacter[i - 4].getCurState() == 0)
                {
                    characterClickAble[i] = true;
                }
            }
            for (int i = 0; i < clickEnemyNum; i++)
            {
                int temp = enemy_target_auto_random(0);
                clickCharacter[i] = temp;
                characterClickAble[temp] = false;
            }
        }


        //클릭하지 못하게 바꾸기
        for (int i = 0; i < 8; i++)
        {
            characterClickAble[i] = false;
        }

    }
    public int enemy_target_auto_random(int targetTeam)
    {
        //전체에 대해 가해지는 스킬인 경우
        if (targetTeam == 0)
        {
            int characterNum = 0;
            int targetNum = 0;
            for (int i = 0; i < 8; i++)
            {
                if (characterClickAble[i]) characterNum++;
            }
            targetNum = Random.Range(0, characterNum);

            for (int i = 0; i < 8; i++)
            {
                if (characterClickAble[i])
                {
                    targetNum--;
                    if (targetNum < 0) return i;
                }
            }
            return 0;
        }
        if (targetTeam == 1) // 아군에 대해 가해지는 스킬인 경우
        {
            int characterNum = 0;
            int targetNum = 0;
            for (int i = 4; i < 8; i++)
            {
                if (characterClickAble[i]) characterNum++;
            }
            targetNum = Random.Range(0, characterNum);

            for (int i = 4; i < 8; i++)
            {
                if (characterClickAble[i])
                {
                    targetNum--;
                    if (targetNum < 0) return i;
                }
            }
            return 0;
        }
        return 0;
    }
    public int enemy_target_auto(int inputTargetNum)
    {
        //대상이 한명일 경우
        if (inputTargetNum == 1)
        {
            //대상이 적군일 경우 거리 기반으로 가장 앞에 있는 적이 잘 맞도록 만들어 낸다.
            int characterNum = 0;
            int targetNum = 0;
            for (int i = 0; i < 4; i++)
            {
                if (characterClickAble[i]) characterNum++;
            }
            if (characterNum == 1) targetNum = 0;
            if (characterNum == 2) targetNum = Random.Range(0, 3);
            if (characterNum == 3) targetNum = Random.Range(0, 6);
            if (characterNum == 4) targetNum = Random.Range(0, 10);

            if (targetNum > 5) targetNum = 3;
            else if (targetNum > 2) targetNum = 2;
            else if (targetNum > 0) targetNum = 1;

            for (int i = 0; i < 4; i++)
            {
                if (characterClickAble[i])
                {
                    targetNum--;
                    if (targetNum < 0) return i;
                }
            }
            return 0;
        }
        return 0;
    }

    //미완 : 공격 연동 & 스킬 데미지 & 적군 공격 등의 연동이 되어있지 않다. 
    //아군&적군은 죽으면 운명 끊기는 거 꼭 확인할것!

    //공격packet 생성 함수 호출 시 만드는 사용 주사위 배열
    int[] makeDiceArrToMakePacket = new int[4];
    //공격 packet 생성 시 받아오는 변수
    List<TakeSkillPacket> takeSkillPacketArr = new List<TakeSkillPacket>();
    List<TakeSkillPacket> takeSkillPacketArr2 = new List<TakeSkillPacket>(); //for pre damage cal
    bool targetHoverChk = false;
    SendSkillPacket sendSkillPacketTemp2;
    //공격 packet 생성 함수 호출시 사용되는 주사위 배열을 만들어내는 함수
    private void makeMyDice_BattlePhase(int startIdx, int needDiceNum)
    {
        for (int i = 0; i < 4; i++) { //초기화
            makeDiceArrToMakePacket[i] = -999;
        }
        int curIdx = 0;
        for (int i = 0; i < 4; i++) { //유의미한 길이만큼 길이 생성
            if (startIdx + i < 4 && myDiceNum[startIdx + i] != -999) //유의미한 주사위 값일 경우만
            {
                makeDiceArrToMakePacket[curIdx] = myDiceNum[startIdx + i]; //해당 주사위값 넣기
                curIdx++;
                if (curIdx == needDiceNum) i = 4;// 주사위 수 다채웠으면 종료
            }

        }
    }
    public int[] getMakeDiceArrToMakePacket(int startIdx, int needDiceNum)
    {
        makeMyDice_BattlePhase (startIdx, needDiceNum);
        return makeDiceArrToMakePacket;
    }
    private void makeEnemyDice_BattlePhase(int startIdx, int needDiceNum)
    {
        for (int i = 0; i < 4; i++)
        { //초기화
            makeDiceArrToMakePacket[i] = -999;
        }
        int curIdx = 0;

        for (int i = 0; i < 4; i++)
        { //유의미한 길이만큼 길이 생성
            if (startIdx + i < 4 && enemyDiceNum[startIdx + i] != -999) //유의미한 주사위 값일 경우만
            {
                makeDiceArrToMakePacket[curIdx] = enemyDiceNum[startIdx + i]; //해당 주사위값 넣기
                curIdx++;
                if (curIdx == needDiceNum) i = 4;// 주사위 수 다채웠으면 종료
            }

        }

    }

    private void battleAnimationControl(int characterIdx, int option, long damage)
    {
        //option은 변화시킬 대상에 대한 정보
        //0 : empty(아마 원복에 쓸듯해서 방치)
        //1 : hit damage()
        //2 : dead (아직 미사용)
        if (characterIdx < 4)
        {
            if (option == 1)
            {
                myCharacterObjUIAnim[characterIdx].Play("Hit", -1, 0f);
            }
            else if (option == 2)
            {
                myCharacterObjUIAnim[characterIdx].Play("Dead", -1, 0f);
            }
        }
        else
        {
            characterIdx -= 4;
            if (option == 1) enemyCharacterObjUIAnim[characterIdx].Play("Hit", -1, 0f);
            else if (option == 2) {
                doDeadEvent(characterIdx, damage);
            } 
        }
    }

    //공격시 애니메이션은 ready_start(공격전 - 수치 검색전)-ready_end(수치 계산 && 타겟팅 대기)
    //                    -atk_ start(타겟후 공격 애니메이션)- -atk_end(다음 공격 대기)
    //                    -return_start(귀환 시작 애니메이션) - return_end(귀환 끝) ->끝나고 idle로 넘어간다.
    //각각은 1부터 6로 지정.
    private Vector3[] myCharacterInitPosition = new Vector3[4];
    private Vector3[] enemyCharacterInitPosition = new Vector3[4];


    private void skillAnimationControl(bool team, int timing, int curIdx, Skill skill, int characterIdx, int enemyIdx, int skillIdx)
    //아군인지 아닌지, 현재 누른 수, 스킬, 사용 캐릭터 idx값, 피격 캐릭터 idx값, 스킬 사용번째(1번 공격인지 2번 공격인지)  
    {
        /*
        if (curIdx < skill.Anim)//애니메이션 성립 조건(스킬 내 타격 횟수보다 애니메이션이 아직 많이 남은 경우)
        {
            if (team)
            { //아군이 스킬을 사용한 경우.
              //회전 멈추기
                myCharacterPunch[characterIdx] = 0f;
                myCharacterSwing[characterIdx] = 0f;
                if (skill.AnimMove == 1) { // 근딜 등의 이유로 움직여야 하면 움직인다.
                    //각각 공격 시, 귀환시 타이밍
                    if(timing == 2) myCharacterObjEntityUI[characterIdx].transform.position = enemyCharacterInitPosition[enemyIdx];
                    if (timing == 5) myCharacterObjEntityUI[characterIdx].transform.position = myCharacterInitPosition[characterIdx];
                }

                int skillIdxTemp = myCharacter[characterIdx].getSkillIdx(skillIdx); //몇번째 스킬인지 확인(skill 자체의 idx가 아니라, 해당 캐릭터의 몇번째 스킬인지 ex - 용사의 2번째 스킬은 idx가 6이지만 1번째 스킬이라 1로 출력된다.)
                myCharacterObjUIAnim[characterIdx].Play("Skill_" + skillIdxTemp.ToString() + "_" + timing.ToString()); //Skill_(사용하는 스킬의 idx)_(몇번째 애니메이션);
            }
            else
            { //적군이 스킬을 사용한 경우

            }
        }
        else //스킬 애니메이션이 필요 없는 경우
        {*/

        if (timing == 3)
        {
            if (team)
            {
                myCharacterAtkReady[characterIdx] = 2;
                myCharacterPunch[characterIdx] = 0.5f; // 당기기 끝난다는 거 체크
                myCharacterSwing[characterIdx] = 0.75f; //당기는 정도
            }
            else
            {
                enemyCharacterAtkReady[characterIdx] = 2;
                enemyCharacterPunch[characterIdx] = 0.5f; // 당기기 끝난다는 거 체크
                enemyCharacterSwing[characterIdx] = 0.75f; //당기는 정도
            }
        }
        if ((team && myCharacterAtkReady[characterIdx] == timing - 1) 
            || (!team && enemyCharacterAtkReady[characterIdx] == timing - 1))//실행하려는 애니메이션이 현재 필요한 타이밍이 맞는지 확인
        {
            if (timing == 1) //땡기기
            {
                setCharacterAtkReady(team, characterIdx, 1);
            }
            if (timing == 3) //놓기
            {
                setCharacterAtkReady(team, characterIdx, 3);
            }
        }
        
        //}
    }
    private bool chainChk = false;
    private void DeadCharacterUpdate(int idx) //캐릭터가 죽을 경우(getcurstate가 2를 반환시) 작동한다. 
                                              //플레이어 죽음으로 맛있는데! 가 아니라 플레이어 받게 되면 애니메이션은 밖에서 해줌.
    {
        changeDiceState(idx, -999);
        
        diceCoverAnimation[idx].GetComponent<Animator>().Play("diceBoom", -1, 0f);
        diceCoverAnimation[idx].transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 4) * -90);

        for (int i=0;i<4;i++) {
            if (idx < 4)
            {
                GameObject temp = Instantiate(brokenEff, myDiceUI[idx].transform.position, Quaternion.Euler(0, 0, 0));
                temp.GetComponent<brokenObj>().setBrokenDice();
            }
            else { 
                GameObject temp = Instantiate(brokenEff, enemyDiceUI[idx - 4].transform.position, Quaternion.Euler(0, 0, 0));
                temp.GetComponent<brokenObj>().setBrokenDice();
            }
            
        }

        

        if (idx < 4)
        {

            int diceNumTemp = myDiceTake[idx]; //죽은 캐릭터가 지니고 있는 주사위를 사용한 스킬 들 해제


            upDownManager.Instance.skillIconUpdate(idx * 2, Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none2"));
            upDownManager.Instance.skillIconUpdate(idx * 2 + 1, Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none2"));
            upDownManager.Instance.changeUnderSkillCover(idx, false);
            upDownManager.Instance.setSkillCoolTimeCover(idx * 2, false, true);
            upDownManager.Instance.setSkillCoolTimeCover(idx * 2+1, false, true);
            for (int i = 0; i < 4; i++)   // 죽은 캐릭터가 가지고 있는 스킬 모두 해제.
            {
                if (myDiceTake[i] / 10 == idx)
                {
                    mySkillUsed[myDiceTake[i] / 10, myDiceTake[i] % 10] = false;
                    myDiceChange(i, 0, -999);
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                }
            }

            for (int i = 0; i < 4; i++)
            {
                if (myDiceTake[i] == diceNumTemp) {
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                    myDiceChange(i, 0, -999);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                if (getCharacter(i) == null || getCharacter(i).getCurState() != 0)
                {
                    myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                }
            }

            myDiceNum[idx] = -999;
            myDice[idx] = null;

            updateMyDiceUI();
            myDiceUI[idx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");

            updateEquipUI(idx, 0);
            updateEquipUI(idx, 1);

            myCoolTimeArr[idx*2 ] = 0;
            myCoolTimeArr[idx*2 + 1] = 0;
        }
        else
        {
            AdventureManager.Instance.addDeadEnemyCount();
            idx -= 4;
            int[] beforeDiceTake = { 0, 0, 0, 0 };
            for (int i = 0; i < 4; i++) beforeDiceTake[i] = enemyDiceTake[i]; // chain 애니메이션 발동을 위해 이전 상태 저장.

            int diceNumTemp = enemyDiceTake[idx]; //죽은 캐릭터가 지니고 있는 주사위를 사용한 스킬 들 해제

            for (int i = 0; i < 4; i++)   // 죽은 캐릭터가 가지고 있는 스킬 모두 해제.
            {
                if (enemyDiceTake[i] / 10 == idx)
                {
                    enemySkillUsed[enemyDiceTake[i] / 10, enemyDiceTake[i] % 10] = false;
                    enemyDiceChange(i, -999);
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                }
            }


            for (int i = 0; i < 4; i++)
            {
                if (enemyDiceTake[i] == diceNumTemp)
                {
                    enemyDiceChange(i, -999);
                    enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                }
            }
            for (int i = 4; i < 8; i++)
            {
                if (getCharacter(i) == null || getCharacter(i).getCurState() != 0)
                {
                    enemyDiceUI[i-4].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                }
            }

            enemyDiceNum[idx] = -999;
            enemyDice[idx] = null;

            enemySkill[idx] = null;     //적군 스킬 attackset시 포함 안되도록 설정
            enemySkill[idx + 4] = null;
            enemySkillDiceNum[idx] = -999;
            enemySkillDiceNum[idx + 4] = -999;

            int moneyTemp = enemyCharacter[idx].getMoney();
            if (moneyTemp != 0)
            {
                moneyTemp = Random.Range(moneyTemp - (moneyTemp * 2 / 5), moneyTemp + (moneyTemp * 2 / 5));
                if (moneyTemp <= 0) moneyTemp = 1;
            }

            for (int i = 0; i < moneyTemp; i++)
            {
                GameObject temp = Instantiate(coinEff, enemyCharacterObjUI[idx].transform.position + new Vector3(0f,30f,0f), Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                temp.GetComponent<coinMove>().changeDest(2);
            }
            /*
            GameObject temp2 = Instantiate(coinEff, enemyCharacterObjUI[idx].transform.position + new Vector3(0f, 30f, 0f), Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
            temp2.GetComponent<coinMove>().changeDest(3);
            */
            /*
            
            int jewelTemp = 1;
            for (int i = 0; i < jewelTemp; i++)
            {
                GameObject temp = Instantiate(coinEff, enemyCharacterObjUI[idx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                temp.GetComponent<coinMove>().changeDest(3);
            }
            */
            updateEnemyDiceUI();
            enemyDiceUI[idx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            chainChk = false;
            for (int i=0;i<4;i++)
            {
                if (beforeDiceTake[i] != enemyDiceTake[i] && i != idx) {
                    chainChk = true;
                    enemyChainAnim[i].GetComponent<Animator>().Play("breakChain_" + Random.Range(0, 6).ToString(), -1, 0f);
                }
            }
            updateEquipUI(idx+4, 0);
            updateEquipUI(idx+4, 1);

            enemyCoolTimeArr[idx] = 0;
            enemyCoolTimeArr[idx+4] = 0;
        }

        
    }

    public void makeCoin(int dest, Vector3 point)
    {
        GameObject temp = Instantiate(coinEff, point, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
        temp.GetComponent<coinMove>().changeDest(dest);
    }


    private long makeBattleFontSize(long input) //상단 텍스트 폰트 사이즈 생성을 담당. 1050뎀 이상일때 520을 최대로 둔다.
    {
        long result =0;
        if (input < 50) result = 100;
        else if (input > 500) result = 230;
        else result = 100 + (input - 50) * 130 / 450;
        
        
        return result;
    }

    private void changeDiceState(int characterIdx, int stateChange)
    {
        if (stateChange == 0) return;
        if (stateChange == -999)
        {
            stateChange = 0;
        }
        if (characterIdx < 4)
        {
            myDiceState[characterIdx] = stateChange;
            myDiceStateAnim[characterIdx].Play(stateChange.ToString(), -1, 0f);
        }
        else
        {
            enemyDiceState[characterIdx - 4] = stateChange;
            enemyDiceStateAnim[characterIdx - 4].Play(stateChange.ToString(), -1, 0f);
        }
    }

    bool passiveItemChk = false;

    public void setBattleFontSize(long val, int widthNum)
    {
        if(val == 0)
        {
            battleTextObj.GetComponent<TextMeshPro>().text = "";
            for (int i = 0; i < 3; i++) battleTextObjBack[i].SetActive(false);
            return;
        }

        for (int i = 0; i < 3; i++) battleTextObjBack[i].SetActive(true);
        battleTextObj.GetComponent<TextMeshPro>().text = "<size=" + (makeBattleFontSize(val) + widthNum * 3).ToString() + ">" +
                                                val.ToString() //상단부에 적용될 text값 적기
                                            + "</size>";
        int textLen = 0;
        long tempNum = 10;
        while(tempNum > 0)
        {
            textLen++;
            if (tempNum > val) break;
            tempNum *= 10;
        }
        
        battleTextObjBack[0].transform.localScale = new Vector3(textLen,
            1 + (widthNum * 0.1f),
            1);

        battleTextObjBack[0].transform.localPosition = new Vector3(
            this.battleTextObjBack[0].transform.localPosition.x,
            4 - ((makeBattleFontSize(val) - 100) / 10),
            this.battleTextObjBack[0].transform.localPosition.z);
        

        battleTextObjBack[1].transform.localPosition = new Vector3(-27 - ((textLen-1) * 12) - widthNum,
           2 - ((makeBattleFontSize(val) - 100) / 10) ,
           this.battleTextObjBack[0].transform.position.z);

        battleTextObjBack[2].transform.localPosition = new Vector3(-27 + ((textLen-1) * 12) + widthNum,
           2 - ((makeBattleFontSize(val) - 100) / 10),
           this.battleTextObjBack[0].transform.position.z);

    }
    private IEnumerator passiveUpdateBeforClick(List<TakeSkillPacket> takeSkillPacketArrInput, int[] usedDiceArr, int updateLook) //updatelook 0 : none 1 : only text 2 : effect
    {
        List<TakeSkillPacket> takeSkillPacketArr = takeSkillPacketArrInput.ToList();
        float activeTime = 0.1f;
        passiveItemChk = true;
        passiveCoroutineDamage = 0;
        bool[] effectChk = { false, false, false, false, false, false, false, false, false, false, false, false };
        int conditionNum = 0;
        if (updateLook == 2)
        {
            targetHoverChk = true;
            for (int takeSkillArrIdx = 0; takeSkillArrIdx < takeSkillPacketArr.Count; takeSkillArrIdx++)
            {
                if (takeSkillPacketArr[takeSkillArrIdx].getSkillType() == 0 && takeSkillPacketArr[takeSkillArrIdx].getVal() > 0)
                {
                    setBattleFontSize(takeSkillPacketArr[takeSkillArrIdx].getVal(), 0);
                    passiveCoroutineDamage = takeSkillPacketArr[takeSkillArrIdx].getVal();
                    break;
                }
            }
        }

        for (int takeSkillArrIdx = 0; takeSkillArrIdx < takeSkillPacketArr.Count; takeSkillArrIdx++)
        {
            for (int passiveItemIdx = 0; passiveItemIdx < 11; passiveItemIdx++)
            { //모든 passive 아이템을 확인해서 takeSkillPacket 수정

                passiveReturn tempPassiveReturn = itemManager.Instance.usePassiveItem(takeSkillPacketArrInput, takeSkillPacketArrInput[takeSkillArrIdx], passiveItemIdx, usedDiceArr, 0);
                if (!effectChk[passiveItemIdx] && tempPassiveReturn.used && updateLook ==2) //만약 적용이 되엇으며 그 결과를 보여줄 경우
                {
                    effectChk[passiveItemIdx] = true;
                    if (tempPassiveReturn.cal != "none") specialTextManager.GetComponent<ExampleTextManager>().ShowPassiveText(passiveItemIdx, tempPassiveReturn.cal + tempPassiveReturn.val.ToString());
                    //SoundManager_doremi.Instance.playDoremi(itemUseIdx++);
                    upDownManager.Instance.activePassiveItem(passiveItemIdx, 0);
                    //GameObject temp = Instantiate(passiveEffObj, itemManager.Instance.getItemInventoryPosition(passiveItemIdx), new Quaternion(0, 0, 0, 0)); //사용된 아이템에 대해 effect
                    
                    SoundManager_Sfx.Instance.playSound(55 + conditionNum);
                    if(conditionNum < 8) conditionNum++;

                    if (tempPassiveReturn.cal != "none") {
                        for (int fontSizeIdx = 0; fontSizeIdx < 10; fontSizeIdx++)
                        {
                            if (takeSkillPacketArr[takeSkillArrIdx].getSkillType() % 1000 == 0)
                            {
                                if(targetHoverChk) setBattleFontSize(takeSkillPacketArr[takeSkillArrIdx].getVal(), fontSizeIdx);
                                passiveCoroutineDamage = takeSkillPacketArr[takeSkillArrIdx].getVal();
                                yield return new WaitForSeconds(activeTime / 5.0f);
                            }
                        }
                        for (int fontSizeIdx = 10; fontSizeIdx > 0; fontSizeIdx--)
                        {
                            if (takeSkillPacketArr[takeSkillArrIdx].getSkillType() % 1000 == 0)
                            {
                                if (targetHoverChk) setBattleFontSize(takeSkillPacketArr[takeSkillArrIdx].getVal(), fontSizeIdx);
                                passiveCoroutineDamage = takeSkillPacketArr[takeSkillArrIdx].getVal();
                                yield return new WaitForSeconds(activeTime / 5.0f);
                            }
                        }
                        yield return new WaitForSeconds(activeTime);

                        activeTime /= 1.5f;
                    }
                    else
                    {
                        yield return new WaitForSeconds(activeTime * 2f);
                        activeTime /= 1.5f;
                    }
                }
                else if(updateLook == 1)
                {
                    if (takeSkillPacketArr[takeSkillArrIdx].getSkillType() % 1000 == 0)
                    {
                        setBattleFontSize(takeSkillPacketArr[takeSkillArrIdx].getVal(), 0);
                        passiveCoroutineDamage = takeSkillPacketArr[takeSkillArrIdx].getVal();
                    }
                }
                else
                {
                    passiveCoroutineDamage = takeSkillPacketArr[takeSkillArrIdx].getVal();
                }

            }
        }
        if(updateLook == 2)
        {
            targetHoverChk = false;
        }
        /*
        battleTextObj.GetComponent<TextMeshPro>().text = battleTextObj.GetComponent<TextMeshPro>().text = "<size=" + (makeBattleFontSize(takeSkillPacketArr[takeSkillPacketArr.Count-1].getVal()) ).ToString() + ">" +
                                 takeSkillPacketArr[takeSkillPacketArr.Count-1].getVal().ToString() //상단부에 적용될 text값 적기
                             + "</size>";
        */
        passiveItemChk = false;
    }

    private void passiveUpdateAfterClick(List<TakeSkillPacket> takeSkillPacketArr, int[] usedDiceArr, bool updateLook)
    {
        bool[] effectChk = { false, false, false, false, false, false, false, false, false, false, false, false };
        bool itemActive = false;
        for (int takeSkillArrIdx = 0; takeSkillArrIdx < takeSkillPacketArr.Count; takeSkillArrIdx++)
        {
            for (int passiveItemIdx = 0; passiveItemIdx < 11; passiveItemIdx++)
            { //모든 passive 아이템을 확인해서 takeSkillPacket 수정
                passiveReturn tempPassiveReturn = itemManager.Instance.usePassiveItem(takeSkillPacketArr, takeSkillPacketArr[takeSkillArrIdx], passiveItemIdx, usedDiceArr, 1);

                if (!effectChk[passiveItemIdx])
                {
                    if (tempPassiveReturn.used && updateLook) //만약 적용이 되엇으며 그 결과를 보여줄 경우
                    {
                        itemActive = true;
                        if (tempPassiveReturn.cal != "none")
                        {
                            specialTextManager.GetComponent<ExampleTextManager>().ShowPassiveText(passiveItemIdx, tempPassiveReturn.cal + tempPassiveReturn.val.ToString());
                            if (takeSkillPacketArr[takeSkillArrIdx].getSkillType() % 1000 == 0)
                            {
                                setBattleFontSize(takeSkillPacketArr[takeSkillArrIdx].getVal(), 0);
                            }
                        }
                        //SoundManager_doremi.Instance.playDoremi(itemUseIdx++);
                        upDownManager.Instance.activePassiveItem(passiveItemIdx, 1);
                        
                        //GameObject temp = Instantiate(passiveEffObj, itemManager.Instance.getItemInventoryPosition(passiveItemIdx), new Quaternion(0, 0, 0, 0)); //사용된 아이템에 대해 effect
                        effectChk[passiveItemIdx] = true;
                    }
                }
            }
        }
        //if (itemActive) SoundManager_Sfx.Instance.playSound(63);
    }

    private void makeHitEffect(int tempTargetIdx, int effOpt)
    {
        //별이랑 원형 이펙트
        if (effOpt<0)
        {
            return;
        }
        GameObject temp = Instantiate(hitEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
        if (effOpt == 0)
        {
            temp.GetComponent<Animator>().Play("TargetDestroy", -1, 0f);
            temp = Instantiate(hitEff, battleTargetUI[tempTargetIdx].transform.position + new Vector3(Random.Range(-15, 15), Random.Range(-15, 15), 0), Quaternion.Euler(0, 0, Random.Range(0, 4) * -90)); //사용된 아이템에 대해 effect

            for (int i = 0; i < 3; i++)
            {
                GameObject startemp = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp.GetComponent<effMove>().changeSprite();
            }

            for (int i = 0; i < 5; i++)
            {
                GameObject startemp2 = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp2.GetComponent<effMove>().changeSprite(-999);
            }

            SoundManager_Sfx.Instance.playSound(Random.Range(8, 11));
        }
        else if (effOpt == 1)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject startemp2 = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp2.GetComponent<effMove>().changeSprite(-999);
            }
            temp.GetComponent<Animator>().Play("PurpleMagic", -1, 0f);
        }
        else if (effOpt == 2)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject startemp2 = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp2.GetComponent<effMove>().changeSprite(-999);
            }
            temp.GetComponent<Animator>().Play("WaterBound", -1, 0f);
        }
        else if (effOpt == 3)
        {
            temp.GetComponent<Animator>().Play("TargetDestroy", -1, 0f);
            attackEff[tempTargetIdx].GetComponent<Animator>().Play("ailAttack");

            for (int i = 0; i < 3; i++)
            {
                GameObject startemp = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp.GetComponent<effMove>().changeSprite();
            }

            for (int i = 0; i < 5; i++)
            {
                GameObject startemp2 = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp2.GetComponent<effMove>().changeSprite(-999);
            }

            SoundManager_Sfx.Instance.playSound(Random.Range(8, 11));
        }
        else if (effOpt == 4)
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject startemp2 = Instantiate(starEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                startemp2.GetComponent<effMove>().changeSprite(-999);
            }
            temp.GetComponent<Animator>().Play("TargetDestroy", -1, 0f);
            attackEff[tempTargetIdx].GetComponent<Animator>().Play("racoFire");
            SoundManager_Sfx.Instance.playSound(44);
        }
    }
    private void makeGuardEffect(int tempTargetIdx)
    {
        GameObject temp = Instantiate(hitEff, battleTargetUI[tempTargetIdx].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
        temp.GetComponent<Animator>().Play("ArmorBreak", -1, 0f);
    }

    public bool makeCalculateText(bool myTeam, int skillType, int idx, long val, int height)
    {
        if (val == 0) return false;
        else
        {
            if (skillType == 0) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(0, myTeam, idx, -1 * val, height); return true; }    //damage
            if (skillType == 1) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(0, myTeam, idx, val, height); return true; } //heal
            if (skillType == 2) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(5, myTeam, idx, val, height); return true; } //atk
            if (skillType == 4) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(6, myTeam, idx, val, height); return true; } //mag
            if (skillType == 5) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(7, myTeam, idx, val, height); return true; } //speed
            if (skillType == 6) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(4, myTeam, idx, val, height); return true; } //armor

            if (skillType == 10) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(0, myTeam, idx, -1 * val, height); return true; }    //damage
            if (skillType == 11) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(0, myTeam, idx, val, height); return true; } //max hp
            if (skillType == 12) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(5, myTeam, idx, -1 * val, height); return true; } //atk
            if (skillType == 14) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(6, myTeam, idx, -1* val, height); return true; } //mag
            if (skillType == 15) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(7, myTeam, idx, -1* val, height); return true; } //speed

            if (skillType == 1001) { specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(1001, myTeam, idx, val, height); return true; }    //poison
        }
        return false;
    }
    public bool makeCalculateText_critical(bool myTeam, int skillType, int idx, long val, int height)
    {
        if (val == 0) return false;
        else
        {
            if (skillType == 0) {
                specialTextManager.GetComponent<ExampleTextManager>().printBattleUpgrade(10, myTeam, idx, -1 * val, height); return true; 
            }    //damage
        }
        return false;
    }


    private void fireMove(int idx) {
        /*
        for (int i=0;i<4;i++)
        {
            if(i != idx) myDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            else myDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            if (i != i + 4) enemyDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            else enemyDiceUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        }
        */
        if (idx == -999) fireObject.transform.position = new Vector3(-234f, 22f, 0f);
        else if (idx < 4) fireObject.transform.position = myDiceUI[idx].transform.position + new Vector3(0, -4, 0);
        else if (idx < 8) fireObject.transform.position = enemyDiceUI[idx - 4].transform.position + new Vector3(0, -4, 0);
    }

    private void battleAlphaControl_My(int skill)
    {
        for (int i = 0; i < 4; i++)
        {
            if (myDiceTake[i] == skill)
            {
                shakeObject(myDiceUI[i]);
                hoverRotateAble(myDiceUI[i], 1, true);
                Material material = myDiceUI[i].GetComponent<SpriteRenderer>().material;
                float curAlpha = material.GetFloat("_Transparency");
                material.SetFloat("_Transparency", 0.0f);
            }
            else {
                hoverRotateAble(myDiceUI[i], 1, false);
                Material material = myDiceUI[i].GetComponent<SpriteRenderer>().material;
                float curAlpha = material.GetFloat("_Transparency");
                material.SetFloat("_Transparency", 0.7f);
            }
        }
    }
    private void battleAlphaControl_Enemy(int skill)
    {
        for (int i = 0; i < 4; i++)
        {
            if (enemyDiceTake[i] == skill)
            {
                shakeObject(enemyDiceUI[i]);
                Material material = enemyDiceUI[i].GetComponent<SpriteRenderer>().material;
                float curAlpha = material.GetFloat("_Transparency");
                material.SetFloat("_Transparency", 0.0f);
            }
            else
            {
                Material material = enemyDiceUI[i].GetComponent<SpriteRenderer>().material;
                float curAlpha = material.GetFloat("_Transparency");
                material.SetFloat("_Transparency", 0.7f);
            }
        }
    }

    //현재 사용하고 있는 아군의 스킬을 정보를 받아온다.
    private SendSkillPacket sendSkillPacketTemp;
    public SendSkillPacket getCurSkillInfo()
    {
        return sendSkillPacketTemp;
    }
    public void takeSkillPacketLastFix(int skillUseCharacter, List<TakeSkillPacket> takeSkillPackets) //패시브 등 조건에 따른 추가 효과 세팅
    {
        bool[] check = { false, false, false, false, false };
        for (int i = 0; i < takeSkillPackets.Count; i++)
        {
            takeSkillPackets[i].setUseCharacterIdx(skillUseCharacter);
            if (takeSkillPackets[i].getSkillType() >= 0 && takeSkillPackets[i].getSkillType() <= 4 
                && takeSkillPackets[i].getVal() != 0) check[takeSkillPackets[i].getSkillType()] = true;
        }
        for (int i = 0; i < check.Length; i++)
        {
            if (check[i])
            {
                takeSkillPackets.Insert(0, new TakeSkillPacket(0, 0, 0, 1000 + i));
                //if(skillUseCharacter >= 0 )itemManager.Instance.useEquipItem(0, skillUseCharacter, null);
            }
        }
    }

    private void activeEquipBeforeSkillUse(int skillUseCharacter, List<TakeSkillPacket> takeSkillPackets, int[] useDiceArr) //패시브 등 조건에 따른 추가 효과 세팅
    {
        bool[] check = { false, false, false, false, false };
        for (int i = 0; i < takeSkillPackets.Count; i++)
        {
            if (takeSkillPackets[i].getSkillType() >= 0 && takeSkillPackets[i].getSkillType() <= 4 &&
                takeSkillPackets[i].getVal() != 0) check[takeSkillPackets[i].getSkillType()] = true;
        }
        initTextHeight();
        for (int i = 0; i < check.Length; i++)
        {
            if (check[i])
            {
                if (skillUseCharacter >= 0) itemManager.Instance.useEquipItem(textHeight, i, skillUseCharacter, null);
            }
        }
    }


    private void attackAddBySpeed(Character character, List<TakeSkillPacket> takeSkillPackets) {
        int initLen = takeSkillPackets.Count;
        for (int i = 0; i < initLen; i++)
        {
            if (takeSkillPackets[i].getSkillType() == 0 && takeSkillPackets[i].getVal() > 0) {
                int randomValTemp = Random.Range(0,100);
                if (randomValTemp < character.getSpeed())
                {
                    takeSkillPackets[i].mulVal(2);
                    takeSkillPackets[i].setCritical();
                    //takeSkillPackets.Add(new TakeSkillPacket(takeSkillPackets[i].getTargetIdx(), 1 + character.getPhyAtk(), 0));
                }
            }
        }
    }

    private int[] textHeight = { 0, 0, 0, 0, 0, 0, 0, 0 };
    private Queue<int> skillResultQueueForAnim = new Queue<int>();  //return -1 : 처리하지 않음. 0 : 타격성공+생존 1 : 사망 2: 회피 3:버프
    private bool battleHitAnimEndChk = false;
    public void initTextHeight()
    {
        for (int i = 0; i < 8; i++) textHeight[i] = 0;
    }

    [SerializeField]
    public GameObject attackCharacterObj;
    public GameObject[] attackEff = new GameObject[8];
    private IEnumerator battleHitAnim(int lastAttack, int lastDead, int motionOpt, Skill skill )
    {
        int skillResult = 0;
        int tempTargetIdx = 0;
        bool boomChk = false;
        int specialHitVal = 0; // 카메라 움직임이 추가되는 스킬 모션. 음수면 하지 않는다.

        int hitTest = -1; // 공격하게 되는 적 idx

        int zoomVal = jsonDataManager.Instance.getBattleShakeOpt();

        if (lastAttack >= 0 && lastDead >= 0) { //kill Animation
            specialHitVal = -1;
            KillAnimationManager.Instance.startAnimation(0, getCharacter(lastAttack), getCharacter(lastDead));
            yield return new WaitUntil(() => !KillAnimationManager.Instance.getKillAnimationPlay());
        }


       
        if (specialHitVal == 0 && lastAttack < 4 && motionOpt > 0)
        {
            int[] tempQueueCopy = skillResultQueueForAnim.ToArray();
            for (int idx = 0; idx < tempQueueCopy.Length; idx++)
            {
                //적을 공격하면서 동시에 적이 타겟인 경우
                if((tempQueueCopy[idx] == 0 || tempQueueCopy[idx] == 1) && takeSkillPacketArr[idx].getTargetIdx() > 3) { 
                    hitTest = takeSkillPacketArr[idx].getTargetIdx(); 
                    break; 
                }

            }
            if (hitTest >= 4)
            {
                specialHitVal = 1;
                attackCharacterObj.GetComponent<Animator>().runtimeAnimatorController =
                         myCharacterObjUIAnim[lastAttack].runtimeAnimatorController;
                myCharacterObjUI[lastAttack].GetComponent<SpriteRenderer>().enabled = false;
                diceLineActive = false;
                if (motionOpt == 2) {  //공격전 모션 필요 시,
                    if (zoomVal != 0)
                    {
                        CameraManager.Instance.startZoom(108 - (zoomVal * 7), 1);
                        CameraManager.Instance.moveStart(new Vector3((3*zoomVal) * (hitTest - 4), -7 * zoomVal, CameraManager.Instance.cameraPointZ()), zoomVal);
                    }
                    attackCharacterObj.GetComponent<AttackCharacterMove>().setAnim(1,
                        new Vector3(enemyCharacterObjUI[hitTest - 4].transform.position.x - 40f,
                      enemyCharacterObjUI[hitTest - 4].transform.position.y, attackCharacterObj.transform.position.z));
                    attackCharacterObj.GetComponent<Animator>().Play("Attack_1_0", -1, 0f);
                    yield return new WaitForSeconds(0.35f);
                }
            }
        }

        for (int takeSkillArrIdx = 0; takeSkillArrIdx < takeSkillPacketArr.Count; takeSkillArrIdx++) {

            skillResult = skillResultQueueForAnim.Dequeue();
            if (skillResult == -1) {//처리하지 않는 Animation인 경우 넘어간다.
                continue;
            }
            //state 변화만 있는 경우 예외처리.

            tempTargetIdx = takeSkillPacketArr[takeSkillArrIdx].getTargetIdx();

            //hit anim

            
            if (skillResult == -2)
            {
                changeDiceState(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getStateChange());
                continue;
            }

            if (tempTargetIdx < 4) //아군이 타겟일 경우
            {
                if (skillResult == 2) //회피
                {
                    specialTextManager.GetComponent<ExampleTextManager>().ShowMyTeamMiss(tempTargetIdx, textHeight[tempTargetIdx]++);
                }
                else if (skillResult == 4) //가드
                {
                    specialTextManager.GetComponent<ExampleTextManager>().ShowMyTeamGuard(tempTargetIdx, textHeight[tempTargetIdx]++);
                    makeGuardEffect(tempTargetIdx);
                }
                else
                {  //회피가 아닌경우
                    if (takeSkillPacketArr[takeSkillArrIdx].getCritical())
                    {
                        if (makeCalculateText_critical(true, takeSkillPacketArr[takeSkillArrIdx].getSkillType(), tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getVal(), textHeight[tempTargetIdx]))
                        {
                            textHeight[tempTargetIdx]++;
                        }
                    }
                    else
                    {
                        if (makeCalculateText(true, takeSkillPacketArr[takeSkillArrIdx].getSkillType(), tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getVal(), textHeight[tempTargetIdx]))
                        {
                            textHeight[tempTargetIdx]++;
                        }
                    }
                }

                if(skillResult == 3)
                {
                    makeHitEffect(tempTargetIdx, skill.getMySkillEffType());
                }

                if (skillResult == 1) {

                    characterDamageMove(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getVal(), skill.getEnemySkillEffType());
                    backGroundObj[4].GetComponent<Animator>().Play("BattleFaint", -1, 0f);
                    battleAnimationControl(tempTargetIdx, 2,0);
                    DeadCharacterUpdate(tempTargetIdx);
                    boomChk = true;
                }
                else
                {
                    //주사위 상태 변화 실행
                    changeDiceState(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getStateChange());

                    if (skillResult == 0)
                    {  
                        characterDamageMove(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getVal(),skill.getEnemySkillEffType());
                        backGroundObj[4].GetComponent<Animator>().Play("BattleHit", -1, 0f);
                        battleAnimationControl(tempTargetIdx, 1,0);

                        itemManager.Instance.useEquipItem(textHeight, 100, tempTargetIdx, null);
                        //여기에 피격 아이템 관련 처리 필요.
                    }
                }
            }
            else
            {
                if (skillResult == 2)
                { //회피
                    specialTextManager.GetComponent<ExampleTextManager>().ShowEnemyTeamMiss(tempTargetIdx - 4, textHeight[tempTargetIdx]++);
                }
                else if (skillResult == 4)
                { //가드
                    specialTextManager.GetComponent<ExampleTextManager>().ShowEnemyTeamGuard(tempTargetIdx - 4, textHeight[tempTargetIdx]++);
                    makeGuardEffect(tempTargetIdx);
                }
                else
                {
                    if (takeSkillPacketArr[takeSkillArrIdx].getCritical())
                    {
                        if (makeCalculateText_critical(false, takeSkillPacketArr[takeSkillArrIdx].getSkillType(), tempTargetIdx - 4, takeSkillPacketArr[takeSkillArrIdx].getVal(), textHeight[tempTargetIdx]))
                        {
                            textHeight[tempTargetIdx]++;
                        }
                    }
                    else
                    {
                        if (makeCalculateText(false, takeSkillPacketArr[takeSkillArrIdx].getSkillType(), tempTargetIdx - 4, takeSkillPacketArr[takeSkillArrIdx].getVal(), textHeight[tempTargetIdx]))
                        {
                            textHeight[tempTargetIdx]++;
                        }
                    }
                }

                if (skillResult == 3)
                {
                    makeHitEffect(tempTargetIdx, skill.getMySkillEffType());
                }

                if (skillResult == 1) //사망한 경우
                {
                    characterDamageMove(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getVal(), skill.getEnemySkillEffType());
                    backGroundObj[4].GetComponent<Animator>().Play("BattleKill", -1, 0f);
                    battleAnimationControl(tempTargetIdx, 2, takeSkillPacketArr[takeSkillArrIdx].getVal());
                    DeadCharacterUpdate(tempTargetIdx);
                    boomChk = true;


                    if (winningCheck() == 1 &&  specialVal == 1)
                    {
                        enemyCharacterObjUIAnim[0].runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
                        enemyCharacterObjUIAnim[1].runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
                        enemyCharacterObjUIAnim[2].runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
                        specialObj.GetComponent<Animator>().Play("Dead");
                    }
                }
                else
                {
                    changeDiceState(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getStateChange());
                    if (skillResult == 0) { //대미지는 주었지만한 생존한 경우
                        characterDamageMove(tempTargetIdx, takeSkillPacketArr[takeSkillArrIdx].getVal(), skill.getEnemySkillEffType());
                        backGroundObj[4].GetComponent<Animator>().Play("BattleShine", -1, 0f);
                        battleAnimationControl(tempTargetIdx, 1, 0);

                        itemManager.Instance.useEquipItem(textHeight, 100, tempTargetIdx, null);
                    }
                }

            }

            
        }

        if (specialHitVal == 1)
        {
            specialHitVal = 2;
            if (motionOpt == 2)
            {
                if (zoomVal != 0)
                {
                    CameraManager.Instance.startZoom(108 - (zoomVal * 14f), zoomVal);
                    CameraManager.Instance.moveStart(new Vector3((5f * zoomVal) * (hitTest - 3), -30f, CameraManager.Instance.cameraPointZ()), (3 * zoomVal));
                }
                attackCharacterObj.GetComponent<AttackCharacterMove>().setAnim(2, new Vector3(enemyCharacterObjUI[hitTest - 4].transform.position.x - 30f,
                       enemyCharacterObjUI[hitTest - 4].transform.position.y, attackCharacterObj.transform.position.z));
                attackCharacterObj.GetComponent<Animator>().Play("Attack_1_1", -1, 0f);
                updateHp();
                yield return new WaitForSeconds(0.3f);
            }
            else if (motionOpt == 1)
            {
                if (zoomVal != 0) {
                    CameraManager.Instance.startZoom(108 - (zoomVal * 14f), zoomVal);
                    CameraManager.Instance.moveStart(new Vector3((5f * zoomVal) * (hitTest - 3), -30f, CameraManager.Instance.cameraPointZ()), (3 * zoomVal));
                }
                attackCharacterObj.GetComponent<AttackCharacterMove>().setAnim(1, new Vector3(enemyCharacterObjUI[hitTest - 4].transform.position.x - 30f,
                       enemyCharacterObjUI[hitTest - 4].transform.position.y, attackCharacterObj.transform.position.z));
                attackCharacterObj.GetComponent<Animator>().Play("Attack_0_0", -1, 0f);
                updateHp();
                yield return new WaitForSeconds(0.3f);
            }
        }
        if (specialHitVal == 2)
        {
            attackCharacterObj.GetComponent<AttackCharacterMove>().setAnim(0,new Vector3(0f,0f,0f));
            specialHitVal = 3;
            CameraManager.Instance.startZoom(108f, 1f);
            CameraManager.Instance.moveStart(new Vector3(0f, 0f, CameraManager.Instance.cameraPointZ()), 1f);
            
        }
        if (lastAttack >= 0 && lastAttack < 4)
        {
            myCharacterObjUI[lastAttack].GetComponent<SpriteRenderer>().enabled = true;
            diceLineActive = true;
        }
        if (boomChk) SoundManager_Sfx.Instance.playSound(75);

        battleHitAnimEndChk = false;

        updateHp();
        updateMyDiceUI();
        updateEnemyDiceUI();
    }

    private Coroutine passiveBeforeCo;

    public void initTransBySkillUser()
    {
        
        for (int i=0;i<4;i++)
        {
            diceLine[i].GetComponent<LineRenderer>().sortingOrder = 0;
            diceLine[i+4].GetComponent<LineRenderer>().sortingOrder = 0;
            myCharacterObjUI[i].GetComponent<SpriteRenderer>().sortingOrder = 4 - i;
            enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().sortingOrder = 1 + i;

            myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        }
    }

    public void setTransBySkillUser(int skillUseCharacterIdx)
    {
        if (skillUseCharacterIdx < 4)
        {
            for (int i = 0; i < 4; i++){
                diceLine[i].GetComponent<LineRenderer>().sortingOrder = 0;
                myCharacterObjUI[i].GetComponent<SpriteRenderer>().sortingOrder = 4 - i;
                if(myCharacter[i] != null && myCharacter[i].getCurState() == 0) myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
                else myCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            }
            diceLine[skillUseCharacterIdx].GetComponent<LineRenderer>().sortingOrder = 5;
            myCharacterObjUI[skillUseCharacterIdx].GetComponent<SpriteRenderer>().sortingOrder = 6;
            myCharacterObjUI[skillUseCharacterIdx].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        }
        else if(skillUseCharacterIdx >= 4)
        {
            for (int i = 0; i < 4; i++)
            {
                diceLine[i + 4].GetComponent<LineRenderer>().sortingOrder = 0;
                enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().sortingOrder = 1 + i;
                if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0) enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
                else enemyCharacterObjUI[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            }
            diceLine[skillUseCharacterIdx].GetComponent<LineRenderer>().sortingOrder = 5;
            enemyCharacterObjUI[skillUseCharacterIdx - 4].GetComponent<SpriteRenderer>().sortingOrder = 6;
            enemyCharacterObjUI[skillUseCharacterIdx - 4].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
        }
    }
    private int battlePhaseCurSkill = -999;
    private int curSkillMyTarget = 0;
    private int curSkillMyUseCharacter = 0;
    private Skill curSkill;

    private long[] preDamageArr = new long[8];
    private long passiveCoroutineDamage;

    private int specialStateWork(int characterVal)
    {
        int returnVal = -1; // 0 : 작동했으나 상태해제는 X, 1 : 상태 해제
        long printVal = 0;
        if (characterVal < 4) {
            if(myCharacter[characterVal] == null || myCharacter[characterVal].getCurState() != 0)
            {
                return returnVal;
            }
            if (myCharacter[characterVal].getCharacter_battle().getSpecialState() > 0)//독 관련
            {
                printVal = myCharacter[characterVal].runSpecialState();
                if(printVal > 0) {
                    myCharacterObjUI[characterVal].GetComponent<Animator>().Play("Hit");
                    makeCalculateText(true, myCharacter[characterVal].getCharacter_battle().getSpecialState() + 1000, characterVal, printVal, 0);
                }
                returnVal = myCharacter[characterVal].addSpecialStateVal(-1);
            }
        }
        else if (characterVal < 8)
        {
            characterVal -= 4;
            if (enemyCharacter[characterVal] == null || enemyCharacter[characterVal].getCurState() != 0)
            {
                return returnVal;
            }
            if (enemyCharacter[characterVal].getCharacter_battle().getSpecialState() > 0)//독 관련
            {
                
                printVal = enemyCharacter[characterVal].runSpecialState();
                if (printVal > 0)
                {
                    enemyCharacterObjUI[characterVal].GetComponent<Animator>().Play("Hit");
                    makeCalculateText(false, enemyCharacter[characterVal].getCharacter_battle().getSpecialState() + 1000, characterVal, printVal, 0);
                }
                returnVal = enemyCharacter[characterVal].addSpecialStateVal(-1);
            }
        }
        if (returnVal == 1) {
            //상태 해제
        }
        return returnVal; //specialState가 아닌 경우
    }

    private IEnumerator battlePhase()
    {
        bool tutorial9BugFix = false;
        clickDice_battlePhase = -999;
        //아직 스킬 애니메이션과의 연동 & 스킬 데미지 연동이 안되어있음.
        if (curPhase == 5)
        {
            int nextDice = 0;
            int nextSkill = -999;
            //아군 스킬 클릭 
            while (nextDice < 4)
            {
                curSkill = null;
                if (winningCheck() != 0) break;
                if (myDiceTake[nextDice] != -999)
                {   //주사위 가장 앞에 있는 주사위 클릭을 위해 받아오고 click 기다리기

                    nextSkill = myDiceTake[nextDice];
                    battlePhaseCurSkill = myDiceTake[nextDice];
                    battleAlphaControl_My(nextSkill);
                    //clickDice_battlePhase = -998;


                    fireMove(nextDice);

                    //yield return new WaitUntil(() => clickDice_battlePhase == nextSkill);
                    battleAlphaControl_My(nextSkill);
                    battleAlphaControl_Enemy(-1);
                    //diceArrowAnimationControl(nextDice, false);
                    //diceArrow[nextDice].GetComponent<Animator>().Play("noArrow");
                    /*
                    이후 passive 아이템 사용을 위해 사용된 주사위를 받아두기 위함.
                    */
                    int usedDiceIdx = 0;
                    int[] usedDiceArr = { -99999, -99999, -99999, -99999 };
                    for (int i = 0; i < 4; i++)
                    {
                        if (myDiceTake[i] == nextSkill)
                        {
                            usedDiceArr[usedDiceIdx] = myDiceNum[i];
                            usedDiceIdx++;
                        }
                    }
                    //스킬이 사용 코드 적히는 부분
                    int skillUseCharacter = nextSkill / 10;
                    int skillUseIdx = nextSkill % 10;
                    curSkill = myCharacter[skillUseCharacter].skillUse(skillUseIdx); //사용하는 스킬에 대한 정보를 받아온다.

                    characterTargetIdx = 0;
                    if (curSkill.getTargetTeam() == 2)
                    {
                        skillAnimationControl(true, 1, 0, curSkill, skillUseCharacter, -999, skillUseIdx);//타겟팅 전 애니메이션 실행
                        yield return new WaitUntil(() => myCharacterAtkReady[skillUseCharacter] == 2);
                    }


                    //타겟이 정해지지 않은 takeSkillPacket 생성.
                    makeMyDice_BattlePhase(nextDice, curSkill.getNeedDiceNum());
                    for (int i = 0; i < clickCharacter.Length; i++) clickCharacter[i] = -999;
                    sendSkillPacketTemp = new SendSkillPacket(skillUseCharacter, myCharacter[skillUseCharacter].getSkillIdx(skillUseIdx), clickCharacter, makeDiceArrToMakePacket);
                    takeSkillPacketArr.Clear();
                    takeSkillPacketArr = myCharacter[skillUseCharacter].doSkill(sendSkillPacketTemp);
                    takeSkillPacketLastFix(skillUseCharacter, takeSkillPacketArr);
                    activeEquipBeforeSkillUse(skillUseCharacter, takeSkillPacketArr, usedDiceArr); //스킬 사용시 타입에 해당하는 장비 시전.

                    //skill기반의 takeSkillPacket의 값 얻고 이벤트 보여주기
                    // 활성화 보여주고, 클릭 전 패시브 대상으로 하며

                    int[] tempArr = itemManager.Instance.passiveItemActiveByHover(skillUseCharacter, skillUseIdx, nextDice, 0, -999);

                    for (int preDmgIdx = 0; preDmgIdx < 8; preDmgIdx++) preDamageArr[preDmgIdx] = 0;
                    
                    passiveBeforeCo = StartCoroutine(passiveUpdateBeforClick(takeSkillPacketArr, usedDiceArr, 2));
                    //타겟팅 임시 테스트
                    //yield return new WaitUntil(() => !passiveItemChk);


                    if (!tutorial9BugFix && AdventureManager.Instance.getTutorial() == 9)
                    {
                        tutorial9BugFix = true;
                        TalkManager.Instance.startTalk(42);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                        TalkManager.Instance.setTutorialArrow(12);
                    }


                    bool boomChk = false;
                    chainChk = false;

                    int targetChance = curSkill.getTargetChance();
                    curSkillMyTarget = curSkill.getTargetChance();
                    curSkillMyUseCharacter = skillUseCharacter;
                    if (targetChance < 0) targetChance = myCharacter[skillUseCharacter].getTargetChance(skillUseIdx);

                    for (int i = 0; i < targetChance; i++) { // 해당 스킬이 공격하는 숫자

                        //for hover damage cal
                        for (int preDmgIdx = 0; preDmgIdx < 8; preDmgIdx++)
                        {
                            if (curSkill.getTargetTeam() == 2 && preDmgIdx < 4) continue;
                            if (curSkill.getTargetTeam() == 1 && preDmgIdx >= 4) continue;

                            int[] clickCharacter2 = { preDmgIdx, 0, 0, 0, 0, 0, 0, 0 };
                            sendSkillPacketTemp2 = new SendSkillPacket(skillUseCharacter, myCharacter[skillUseCharacter].getSkillIdx(skillUseIdx), 
                                clickCharacter2, makeDiceArrToMakePacket);
                            takeSkillPacketArr2.Clear();
                            takeSkillPacketArr2 = myCharacter[skillUseCharacter].doSkill(sendSkillPacketTemp2);
                            takeSkillPacketLastFix(skillUseCharacter, takeSkillPacketArr2);

                            //패시브 아이템들이 적용되는 연출 출력
                            StartCoroutine(passiveUpdateBeforClick(takeSkillPacketArr2, usedDiceArr, 0));
                            yield return new WaitUntil(() => !passiveItemChk);
                            passiveUpdateAfterClick(takeSkillPacketArr2, usedDiceArr, false);

                            for (int takeIdx = 0; takeIdx < takeSkillPacketArr2.Count; takeIdx++)
                            {
                                if (takeSkillPacketArr2[takeIdx].getSkillType() == 0 && preDamageArr[preDmgIdx] < takeSkillPacketArr2[takeIdx].getVal())
                                {
                                    preDamageArr[preDmgIdx] = takeSkillPacketArr2[takeIdx].getVal();
                                }
                            }
                        }

                        if (i != 0)
                        {
                            takeSkillPacketArr.Clear(); // 그저 데미지 Text를 보여주기 위한 부분 
                            takeSkillPacketArr = myCharacter[skillUseCharacter].doSkill(sendSkillPacketTemp);
                            takeSkillPacketLastFix(skillUseCharacter, takeSkillPacketArr);
                            activeEquipBeforeSkillUse(skillUseCharacter, takeSkillPacketArr, usedDiceArr); //스킬 사용시 타입에 해당하는 장비 시전.
                            StartCoroutine(passiveUpdateBeforClick(takeSkillPacketArr, usedDiceArr, 1));
                        }
                        boomChk = false;
                        characterTargetIdx = 0;
                        for (int heightIdx = 0; heightIdx < textHeight.Length; heightIdx++) textHeight[heightIdx] = 0;
                        //SendSkillPacket sendSkillPacketTemp = new SendSkillPacket(skillUseCharacter, myCharacter[skillUseCharacter].getSkillIdx(skillUseIdx), clickCharacter, makeDiceArrToMakePacket);
                        if (curSkill.TargetAuto == 0)
                        {
                            yield return new WaitForSeconds(0.5f);
                        }
                        else
                        {
                            setTransBySkillUser(skillUseCharacter);
                            StartCoroutine(clickEnemy_Coroutine(curSkill.getTargetNum(), curSkill.getTargetTeam())); // 클릭 이벤트 시작
                            yield return new WaitUntil(() => (characterTargetIdx == curSkill.getTargetNum())); //필요한 캐릭터만큼 클릭된 경우 click 이벤트 종료!
                            if (passiveBeforeCo != null)
                            {
                                StopCoroutine(passiveBeforeCo);
                            }

                            //int[] tempArr = itemManager.Instance.passiveItemActiveByHover(skillUseCharacter, skillUseIdx, nextDice, 0, -999);
                            upDownManager.Instance.printHoverPassive(tempArr, 0);
                        }
                        
                        //passive eff delete, and , hover eff stop
                        if (passiveBeforeCo != null)
                        {
                            StopCoroutine(passiveBeforeCo);
                        }
                        targetHoverChk = false;

                        TalkManager.Instance.resetTutorialArrow();
                        characterTargetIdx = -999;

                        //실제 스킬에 대한 공격용 Packet 생성
                        sendSkillPacketTemp.addClickCharacter(clickCharacter);
                        takeSkillPacketArr.Clear();
                        takeSkillPacketArr = myCharacter[skillUseCharacter].doSkill(sendSkillPacketTemp);
                        takeSkillPacketLastFix(skillUseCharacter, takeSkillPacketArr);
                        
                        StartCoroutine(passiveUpdateBeforClick(takeSkillPacketArr, usedDiceArr, 0));
                        yield return new WaitUntil(() => !passiveItemChk);
                        passiveUpdateAfterClick(takeSkillPacketArr, usedDiceArr, true);
                        attackAddBySpeed(myCharacter[skillUseCharacter], takeSkillPacketArr);


                        int tempTargetIdx;
                        int lastAtk = skillUseCharacter;
                        int lastDead = -1;

                        //만들어진 상호작용 Queue를 기반으로 전투 진행
                        for (int takeSkillArrIdx = 0; takeSkillArrIdx < takeSkillPacketArr.Count; takeSkillArrIdx++)
                        {
                            tempTargetIdx = takeSkillPacketArr[takeSkillArrIdx].getTargetIdx();
                            if (tempTargetIdx < 4) //아군 대상으로 스킬이 들어온 경우
                            {
                                if (myCharacter[tempTargetIdx] != null && myCharacter[tempTargetIdx].getCurState() == 0) //대상 존재시 damage text 출력
                                {
                                    int skillResult = myCharacter[tempTargetIdx].TakeSkillPacket(takeSkillPacketArr[takeSkillArrIdx]);
                                    skillResultQueueForAnim.Enqueue(skillResult);
                                    if (skillResult == 1 && winningCheck() > 0) {  lastDead = tempTargetIdx; }
                                }
                                else
                                {
                                    skillResultQueueForAnim.Enqueue(-1); //해당 스킬 결과에 대해서는 처리 하지 않음.
                                }
                            }
                            else // 적군 대상으로 스킬이 들어온 경우
                            {
                                if (enemyCharacter[tempTargetIdx - 4] != null && enemyCharacter[tempTargetIdx - 4].getCurState() == 0) //대상 존재시 damage text 출력
                                {
                                    int skillResult = enemyCharacter[tempTargetIdx - 4].TakeSkillPacket(takeSkillPacketArr[takeSkillArrIdx]);
                                    skillResultQueueForAnim.Enqueue(skillResult);
                                    if (skillResult == 1 && winningCheck() > 0) { lastDead = tempTargetIdx; }
                                }
                                else
                                {
                                    skillResultQueueForAnim.Enqueue(-1); //해당 스킬 결과에 대해서는 처리 하지 않음.
                                }
                            }
                        }
                        
                        battleHitAnimEndChk = true;
                        StartCoroutine(battleHitAnim(lastAtk, lastDead, myCharacter[skillUseCharacter].getDestiny().getSkillMotion(skillUseIdx), curSkill));
                        yield return new WaitUntil(() => !battleHitAnimEndChk);
                        for(int animInitIdx =0;animInitIdx<4;animInitIdx++) myCharacterObjUI[animInitIdx].GetComponent<SpriteRenderer>().enabled = true;
                        initTransBySkillUser();

                        if (chainChk)
                        {
                            chainChk = false;
                            SoundManager_Sfx.Instance.playSound(74);
                        }

                        
                        skillAnimationControl(true, 3, i, curSkill, skillUseCharacter, -999, skillUseIdx);//타겟팅 전 애니메이션 실행
                        yield return new WaitUntil(() => myCharacterAtkReady[skillUseCharacter] == 0);
                        upDownManager.Instance.hoverOutTarget();
                        
                        if (winningCheck() != 0) //게임이 승리하여 공격할 적이 더이상 없는 경우
                        {
                            setBattleFontSize(0, 0);
                            break;
                        }

                        if (i + 1 < targetChance)
                        { //공격 후에 공격기회가 더 남았으면 다시 뒤로 땡기기
                            if (curSkill.getTargetTeam() == 2)
                            {
                                skillAnimationControl(true, 1, 0, curSkill, skillUseCharacter, -999, skillUseIdx);//타겟팅 전 애니메이션 실행
                                yield return new WaitUntil(() => myCharacterAtkReady[skillUseCharacter] == 2);
                            }
                        }

                        setBattleFontSize(0, 0);
                        if (curSkill.TargetAuto == 0)
                        {
                            yield return new WaitForSeconds(0.5f);
                        }
                        initTextHeight();
                        sendSkillPacketTemp.addChanceNum();
                    }
                    setSkillCoolTime(true, nextSkill);

                    for (int i = 0; i < 4; i++)
                    {
                        if (myDiceTake[i] == nextSkill)
                        {
                            myDiceChange(i, 0, -999);
                            myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                            diceUIChk[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                            setLineConnect(i, -1);
                            //if (i != 3) diceUIChain[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                        }
                    }
                    drawDiceSkillForTarget(1);
                    updateMyDiceUI();
                    upDownManager.Instance.resetPassiveItemEff();
                    //
                    nextSkill = 0;

                }
                curSkill = null;
                nextDice++;
            }
            yield return new WaitForSeconds(1.0f);
            nextDice = 0;

            //적군 스킬 자동 사용
            while (nextDice < 4)
            {
                if (winningCheck() != 0) break;
                if (enemyDiceTake[nextDice] != -999)
                {   //주사위 가장 앞에 있는 주사위 클릭을 위해 받아오고 click 기다리기
                    //diceArrow[nextDice + 4].GetComponent<Animator>().Play("yesArrow");
                    //diceArrowAnimationControl(nextDice + 4, true);
                    fireMove(nextDice + 4);

                    nextSkill = enemyDiceTake[nextDice];
                    battleAlphaControl_My(-1);
                    battleAlphaControl_Enemy(nextSkill);
                    
                    //스킬이 사용 코드 적히는 부분
                    int skillUseCharacter = nextSkill / 10;
                    int skillUseIdx = nextSkill % 10;
                    Skill curSkill = enemyCharacter[skillUseCharacter].skillUse(skillUseIdx); //사용하는 스킬에 대한 정보를 받아온다.
                    setTransBySkillUser(skillUseCharacter + 4);
                    if (curSkill.getTargetTeam() == 2)
                    {
                        skillAnimationControl(false, 1, 0, curSkill, skillUseCharacter, -999, skillUseIdx);//타겟팅 전 애니메이션 실행
                        yield return new WaitUntil(() => enemyCharacterAtkReady[skillUseCharacter] == 2);
                    }
                    //// 공격 전 장비 버프 관련
                    for (int i = 0; i < clickCharacter.Length; i++)
                    { //모든 클릭된 캐릭터 초기화
                        clickCharacter[i] = -999;
                    }
                    makeEnemyDice_BattlePhase(nextDice, nextDice + curSkill.getNeedDiceNum());
                    sendSkillPacketTemp = new SendSkillPacket(skillUseCharacter, enemyCharacter[skillUseCharacter].getSkillIdx(skillUseIdx), clickCharacter, makeDiceArrToMakePacket);
                    takeSkillPacketArr.Clear();
                    takeSkillPacketArr = enemyCharacter[skillUseCharacter].doSkill(sendSkillPacketTemp);
                    takeSkillPacketLastFix(skillUseCharacter, takeSkillPacketArr);
                    activeEquipBeforeSkillUse(skillUseCharacter + 4, takeSkillPacketArr, makeDiceArrToMakePacket); //스킬 사용시 타입에 해당하는 장비 시전.
                    
                    ////
                    yield return new WaitForSeconds(0.2f);

                    bool boomChk = false;
                    chainChk = false;

                    int targetChance = curSkill.getTargetChance();
                    if (targetChance < 0) targetChance = enemyCharacter[skillUseCharacter].getTargetChance(skillUseIdx);

                    for (int i = 0; i < targetChance; i++)
                    { // 해당 스킬이 공격하는 숫자


                        makeEnemyClick(curSkill.getTargetNum(), curSkill.getTargetTeam()); // 적군의 공격 대상 만들기

                        //스킬에 대한 공격용 Packet 생성
                        makeEnemyDice_BattlePhase(nextDice, nextDice + curSkill.getNeedDiceNum());
                        sendSkillPacketTemp = new SendSkillPacket(skillUseCharacter, enemyCharacter[skillUseCharacter].getSkillIdx(skillUseIdx), clickCharacter, makeDiceArrToMakePacket);

                        takeSkillPacketArr.Clear();
                        takeSkillPacketArr = enemyCharacter[skillUseCharacter].doSkill(sendSkillPacketTemp);

                        attackAddBySpeed(enemyCharacter[skillUseCharacter], takeSkillPacketArr);

                        int tempTargetIdx;
                        for (int takeSkillArrIdx = 0; takeSkillArrIdx < takeSkillPacketArr.Count; takeSkillArrIdx++)
                        {

                            tempTargetIdx = takeSkillPacketArr[takeSkillArrIdx].getTargetIdx();

                            if (tempTargetIdx < 4) //아군 대상으로 스킬이 들어온 경우
                            {
                                if (myCharacter[tempTargetIdx] != null && myCharacter[tempTargetIdx].getCurState() == 0) //대상 존재시 damage text 출력
                                {
                                    int skillResult = myCharacter[tempTargetIdx].TakeSkillPacket(takeSkillPacketArr[takeSkillArrIdx]);
                                    skillResultQueueForAnim.Enqueue(skillResult);
                                }
                                else
                                {
                                    skillResultQueueForAnim.Enqueue(-1);
                                }
                            }
                            else // 적군 대상으로 스킬이 들어온 경우
                            {
                                if (enemyCharacter[tempTargetIdx - 4] != null && enemyCharacter[tempTargetIdx - 4].getCurState() == 0) //대상 존재시 damage text 출력
                                {
                                    int skillResult = enemyCharacter[tempTargetIdx - 4].TakeSkillPacket(takeSkillPacketArr[takeSkillArrIdx]);
                                    skillResultQueueForAnim.Enqueue(skillResult);
                                }
                                else
                                {
                                    skillResultQueueForAnim.Enqueue(-1); //해당 스킬 결과에 대해서는 처리 하지 않음.
                                }

                            }

                        }

                        battleHitAnimEndChk = true;
                        StartCoroutine(battleHitAnim(-1, -1, 0, curSkill));
                        yield return new WaitUntil(() => !battleHitAnimEndChk);
                        initTransBySkillUser();

                        if (chainChk)
                        {
                            chainChk = false;
                            SoundManager_Sfx.Instance.playSound(74);
                        }

                        skillAnimationControl(false, 3, i, curSkill, skillUseCharacter, -999, skillUseIdx);//타겟팅 전 애니메이션 실행
                        yield return new WaitUntil(() => enemyCharacterAtkReady[skillUseCharacter] == 0);

                        //공격할 아군이 더 남아있지 않으면 종료
                        if (winningCheck() != 0) break;

                        if (i + 1 < targetChance)
                        { //공격 후에 공격기회가 더 남았으면 다시 뒤로 땡기기
                            yield return new WaitForSeconds(0.2f);
                            if (curSkill.getTargetTeam() == 2) { 
                                skillAnimationControl(false, 1, 0, curSkill, skillUseCharacter, -999, skillUseIdx);//타겟팅 전 애니메이션 실행
                            yield return new WaitUntil(() => enemyCharacterAtkReady[skillUseCharacter] == 2);
                            }
                        }
                        initTextHeight();
                        
                    }
                    setSkillCoolTime(false, nextSkill);
                    //diceArrowAnimationControl(nextDice + 4, false);
                    for (int i = 0; i < 4; i++)
                    {
                        if (enemyDiceTake[i] == nextSkill)
                        {
                            enemyDiceChange(i, -999);
                            enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
                            /*if (i != 3)
                            {
                                Debug.Log("chain delete " + i.ToString());
                                diceUIChain[i + 3].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                            }*/

                        }
                    }
                    updateEnemyDiceUI();
                    battleAlphaControl_Enemy(-1);
                    //
                    nextSkill = 0;
                    yield return new WaitForSeconds(1.0f);
                }
                nextDice++;
            }
            fireMove(-999);
            for (int i=0;i<8;i++) //독 등 특수 상태에 따른 데미지
            {
                if (specialStateWork(i) >= 0) //상태 이상이 있다면
                {
                    updateHp();
                    yield return new WaitForSeconds(1.0f);
                }
            }

            for (int i = 0; i < 4; i++)
            {
                myDiceChange(i, 0, -999);
                myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
                diceUIChk[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                setLineConnect(i, -1);
                if (i != 3) diceUIChain[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");

                enemyDiceChange(i, -999);
                enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
                diceUIChk[i + 4].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                setLineConnect(i+4, -1);
                if (i + 3 != 6) diceUIChain[i + 3].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }
            nextDice = 0;
            //배틀 끝나서 모두 사용됨.
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    mySkillUsed[i, j] = false;
                    enemySkillUsed[i, j] = false;
                }
            }
            curPhase = 6;
        }

    }

    public void click_BattleSkill_dice(int input)
    {
        if (input < 4)
        {
            clickDice_battlePhase = myDiceTake[input];
        }
        else
        {
            clickDice_battlePhase = enemyDiceTake[input - 4];
        }

    }

    // Character Battle End (Phase 5 - true battle phase)//////

    // End Phase Start(phase 6 - check game finish)//

    private int winningCheck()
    {

        if ((myCharacter[0] == null || myCharacter[0].getCurState() == 2) &&
            (myCharacter[1] == null || myCharacter[1].getCurState() == 2) &&
            (myCharacter[2] == null || myCharacter[2].getCurState() == 2) &&
            (myCharacter[3] == null || myCharacter[3].getCurState() == 2))
        {
            return 2;
        }
        //적군 전멸
        else if ((enemyCharacter[0] == null || enemyCharacter[0].getCurState() == 2) &&
            (enemyCharacter[1] == null || enemyCharacter[1].getCurState() == 2) &&
            (enemyCharacter[2] == null || enemyCharacter[2].getCurState() == 2) &&
            (enemyCharacter[3] == null || enemyCharacter[3].getCurState() == 2))
        {
            return 1;
        }
        return 0;
    }

    private void makeRandomResult()
    {
        if (bossResult == 1)
        {
            Item[] itemArrTemp = itemManager.Instance.get3RandomSpecialItemByChapter();//itemManager.Instance.get3RandomItemByChapter();
            resultItem[0] = itemArrTemp[0]; resultItem[1] = itemArrTemp[1]; resultItem[2] = itemArrTemp[2];
            resultItemTypeObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_" + typeArr[resultItem[0].getType()]);
            resultItemTypeObj[1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_" + typeArr[resultItem[1].getType()]);
            resultItemTypeObj[2].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_" + typeArr[resultItem[2].getType()]);
            /*
            for (int i = 0; i < 3; i++) {
                resultPower[i] = 9999;
                resultItemTypeObj[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_Destiny Change");
            }
            int resultPowerLen = resultPowerNameArr.Length;
            resultPower[0] = Random.Range(0,resultPowerLen);
            resultPower[1] = Random.Range(0, resultPowerLen - 1);
            if (resultPower[1] >= resultPower[0]) resultPower[1] += 1;
            resultPower[2] = Random.Range(0, resultPowerLen - 2);
            if (resultPower[2] >= resultPower[0] && resultPower[2] + 1 >= resultPower[1]) resultPower[2] += 2;
            else if (resultPower[2] >= resultPower[1] && resultPower[2] + 1 >= resultPower[0]) resultPower[2] += 2;
            else if (resultPower[2] >= resultPower[0] && resultPower[2]  >= resultPower[1]) resultPower[2] += 2;
            else if (resultPower[2] >= resultPower[0] && resultPower[2] + 1 < resultPower[1]) resultPower[2] += 1;
            else if (resultPower[2] >= resultPower[1] && resultPower[2] + 1 < resultPower[0]) resultPower[2] += 1;
            */
            return;
        }
        Item[] itemArr = itemManager.Instance.get3RandomItemByChapter();

        resultItem[0] = itemArr[0]; resultItem[1] = itemArr[1]; resultItem[2] = itemArr[2];
        resultItemTypeObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_" + typeArr[resultItem[0].getType()]);
        resultItemTypeObj[1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_" + typeArr[resultItem[1].getType()]);
        resultItemTypeObj[2].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_" + typeArr[resultItem[2].getType()]);

    }
    string[] typeArr = { "consume", "dice", "equip", "passive", "destiny" };
    int[] typeArr2 = { 78, 79, 80, 81, 82 };
    private string getAddPowerResultText(int idx)
    {
        if (idx == 0) return AdventureManager.Instance.getAtkMaxVal().ToString() + ")";
        if (idx == 1) return AdventureManager.Instance.getMagMaxVal().ToString() + ")";
        if (idx == 2) return AdventureManager.Instance.getSpdMaxVal().ToString() + ")";
        if (idx == 3) return AdventureManager.Instance.getArmorMaxVal().ToString() + ")";
        if (idx == 4) return itemManager.Instance.getItemMaxNum().ToString() + ")";
        return "0)";
    }
    private void printRandomResult(int i, bool pointOn, int effOpt)
    {
        resultEff[i].transform.position = new Vector3(100f * i - 100f, 0f, 0f);
        resultItemTypeObj[i].transform.position = new Vector3(100f * i - 100, 300f, 0f);
        resultEff[i].GetComponent<Animator>().Play("Eff" + effOpt.ToString(), -1, 0f) ;
        /*
        if (bossResult == 1)
        {
            for (int j = 0; j < 3; j++)
            {
                resultObj[j, 0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/battleResultUI/140/spr_selectUI_board_" + "4" + "_140");
                resultObj[j, 1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/townImage/spr_Destiny Change");
                resultObj[j, 2].GetComponent<TextMeshPro>().text = TalkManager.Instance.getDesc(resultPowerNameArr[resultPower[j]]);
                resultObj[j, 3].GetComponent<TextMeshPro>().text = TalkManager.Instance.getDesc(resultPowerDescArr[resultPower[j]]) + getAddPowerResultText(resultPower[j]);
            }
            return;
        }
        else
        {*/
            //if (pointOn) resultObj[i, 0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/battleResultUI/spr_selectUI_board");
            //else
            {
                resultObj[i, 0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/battleResultUI/140/spr_selectUI_board_" + resultItem[i].getRare() + "_140");
            }

            resultObj[i, 1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/itemSprite/" + typeArr[resultItem[i].getType()] + "ItemSprite/spr_item_" + typeArr[resultItem[i].getType()] + "_" + resultItem[i].getItemName());
            resultObj[i, 2].GetComponent<TextMeshPro>().text = resultItem[i].getItemName();
            
        if(jsonDataManager.Instance.getItemMeet(resultItem[i].getType(), resultItem[i].getIdx()) == 0)
        {
            resultNewMark[i].sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_newMark");
        }
        else
        {
            resultNewMark[i].sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }

            if (typeArr2[resultItem[i].getType()] < 3){
                resultObj[i, 3].GetComponent<TextMeshPro>().text = "<size=80>- " + TalkManager.Instance.getDesc(typeArr2[0]) + " -</size>" + "\n\n" + resultItem[i].getContent(0);
            }
            else if (typeArr2[resultItem[i].getType()] == 3){
                resultObj[i, 3].GetComponent<TextMeshPro>().text = "<size=80>- " + TalkManager.Instance.getDesc(typeArr2[3]) + " -</size>" + "\n\n" + resultItem[i].getContent(0);
            }
            else{
                resultObj[i, 3].GetComponent<TextMeshPro>().text = "<size=80>- " + TalkManager.Instance.getDesc(typeArr2[resultItem[i].getType()]) + " -</size>" + "\n\n" + resultItem[i].getContent(0);
            }
        //}
    }
    public void pointEnterRandomResult(int i) { 
        resultObj[i, 0].GetComponent<SpriteRenderer>().material.SetFloat("_Radius", 1f);
        ToolBarManager.Instance.setToolBar(resultItem[i]);
    }
    // printRandomResult(i, true);}
    public void pointExitRandomResult(int i) {
        resultObj[i, 0].GetComponent<SpriteRenderer>().material.SetFloat("_Radius", 0f);
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    //printRandomResult(i, false); }

    bool bosang_click = false;

    [SerializeField]
    public GameObject infoBtn;

    private IEnumerator endPhase()
    {
        initTransBySkillUser();

        for (int i=0;i<4;i++)
        {
            myDiceTake[i] = -999;
            enemyDiceTake[i] = -999;
        }
        updateMyDiceUI();
        updateEnemyDiceUI();

        battleBagBtn.GetComponent<CircleCollider2D>().enabled = true;
        yield return new WaitForSeconds(0.2f);
        int result = winningCheck();
        //tutorial용 전투 종료 확인

        //아군 전멸
        if (result == 2 || giveUpChk)
        {
            infoBtn.GetComponent<BoxCollider2D>().enabled = false;
            upDownManager.Instance.changeOption(1, false);
            itemManager.Instance.endOfBattlePhase();
            //AdventureManager.Instance.loseGame();
            if (!giveUpChk)
            {
                TalkManager.Instance.setDescClickLock(false);
                TalkManager.Instance.setLostChk(true);
                TalkManager.Instance.setDescIdx(126);
                CameraManager.Instance.resultScreenActive(0, AdventureManager.Instance.getStageDepthMax());
            }
            getLoseChk = true;
            yield return new WaitUntil(() => !(CameraManager.Instance.getLoseScreenActive()));
            getLoseChk = false;
            TalkManager.Instance.setLostChk(false);
            TalkManager.Instance.setDescString("");
            //CameraManager.Instance.loseScreenUnActive();
            initSkillCoolTime();
            AdventureManager.Instance.exitBattleCanvas(false); // 게임이 오버되었음을 전달

            

            for (int i = 0; i < 4; i++)
            {
                enemyDiceState[i] = 0;
                enemyDiceStateAnim[i].Play("0", -1, 0f);
                myDiceState[i] = 0;
                myDiceStateAnim[i].Play("0", -1, 0f);
            }


            adventureStartChk = false;
            curPhase = 0;

        }
        //적군 전멸
        else if (result == 1)
        {
            
            infoBtn.GetComponent<BoxCollider2D>().enabled = false;

            if (AdventureManager.Instance.getTutorial() == 17) //만약 튜토리얼 중인경우 7번 대화(마녀의 운명 마법 사용)
            {
                TalkManager.Instance.startTalk(9);
                yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
            }
            if (bossPhase == 101 ) //만약 튜토리얼 중인경우 7번 대화(마녀의 운명 마법 사용)
            {
                TalkManager.Instance.startTalk(12);
                yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                bossPhase = 0;
            }
            if(bossPhase == 102 ) //bard 이긴경우.
            {
                if (jsonDataManager.Instance.getChapterRead(1, 2) == 0) {

                    TalkManager.Instance.startTalk(65);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    bosang_click = false;
                }
                bossPhase = 0;
            }
            if (bossPhase == 104) //ail을 이긴경우.
            {
                if (jsonDataManager.Instance.getChapterRead(3, 2) == 0)
                {
                    TalkManager.Instance.startTalk(89);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    bosang_click = false;
                }
                bossPhase = 0;
            }
            if (bossPhase == 109) //greret을 이긴경우.
            {
                if (jsonDataManager.Instance.getChapterRead(4, 2) == 0)
                {
                    TalkManager.Instance.startTalk(102);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    bosang_click = false;
                }
                bossPhase = 0;
            }
            if (bossPhase == 108) //greret을 이긴경우.
            {
                if (jsonDataManager.Instance.getChapterRead(5, 2) == 0)
                {
                    TalkManager.Instance.startTalk(116);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    bosang_click = false;
                }
                bossPhase = 0;
            }
            if (bossPhase == 112) //grin을 이긴경우.
            {
                AdventureManager.Instance.giveUpBtnAble(false);
                upDownManager.Instance.changeOption(1, false);

                SoundManager_Main.Instance.stopSound(44);
                endingManager.Instance.setEndingType(false); //ending chk
                if (jsonDataManager.Instance.getWitchMeet() == 3)
                {
                    jsonDataManager.Instance.setWitchMeet(4);
                    TalkManager.Instance.startTalk(136);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                }

                endingManager.Instance.setEndingSelect(false);
                endingManager.Instance.onOffEndingSelect(true);
                //ending 선택 - selectEndlingType(bool sel) 함수 사용
                yield return new WaitUntil(() => endingManager.Instance.getEndingSelect());
                upDownManager.Instance.setUpperBarLock(true); //아이템 창 활성화
                if (!endingManager.Instance.getEndingType())
                { //bad ending
                    TalkManager.Instance.startTalk(137);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                }
                else //harfy or happy ending
                {
                    endingManager.Instance.setRockDropState(0);
                    endingManager.Instance.endingPhase1(0);
                    CameraManager.Instance.updateInitPosition(new Vector3(2500f, 0f, 0f));
                    
                    TalkManager.Instance.startTalk(139);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());

                    endingManager.Instance.endingPhase1(3); //하피가 grin을 데려감.

                    endingManager.Instance.setEndingTiming(false);
                    //harfy가 grin 대려가는 것+ 연출용 화면을 위한 camera 이동 필요
                    yield return new WaitUntil(() => endingManager.Instance.getEndingTiming());

                    yield return new WaitForSeconds(2f);
                    endingManager.Instance.setRockDropState(2);

                    TalkManager.Instance.startTalk(140);
                    yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    

                    FadeUIScript2.fadeIn();
                    endingManager.Instance.endingPhase2(2);
                    CameraManager.Instance.startZoom(54f, 1f);
                    CameraManager.Instance.stopZoom();
                    CameraManager.Instance.moveStart(new Vector3(2460f, -20f, CameraManager.Instance.cameraPointZ()), 1);
                    yield return new WaitForSeconds(3f);
                    
                    endingManager.Instance.endingPhase2(3);
                    yield return new WaitForSeconds(2f);

                    CameraManager.Instance.startZoom(108f, 1f);
                    CameraManager.Instance.moveStart(new Vector3(2500f, 0f, CameraManager.Instance.cameraPointZ()), 1);
                    yield return new WaitForSeconds(1.5f);

                    endingManager.Instance.endingPhase2(4);

                    yield return new WaitForSeconds(0.5f);

                    endingManager.Instance.endingPhase2(5);

                    SoundManager_Sfx.Instance.playSound(43);

                    endingManager.Instance.setEndingTiming(false);
                    //harfy가 grin을 데리고 아예 화면 밖으로 나간다.
                    yield return new WaitUntil(() => endingManager.Instance.getEndingTiming());
                    yield return new WaitForSeconds(1f);
                    endingManager.Instance.setRockDropState(0);

                    yield return new WaitForSeconds(3f);
                    
                    endingManager.Instance.endingPhase2(6);
                }

                AdventureManager.Instance.giveUpBtnAble(true);

                bosang_click = false;
                bossPhase = 0;
            }
            if (bossPhase == 0)
            {
                //최종 챕터에서 설득하는 씬을 위한 대화들
                {
                    if (jsonDataManager.Instance.getLastMeet() == 1 && lastMeet == 1) //최종 챕터 대화를 위한 부분
                    {
                        jsonDataManager.Instance.setLastMeet(2);
                        TalkManager.Instance.startTalk(127);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    else if (jsonDataManager.Instance.getLastMeet() == 2 && lastMeet == 2) //최종 챕터 대화를 위한 부분
                    {
                        jsonDataManager.Instance.setLastMeet(3);
                        TalkManager.Instance.startTalk(128);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    else if (jsonDataManager.Instance.getLastMeet() == 3 && lastMeet == 3) //최종 챕터 대화를 위한 부분
                    {
                        jsonDataManager.Instance.setLastMeet(4);
                        TalkManager.Instance.startTalk(129);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    else if (jsonDataManager.Instance.getLastMeet() == 4 && lastMeet == 4) //최종 챕터 대화를 위한 부분
                    {
                        jsonDataManager.Instance.setLastMeet(5);
                        TalkManager.Instance.startTalk(130);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    else if (jsonDataManager.Instance.getLastMeet() == 5 && lastMeet == 5) //최종 챕터 대화를 위한 부분
                    {
                        jsonDataManager.Instance.setLastMeet(6);
                        TalkManager.Instance.startTalk(131);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    else if (jsonDataManager.Instance.getLastMeet() == 6 && lastMeet == 6) //최종 챕터 대화를 위한 부분
                    {
                        jsonDataManager.Instance.setLastMeet(7);
                        TalkManager.Instance.startTalk(132);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                }


                upDownManager.Instance.changeOption(1, false);

                for (int i = 0; i < 4; i++)
                {
                    myHpUI[i].GetComponent<TextMeshPro>().text = "";
                    enemyHpUI[i].GetComponent<TextMeshPro>().text = "";
                }

                characterInfoOpenAble = false;
                //bosang_click = true;
                if (bosang_click == true)
                {
                    if (AdventureManager.Instance.getTutorial() != 10)
                    {
                        rerollCount = 0;
                        hoverOutReroll();
                        itemManager.Instance.endOfBattlePhase();
                        TalkManager.Instance.setDescClickLock(true);
                        TalkManager.Instance.setDescIdx(92);
                        //랜덤 아이템 배정하고 출력
                        makeRandomResult();
                        resultItemTemp = 0.0f;
                        resultItemPopChk = true;
                        resultItemPopChk_2 = true;
                        clickItemNotGetNoButton();
                        resultObj_all.transform.position = new Vector3(0f, 0f, resultObj_all.transform.position.z);
                        resultObj_all.GetComponent<Animator>().Play("Change", -1, 0f);
                        yield return new WaitUntil(() => !resultItemPopChk); // 튀어오른 아이템이 0에 도달시
                        for (int i = 0; i < 3; i++) printRandomResult(i, false, 0); //eff 시작

                        yield return new WaitForSeconds(0.25f); //effect 끝날때까지 대기
                        resultItemPopChk_2 = false;
                        for (int i = 0; i < 3; i++) resultObj[i, 0].transform.position = new Vector3(-100 + 100f * i, 0f, resultObj_all.transform.position.z);
                        if (bossResult == 0)
                        {
                            rerollButton.transform.position = new Vector3(165f, -56f, rerollButton.transform.position.z);
                        }
                        itemNotGetButton.transform.position = new Vector3(165f, -26f, rerollButton.transform.position.z);

                        if (AdventureManager.Instance.getTutorial() == 17)
                        {
                            //TalkManager.Instance.startTalk(48);
                            //yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                            AdventureManager.Instance.setTutorial(18);
                        }


                    }
                    else if (AdventureManager.Instance.getTutorial() == 10) //만약 튜토리얼 중인경우 7번 대화(마녀의 운명 마법 사용)
                    {
                        AdventureManager.Instance.setTutorial(11);
                        bosang_click = false;
                    }
                }
                
  

                setCurClickSkill(-1);
                deleteSkillCommand();

                //정면 보는 마녀


                updateMoveUI(0);


                yield return new WaitUntil(() => !bosang_click);
                clickItemNotGetNoButton();
                if (!randomResultManager.Instance.getActive())
                {
                    TalkManager.Instance.setDescIdx(0);
                }
                else
                {
                    TalkManager.Instance.setDescIdx(319);
                }
                TalkManager.Instance.setDescClickLock(false);
                for (int i = 0; i < 3; i++)
                {
                    resultItemTypeObj[i].transform.position = new Vector3(100f * i - 100f, 300f, 0f);//eff 삭제
                    resultObj[i, 0].transform.position = new Vector3(-100 + 100f * i, 300f,0f);
                    resultEff[i].transform.position = new Vector3(100f * i - 100f, 300f, 0f);//eff 삭제
                }
                rerollButton.transform.position = new Vector3(0f, 300f, 0f);
                itemNotGetButton.transform.position = new Vector3(0f, 330f, 0f);
                for (int characterIdx=0;characterIdx<4;characterIdx++)
                {
                    deadEventObj[characterIdx].GetComponent<DeadCharacterMove>().initMode();
                }
                CharacterManager.Instance.character_reset();
                bool reviveChk = false;
                for (int i = 0; i < 4; i++) //캐릭터 원래 위치에 character 넣기
                {
                    if (!reviveChk && myCharacter[i] != null && myCharacter[i].getReviveUnit() && myCharacter[i].getCurState() != 0)
                    { //만약 부활캐릭터이면서 해당 캐릭터가 죽은 경우
                        myCharacter[i].setHp(1);
                        myCharacter[i].setCurState(0);
                        reviveChk = true; //부활 캐릭터는 1명만
                    }

                    if (myCharacter[i] == null || myCharacter[i].getCurState() != 0) continue;
                    if (myCharacter[i].getCharacter_battle().getOriginIdx() >= 0 && myCharacter[i].getCharacter_battle().getOriginIdx() <= 3)
                    {
                        CharacterManager.Instance.character_battleEnd_deepCopy(myCharacter[i].getCharacter_battle().getOriginIdx(), myCharacter[i]);
                    }
                }

                while (!AdventureManager.Instance.exitBattleCanvas(true))
                {
                    yield return new WaitForSeconds(0.5f);
                }
                initSkillCoolTime();
                characterInfoOpenAble = true;
                for (int i = 0; i < 4; i++)
                {
                    enemyDiceState[i] = 0;
                    enemyDiceStateAnim[i].Play("0", -1, 0f);
                    myDiceState[i] = 0;
                    myDiceStateAnim[i].Play("0", -1, 0f);
                }
                curPhase = 0;
            }
            else //phase가 더있는 경우,
            {
                hoverOutCharacter(4);
                if (bossPhase == 100) //안경 선배가 보스고 1페이즈 인경우
                {
                    
                    if (jsonDataManager.Instance.getChapterRead(0, 2) == 0)
                    {
                        TalkManager.Instance.startTalk(22);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    bossPhase = 0; //보스 페이즈를 0으로 변경
                    setEnemyCharacter(0, 10013);
                }
                else if (bossPhase == 103) //그레이스가 보스고 1페이즈 인경우
                {
                    if (jsonDataManager.Instance.getChapterRead(2, 2) == 0)
                    {
                        TalkManager.Instance.startTalk(74);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    bossPhase = 0; //보스 페이즈를 0으로 변경


                    for (int i = 0; i < 4; i++)
                    {
                        CharacterManager.Instance.emptyEnemyCharacter(i);
                    }

                    CharacterManager.Instance.setCharacter(0, 10046); //캐릭터 세팅
                    CharacterManager.Instance.setCharacter(1, 10045); //캐릭터 세팅
                    CharacterManager.Instance.setCharacter(2, 10047); //캐릭터 세팅
                    CharacterManager.Instance.setCharacter(3, 10048); //캐릭터 세팅
                    yield return new WaitForSeconds(0.2f);
                    for (int placeIdx = 0; placeIdx < 4; placeIdx++)
                    {
                        CharacterManager.Instance.character_deepCopy(ref enemyCharacter[placeIdx], CharacterManager.Instance.getCharacter(false, placeIdx));
                        enemyDice[placeIdx] = new Dice();
                        enemyDiceUI[placeIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");

                        if (jsonDataManager.Instance.getChapterRead(2, 2) == 0)
                        {
                            enemyCharacterObjUIAnim[placeIdx].runtimeAnimatorController = graceAnimator[placeIdx + 1];//enemyCharacter[placeIdx].getAnimator(false);
                        }
                        else
                        {
                            enemyCharacterObjUIAnim[placeIdx].runtimeAnimatorController = graceAnimatorPixel[placeIdx + 1];//enemyCharacter[placeIdx].getAnimator(false);
                        }
                        if (placeIdx != 1)
                        {
                            enemyCharacterShadowObjUI[placeIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
                        }
                        yield return new WaitForSeconds(0.2f);
                    }
                }
                else if (bossPhase == 105) //오디 1phase 종료
                {

                    if (jsonDataManager.Instance.getChapterRead(4, 2) == 0)
                    {
                        TalkManager.Instance.startTalk(101);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                    }
                    bossPhase = 109; //보스 페이즈를 0으로 변경
                    setEnemyCharacter(1, 10071);
                    enemyCharacterObjUIAnim[1].Play("Create", -1, 0f);
                }
                else if (bossPhase == 106)
                {
                    enemyCharacterObjUIAnim[0].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10079);
                    enemyCharacterObjUIAnim[2].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10079);
                    enemyCharacterObjUIAnim[3].runtimeAnimatorController = CharacterManager.Instance.getPixelAnimator(10079);
                    enemyCharacterObjUIAnim[0].Play("Empty", -1, 0f);
                    enemyCharacterObjUIAnim[2].Play("Empty", -1, 0f);
                    enemyCharacterObjUIAnim[3].Play("Empty", -1, 0f);
                    if (jsonDataManager.Instance.getChapterRead(5, 2) == 0)
                    {
                        TalkManager.Instance.startTalk(114);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                        FadeUIScript2.fadeIn();
                        for (int i = 0; i < 4; i++)
                        {
                            setEnemyCharacter(i, 10079);
                        }
                    }
                    else
                    {
                        
                        for (int i = 0; i < 4; i++)
                        {
                            setEnemyCharacter(i, 10079);
                            enemyCharacterObjUIAnim[2].Play("Create", -1, 0f);
                        }
                    }
                    bossPhase = 107;
                }
                else if(bossPhase == 107)
                {
                    if (jsonDataManager.Instance.getChapterRead(5, 2) == 0)
                    {
                        TalkManager.Instance.startTalk(115);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                       
                        FadeUIScript2.fadeIn();
                        for (int i = 0; i < 4; i++)
                        {
                            enemyCharacterObjUIAnim[i].Play("Empty", -1, 0f);
                            CharacterManager.Instance.emptyEnemyCharacter(i);
                        }
                        setEnemyCharacter(2, 10080);
                        updateBattleBackground("greretBoss_1");
                    }
                    else
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            enemyCharacterObjUIAnim[i].Play("Empty", -1, 0f);
                            CharacterManager.Instance.emptyEnemyCharacter(i);
                        }
                        FadeUIScript2.fadeIn();
                        updateBattleBackground("greretBoss_1");
                        setEnemyCharacter(2, 10080);
                        enemyCharacterObjUIAnim[2].Play("GreretCreate", -1, 0f);
                    }
                    SoundManager_Main.Instance.playSound(41);
                    SoundManager_Main.Instance.stopSound(40);
                    bossPhase = 108;
                }
                else if(bossPhase == 110)
                {
                    AdventureManager.Instance.giveUpBtnAble(false);

                    setEnemyCharacter(1, 10087);
                    if (jsonDataManager.Instance.getWitchMeet() == 1)
                    {
                        jsonDataManager.Instance.setWitchMeet(2);

                        enemyCharacterObjUIAnim[1].Play("Create", -1, 0f);
                        TalkManager.Instance.startTalk(134);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                        enemyCharacterObjUIAnim[1].Play("Break_0", -1, 0f);
                    }
                    else
                    {
                        enemyCharacterObjUIAnim[1].Play("CreateBreak", -1, 0f);
                    }
                    SoundManager_Main.Instance.stopSound(42);
                    yield return new WaitForSeconds(3f);
                    //화면 꺠지고, flutter가 막히는 연출
                    updateBattleFieldBack(1);
                    CameraManager.Instance.attackShakeStart(5f);
                    updateBattleBackground("grinBoss_1");
                    updateBattleWitchBack(2);
                    SoundManager_Sfx.Instance.playSound(39);
                    SoundManager_Main.Instance.playSound(43);

                    yield return new WaitForSeconds(1f);
                    enemyCharacterObjUIAnim[1].Play("BreakEnd", -1, 0f);

                    bossPhase = 111;
                    AdventureManager.Instance.giveUpBtnAble(true);
                }
                else if (bossPhase == 111)
                {
                    AdventureManager.Instance.giveUpBtnAble(false);
                    if (jsonDataManager.Instance.getWitchMeet() == 2)
                    {
                        TalkManager.Instance.startTalk(135);
                        yield return new WaitUntil(() => !TalkManager.Instance.getTalkChk());
                        jsonDataManager.Instance.setWitchMeet(3);
                    }
                    updateBattleFieldBack(2);
                    updateBattleBackground("grinBoss_2");
                    CameraManager.Instance.attackShakeStart(5f);
                    setEnemyCharacter(1, 10088);
                    SoundManager_Main.Instance.playSound(44);
                    SoundManager_Main.Instance.stopSound(43);
                    bossPhase = 112;
                    AdventureManager.Instance.giveUpBtnAble(true);
                }
                curPhase = 1;
                updateHp();
                InitSetOfEnemySkill();
            } 
        }
        //전투 지속 필요
        else
        {
            curPhase = 1;
        }
        yield return new WaitForSeconds(0.2f);
        minusSkillCoolTime();
    }

    public void hoverInReroll()
    {
        rerollButton.GetComponent<SpriteRenderer>().sprite = 
            Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_rerollBtn");
        ToolBarManager.Instance.setToolBar(21);
    }
    public void hoverOutReroll()
    {
        rerollButton.GetComponent<SpriteRenderer>().sprite =
            Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_rerollBtn_0");
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void hoverInNotGetItem()
    {
        itemNotGetButton.GetComponent<SpriteRenderer>().sprite =
            Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_noBtn");
        ToolBarManager.Instance.setToolBar(29);
    }
    public void hoverOutNotGetItem()
    {
        itemNotGetButton.GetComponent<SpriteRenderer>().sprite =
            Resources.Load<Sprite>("sprite/TestSprite/witchPower/witchPowerUI/spr_ui_library_noBtn_base");
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void clickReroll()
    {
        if (AdventureManager.Instance.getAdventureGold() >= getRerollNeedGold())
        {
            
            makeRandomResult();
            AdventureManager.Instance.addMoney(0, -1 * getRerollNeedGold());
            rerollCount += 1;
            for (int i = 0; i < 3; i++) printRandomResult(i, false, 1); //eff 시작
            ToolBarManager.Instance.setToolBar(21);
        }
        else
        {
            fullUI.showFull(20);
        }
    }
    public int rerollNeedGold = 10;
    public int rerollCount = 0;
    public int getRerollNeedGold() { return  rerollNeedGold * (int)Mathf.Pow(2,rerollCount); }
    public void click_bosang(int i) //보상 획득
    {
        if (i == -1)
        {
            if (!resultItemPopChk && !resultItemPopChk_2)
            {
                SoundManager_Sfx.Instance.playSound(7);
                resultObj_all.transform.position = new Vector3(0f, 300f, resultObj_all.transform.position.z);
                bosang_click = false;
                
            }
            return;
        }
        /* 
        if (bossResult == 1)//boss 보상일 경우
        {
            if (resultPower[i] ==0) {
                if (AdventureManager.Instance.getAtkMaxVal() < 99){
                    AdventureManager.Instance.addMaxVal(resultPower[i], 5); bosang_click = false;
                }
                else { fullUI.showFull(140); }
            }
            else if (resultPower[i] == 1){
                if (AdventureManager.Instance.getMagMaxVal() < 99){
                    AdventureManager.Instance.addMaxVal(resultPower[i], 5); bosang_click = false;
                }
                else { fullUI.showFull(140); }
            }
            else if (resultPower[i] == 2)
            {
                if (AdventureManager.Instance.getSpdMaxVal() < 99){
                    AdventureManager.Instance.addMaxVal(resultPower[i], 5); bosang_click = false;
                }
                else { fullUI.showFull(140); }
            }
            else if (resultPower[i] == 3){
                if (AdventureManager.Instance.getArmorMaxVal() < 9)
                {
                    AdventureManager.Instance.addMaxVal(resultPower[i], 1); bosang_click = false;
                }
                else { fullUI.showFull(140); }
            }
            else if (resultPower[i] == 4)
            {
                if (itemManager.Instance.getItemMaxNum() < 11){ //bag expand
                    itemManager.Instance.setItemMaxNum(itemManager.Instance.getItemMaxNum() + 1);
                    bosang_click = false;
                }
                else {
                    fullUI.showFull(19);
                }
            }

            if(bosang_click == false) resultObj_all.transform.position = new Vector3(0f, 300f, resultObj_all.transform.position.z);
            return;
        }
        */
        int result = itemManager.Instance.getItemResult(resultItem[i].getType(), resultItem[i].getIdx());
        if (result == 0)
        {
            //randomResultManager.Instance.makeItemUpgrade();
            SoundManager_Sfx.Instance.playSound(4);
            resultObj_all.transform.position = new Vector3(0f, 300f, resultObj_all.transform.position.z);
            bosang_click = false;
        }
        else if(result == 1 )
        {
            fullUI.showFull(0);
            SoundManager_Sfx.Instance.playSound(7);
        }
        else if (result > 10000)
        {
            randomResultManager.Instance.makeItemUpgrade(result - 10000);
            SoundManager_Sfx.Instance.playSound(4);
            resultObj_all.transform.position = new Vector3(0f, 300f, resultObj_all.transform.position.z);
            bosang_click = false;
        }
        
    }

    
    // End Phase End (phase 6 - check game finish)//




    private bool[] witchSkillUsed = new bool[2];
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

    public static BattleManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

   

    void Start()
    {
        endingManager.Instance.onOffEndingSelect(false);

        diceLineActive = true;
        rerollNeedGold = 10;
        rerollCount = 0;
        clickItemNotGetNoButton();
        resultItemPopChk = false;
        resultItemTemp = 0;
    //캐릭터 정보하고 아이템 창 control을 위한 변수
        characterInfoOpenAble = true;
        getLoseChk = false;
        needJewel[0] = 0;needJewel[1] = 1;needJewel[2] = 3;needJewel[3] = 3;needJewel[4] = 0;needJewel[5] = 0; needJewel[6] = 0;

        for (int i = 0; i < 4; i++)
        {
            myCharacterSwing[i] = 0f;
            enemyCharacterSwing[i] = 0f;
            myCharacterPunch[i] = 0;
            enemyCharacterPunch[i] = 0;
            for (int j = 0; j < 2; j++) {
                myFireObj[i, j] = battleFireObject[i * 2 + j].GetComponent<ParticleSystem>(); myFireObj[i, j].Stop();
                enemyFireObj[i, j] = battleFireObject[i * 2 + j + 8].GetComponent<ParticleSystem>(); enemyFireObj[i, j].Stop();
            }
            myDiceStateAnim[i] = myDiceStateUI[i].GetComponent<Animator>();
            enemyDiceStateAnim[i] = enemyDiceStateUI[i].GetComponent<Animator>();

            myCharacterPosition[i] = myCharacterObjEntityUI[i].transform.position;
            enemyCharacterPosition[i] = enemyCharacterObjEntityUI[i].transform.position;

            myCharacterObjUIAnim[i] = myCharacterObjUI[i].GetComponent<Animator>();
            enemyCharacterObjUIAnim[i] = enemyCharacterObjUI[i].GetComponent<Animator>();

            myCharacterInitPosition[i] = myCharacterObjEntityUI[i].transform.position;
            enemyCharacterInitPosition[i] = enemyCharacterObjEntityUI[i].transform.position;
        }
        setBattleFontSize(0, 0);

        for (int i = 0; i < 3; i++) for (int j = 0; j < 4; j++) resultObj[i, j] = resultObjInit[i * 4 + j];

        curPhase = 0;
        //마녀 능력 임시 배치
        witchPowerState = 1;
    }

    private float[] myCharacterPunch = { 0, 0, 0, 0 };
    private float[] myCharacterSwing = { 0, 0, 0, 0 };
    private float[] enemyCharacterPunch = { 0, 0, 0, 0 };
    private float[] enemyCharacterSwing = { 0, 0, 0, 0 };
    private Vector3[] myCharacterPosition = new Vector3[4];
    private Vector3[] enemyCharacterPosition = new Vector3[4];

    private bool adventureStartChk = false;

    // Update is called once per frame
    private float swingDescVal(float a)
    {
        if (a / 200.0f > 0.0005f)
        {
            return a / 200.0f;
        }
        return 0.0005f;
    }

    private void setCharacterAtkReady(bool team, int idx, int changeVal)
    {
        if (team) { //아군
            myCharacterAtkReady[idx] = changeVal;
        }
        else {
            enemyCharacterAtkReady[idx] = changeVal;
        }
    }

    //diceFullUI, ChracterUI, SkillSelectUI[8], field, witchbody(powerSelect), background, witchbody(default) 
    private float[] moveArrY = { 32f, -23f, 0f, -13f, -475f, 0f, 95f };

    //normal / upper/ under / battle / dicePower
    private float[,] moveConstY = {
        { 45f, -23f, 0f, -13f, -475f, 0f, 132f},
        {6f, -30f, 0f, -18f, -475f, 0f, 115f},
        { 60f, 15f, 0f, 20f, -475f, 0f, 100f},
        { 42f, -26f, 0f,-22f, -475f, 0f, 50f},
        { -130f, -150f, 0f, -90f, -475f, 0f, 10f}
    };
    /*
     * {
        { 45f, -23f, 0f, -13f, -475f, 0f, 132f},
        {6f, -30f, 0f, -18f, -475f, 0f, 115f},
        { 60f, 15f, 0f, 20f, -475f, 0f, 100f},
        { 42f, -26f, 0f,-22f, -475f, 0f, 50f},
        { -130f, -150f, 0f, -90f, -125f, 0f, -250f}
    };
     */

    //field, witchbody(powerSelect), background, witchbody(default), witchface
    float[] backgroundBlackAlpha = { 0f, 0f, 0f, 0f, 0f };
    
    //normal / upper/ under / battle / dicePower
    private float[,] alphaConst = {
        { 0f, 0.7f, 0f, 0.7f, 0.7f},
        { 0f, 0.7f, 0f, 0.7f, 0.7f},
        { 0f, 0.7f, 0f, 0.7f, 0.7f},
        { 0f, 0.7f, 0f, 0.7f, 0.7f},
        { 0.7f, 0f, 0f, 0f, 0f}
    };

    public void updateMoveUI(int idx) {
        for (int i=0;i<moveArrY.Length;i++)
        {
            moveArrY[i] = moveConstY[idx,i];
        }

        updateBlackAlpha(idx);
    }

    public void updateBlackAlpha(int idx) {
        for (int i = 0; i < backgroundBlackAlpha.Length; i++)
        {
            backgroundBlackAlpha[i] = alphaConst[idx, i];
        }
    }

    private int skillIdx = 0;
    private void Update()
    {

        drawLineDiceCharacter();
        
        if (Input.GetKeyUp(KeyCode.Space))
        {
            //ToolBarManager.Instance.setToolBar(CharacterManager.Instance.getSkillListDesc(skillIdx++));
           /*
                upDownManager.Instance.skillDescUpdate("noImage", 0, 0,
            0, 0, "", CharacterManager.Instance.getSkillListDesc(skillIdx++));
            */
            //specialTextManager.GetComponent<ExampleTextManager>().printTest();
        }
        

    }
    private bool resultItemPopChk = false;
    private bool resultItemPopChk_2 = false;
    private float resultItemTemp=0;
    void FixedUpdate()
    {
        
        if (resultItemPopChk) //item 튕기기 중인경우
        {
            for (int i = 0; i < 3; i++)
            {
                resultItemTypeObj[i].transform.rotation = Quaternion.Euler(0, 0, 360f * (resultItemTemp - 2.0f) * (resultItemTemp - 2.0f));
                resultItemTypeObj[i].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", resultItemTemp / 2.0f);
                if (resultItemTemp < 1f)
                {
                    resultItemTypeObj[i].transform.position = Vector3.Lerp(
                        new Vector3(-100f + 100f * i, 50f, 0f), new Vector3(-100f + 100f * i, -100f, 0f), (1 - resultItemTemp) * (1 - resultItemTemp));
                    resultItemTemp += 0.01f;

                }
                else if (resultItemTemp < 2.0f)
                {
                    resultItemTypeObj[i].transform.position = Vector3.Lerp(
                        new Vector3(-100f + 100f * i, 50f, 0f), new Vector3(-100f + 100f * i, 0f, 0f), (resultItemTemp - 1.0f) * (resultItemTemp - 1.0f));
                    resultItemTemp += 0.01f;
                }
                else {
                    for (int t = 0; t < 10; t++)
                    {
                        GameObject startemp2 = Instantiate(starEff, resultItemTypeObj[i].transform.position, Quaternion.Euler(0, 0, 0)); //사용된 아이템에 대해 effect
                        startemp2.GetComponent<effMove>().changeSprite(-999);
                    }
                    resultItemPopChk = false;
                }
            }
        }
        
        if (adventureStartChk)
        {
            for (int i = 0; i < 4; i++)
            {
                if (myCharacterSwing[i] < 0.0f) myCharacterSwing[i] = 0.0f;

                if (battleOttogi == 2 || battleOttogi == 3)
                {
                    myCharacterObjEntityUI[i].transform.position = new Vector3(
                       myCharacterPosition[i].x , myCharacterObjEntityUI[i].transform.position.y, myCharacterObjEntityUI[i].transform.position.z);
                    myCharacterObjUI[i].transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    myCharacterObjEntityUI[i].transform.position = new Vector3(
                            myCharacterPosition[i].x - (10 * myCharacterSwing[i] * Mathf.Sin(Mathf.PI * myCharacterPunch[i])),
                            myCharacterObjEntityUI[i].transform.position.y, myCharacterObjEntityUI[i].transform.position.z);

                    myCharacterObjUI[i].transform.rotation = Quaternion.Euler(0, 0, myCharacterSwing[i] * Mathf.Sin(Mathf.PI * myCharacterPunch[i]) * 90);
                }

                if (myCharacterAtkReady[i] == 0) //공격 준비 상태가 아닌경우 
                {
                    myCharacterPunch[i] += 0.05f;
                    if (myCharacterPunch[i] >= 2) myCharacterPunch[i] -= 2.0f;
                    if (myCharacterSwing[i] > 0) myCharacterSwing[i] -= swingDescVal(myCharacterSwing[i]);//0.005f;
                }
                else if (myCharacterAtkReady[i] == 1 || myCharacterAtkReady[i] == 2){ //공격 준비 상태인경우
                    //각도따라 수구리 다르게
                    if (myCharacterPunch[i] <= 0.4f) myCharacterPunch[i] += 0.1f;
                    else if (myCharacterPunch[i] >= 1.5f) myCharacterPunch[i] += 0.1f;
                    else if (myCharacterPunch[i] >= 0.6f) myCharacterPunch[i] -= 0.1f;
                    if (myCharacterPunch[i] >= 2) myCharacterPunch[i] -= 2.0f;

                    if (myCharacterPunch[i] > 0.4f && myCharacterPunch[i] < 0.6f) myCharacterAtkReady[i] = 2; // 당기기 끝난다는 거 체크

                    if (myCharacterSwing[i] < 0.4f) myCharacterSwing[i] += 0.03f; //당기는 정도
                    //if (myCharacterSwing[i] < 0.75f) myCharacterSwing[i] += 0.05f; //당기는 정도
                }
                else if (myCharacterAtkReady[i] == 3)
                { //공격 준비 상태인경우
                    //각도따라 수구리 다르게
                    if (myCharacterPunch[i] <= 1.2f) myCharacterPunch[i] += 0.3f;
                    else if (myCharacterPunch[i] >= 1.8f) myCharacterPunch[i] -= 0.3f;
                    else
                    {
                        myCharacterPunch[i] = 1.5f;
                        myCharacterAtkReady[i] = 0;
                    }
                }
            }
            
            for (int i = 0; i < 4; i++)
            {
                if (enemyCharacterSwing[i] < 0.0f) enemyCharacterSwing[i] = 0.0f;
                if (battleOttogi == 1 || battleOttogi == 3)
                {
                    enemyCharacterObjEntityUI[i].transform.position = new Vector3(
                            enemyCharacterPosition[i].x , enemyCharacterObjEntityUI[i].transform.position.y, enemyCharacterObjEntityUI[i].transform.position.z);
                    enemyCharacterObjUI[i].transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                else
                {
                    enemyCharacterObjEntityUI[i].transform.position = new Vector3(
                            enemyCharacterPosition[i].x + (10 * enemyCharacterSwing[i] * Mathf.Sin(Mathf.PI * enemyCharacterPunch[i])),
                            enemyCharacterObjEntityUI[i].transform.position.y, enemyCharacterObjEntityUI[i].transform.position.z);

                    enemyCharacterObjUI[i].transform.rotation = Quaternion.Euler(0, 0, enemyCharacterSwing[i] * Mathf.Sin(Mathf.PI * enemyCharacterPunch[i]) * -90);
                }
                if (enemyCharacterAtkReady[i] == 0) //공격 준비 상태가 아닌경우 
                {
                    enemyCharacterPunch[i] += 0.05f;
                    if (enemyCharacterPunch[i] >= 2f) enemyCharacterPunch[i] -= 2.0f;
                    if (enemyCharacterSwing[i] > 0f) enemyCharacterSwing[i] -= swingDescVal(enemyCharacterSwing[i]);//0.005f;
                }
                else if (enemyCharacterAtkReady[i] == 1 || enemyCharacterAtkReady[i] == 2)
                { //공격 준비 상태인경우
                    //각도따라 수구리 다르게
                    if (enemyCharacterPunch[i] <= 0.4f) enemyCharacterPunch[i] += 0.1f;
                    else if (enemyCharacterPunch[i] >= 1.5f) enemyCharacterPunch[i] += 0.1f;
                    else if (enemyCharacterPunch[i] >= 0.6f) enemyCharacterPunch[i] -= 0.1f;
                    if (enemyCharacterPunch[i] >= 2) enemyCharacterPunch[i] -= 2.0f;

                    if (enemyCharacterPunch[i] > 0.4f && enemyCharacterPunch[i] < 0.6f) enemyCharacterAtkReady[i] = 2; // 당기기 끝난다는 거 체크

                    if (enemyCharacterSwing[i] < 0.75f) enemyCharacterSwing[i] += 0.05f; //당기는 정도
                }
                else if (enemyCharacterAtkReady[i] == 3)
                { //공격 준비 상태인경우
                    //각도따라 수구리 다르게
                    if (enemyCharacterPunch[i] <= 1.2f) enemyCharacterPunch[i] += 0.3f;
                    else if (enemyCharacterPunch[i] >= 1.8f) enemyCharacterPunch[i] -= 0.3f;
                    else
                    {
                        enemyCharacterPunch[i] = 1.5f;
                        enemyCharacterAtkReady[i] = 0;
                    }
                }
            }
        }

        moveBattleUI(moveArrY[0], diceFullUI);
        moveBattleUI(moveArrY[1], characterUI);

        moveBattleUI(moveArrY[3], backGroundObj[0]);
        moveBattleUI(moveArrY[4], backGroundObj[1]);
       // moveBattleUI(6, backGroundObj[0]);
        moveBattleUI(moveArrY[6], backGroundObj[3]);

        changeBlackAlpha(backgroundBlackAlpha[0], backGroundObj[0]);
        changeBlackAlpha(backgroundBlackAlpha[1], backGroundObj[1]);
        changeBlackAlpha(backgroundBlackAlpha[3], backGroundObj[3]);
        changeBlackAlpha(backgroundBlackAlpha[4], backGroundObj[4]);

    }

    

    private void changeBlackAlpha(float inputAlpha, GameObject gameObjTemp)
    {
            
        Material material = gameObjTemp.GetComponent<SpriteRenderer>().material;
        float curAlpha = material.GetFloat("_Transparency");
        
        if (Mathf.Abs(curAlpha - inputAlpha) >= 0.05) {
            if (curAlpha < inputAlpha)
            {
                curAlpha += 0.05f;
                material.SetFloat("_Transparency", curAlpha);
            }
            else if (curAlpha > inputAlpha)
            {
                curAlpha -= 0.05f;
                material.SetFloat("_Transparency", curAlpha);
            } 
        }
        else if(curAlpha != inputAlpha)
        {
            material.SetFloat("_Transparency", inputAlpha);
        }
    }

    private void moveBattleUI(float inputY, GameObject gameObjTemp) {
        Vector3 destination = new Vector3(gameObjTemp.transform.position.x, inputY, 0);
        float termY = 0.2f;
        if (gameObjTemp.transform.position.y < inputY)
        {
            termY *= -1;

            if (gameObjTemp.transform.position.y < inputY + termY)
            {
                gameObjTemp.transform.position = Vector3.Lerp(gameObjTemp.transform.position, destination, 0.05f);
            }
            else {
                gameObjTemp.transform.position = destination;
            }
        }
        else
        {
            if (gameObjTemp.transform.position.y > inputY + termY)
            {
                gameObjTemp.transform.position = Vector3.Lerp(gameObjTemp.transform.position, destination, 0.05f);
            }
            else {
                gameObjTemp.transform.position = destination;
            }
        }
    }



    private void characterDamageMove(int idx, long damage, int skillOpt)
    {
        if (damage < 0)
        {
            Debug.Log("Error Damage : " + damage.ToString());
            damage = 0;
        }
        if (damage > 1000) damage = 1000;
        float temp = Mathf.Sqrt(damage / 1000.0f);
        if(damage == 0) temp = 0; 
        if (idx < 4)
        {
            myCharacterPunch[idx] = 0;
            myCharacterSwing[idx] = temp;
        }
        else {
            enemyCharacterPunch[idx-4] = 0;
            enemyCharacterSwing[idx - 4] = temp;
        }

        if(idx < 4) CameraManager.Instance.attackShakeStart(Mathf.Sqrt(damage));
        else CameraManager.Instance.attackShakeStart(Mathf.Sqrt(damage) * -1);


        makeHitEffect(idx, skillOpt);

        //CameraManager.Instance.VibrateForeTime(0.1f, temp * 5);//데미지만큼 더 흔들리게

    }

    public void startBattle_fromAdventure()
    {
        giveUpChk = false; //전투 시작시에는 항복 꺼두기 

        for (int i = 0; i < 8; i++) {
           // diceArrowAnimationControl(i, false);
        }
        for (int i = 0; i < 4; i++)
        {
            myDiceTake[i] = -999;
            enemyDiceTake[i] = -999;

            myCharacterPunch[i] = 0f;
            myCharacterSwing[i] = 0f;
            enemyCharacterPunch[i] = 0f;
            enemyCharacterSwing[i] = 0f;

            changeDiceState(i, 0);
            changeDiceState(i+4, 0);
            myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
            enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        }
        updateEnemyDiceUI();
        updateMyDiceUI();

        adventureStartChk = true;
        setBattleOttogi(jsonDataManager.Instance.getBattleOttogi());
        updateBattleFieldBack(0);
        updateBattleWitchBack(0);
        if(bossPhase == 110)
        {
            enemyCharacterObjUIAnim[2].Play("Create", -1, 0f);
        }
        StartCoroutine(startPhaseManage());
    }

    private IEnumerator makeDark(GameObject gameobj, float alphaVal)
    {

        if (alphaVal == 0.7f)
        {
            currentLightUI++;
            Material material = gameobj.GetComponent<SpriteRenderer>().material;
            float curAlpha = material.GetFloat("_Transparency");

            while (curAlpha < alphaVal)
            {
                material.SetFloat("_Transparency", curAlpha);
                curAlpha += 0.05f;
                yield return new WaitForSeconds(0.01f);
            }
            currentLightUI--;
        }
    }


    private IEnumerator makeBright(GameObject gameobj, float alphaVal)
    {
        if (true)//alphaVal == 0.0f)
        {
            currentLightUI++;
            Material material = gameobj.GetComponent<SpriteRenderer>().material;
            float curAlpha = material.GetFloat("_Transparency");

            while (curAlpha > alphaVal)
            {
                material.SetFloat("_Transparency", curAlpha);
                curAlpha -= 0.05f;
                yield return new WaitForSeconds(0.01f);
            }
            currentLightUI--;
        }
    }
    /*
   

    private void clearBattle()
    {
        for (int i = 0; i < 4; i++)
        {
            myCharacter[i] = null;
            enemyCharacter[i] = null;
            myDice[i] = null;
            enemyDice[i] = null;
            myDiceNum[i] = -999; enemyDiceNum[i] = -999;
            myDiceTake[i] = -999; enemyDiceTake[i] = -999;
            mySkillUsed[i, 0] = false; enemySkillUsed[i, 1] = false;
        }
        curPhase = -1;
        witchSkillUsed[0] = false;
        witchSkillUsed[1] = false;
        chooseDice = null;

    }
    */
    [SerializeField]private GameObject[] battleTargetUI = new GameObject[8];
 
    public void startBattlePhase()
    {
        if (AdventureManager.Instance.getTutorial() == 1 || AdventureManager.Instance.getTutorial() == 2)
        {
            backGroundObj[3].GetComponent<Animator>().Play("Empty", -1, 0f);
            backGroundObj[4].GetComponent<Animator>().Play("Empty", -1, 0f);
        }
        else {
            backGroundObj[3].GetComponent<Animator>().Play("GrinIdle", -1, 0f);
            backGroundObj[4].GetComponent<Animator>().Play("eyeIdle", -1, 0f);
        }
        infoBtn.GetComponent<BoxCollider2D>().enabled = true;
        //선택된 주사위 이미지 초기화
        chooseDiceObj.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_test_empty");
        
        //UI test
        for (int i = 0; i < 4; i++)
        {
            myDiceTake[i] = -999;
            enemyDiceTake[i] = -999;
            mySkillUsed[i, 0] = false;
            mySkillUsed[i, 1] = false;
            enemySkillUsed[i, 0] = false;
            enemySkillUsed[i, 1] = false;
            myDiceNum[i] = -999;
            enemyDiceNum[i] = -999;
            //적군
            //enemyCharacter[i] = CharacterManager.Instance.getCharacter(false, i); //현재는 null인경우로 체크하는데 나중에 null말고 빈값을 주어야함.
            if (!CharacterManager.Instance.character_deepCopy(ref enemyCharacter[i], CharacterManager.Instance.getCharacter(false, i)))
            {
                enemyCharacter[i] = null;
                enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }

            if (enemyCharacter[i] != null && enemyCharacter[i].getCurState() == 0)
            {
                
                enemyDice[i] = new Dice();
                enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
            else
            {
                enemyDice[i] = null;
                enemyDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }
            //어군
            //myCharacter[i] = CharacterManager.Instance.getCharacter(true, i);
            if(!CharacterManager.Instance.character_deepCopy(ref myCharacter[i], CharacterManager.Instance.getCharacter(true, i))){
                myCharacter[i] = null;
                myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }

            if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
            {
                myCharacter[i].getCharacter_battle().setOriginIdx(i); //돌아갈때 원래 위치 저장하기 위함
                myDice[i] = new Dice(myCharacter[i].getDiceObj());
                myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
            else
            {
                myDice[i] = null;
                myDiceUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }

        }

        //아군이 선택할 스킬들에 대하여 이미지 업데이트
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                if (myCharacter[i] != null && myCharacter[i].getCurState() == 0)
                {
                    upDownManager.Instance.skillIconUpdate(i * 2 + j, myCharacter[i].skillUse(j).getSprite(1));
                }
                else
                {
                    upDownManager.Instance.skillIconUpdate(i * 2 + j, Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none2"));
                }
            }
        }


        //배틀시 타겟에 대한 UI 비활성
        for (int i=0;i<8;i++)
        {
            Material material = battleTargetUI[i].GetComponent<SpriteRenderer>().material;
            material.SetFloat("_Transparency", 0.0f);
            targetOff(i);
        }

        //animator 적용
        for (int i=0;i<4;i++)
        {
            if (myCharacter[i] == null || myCharacter[i].getCurState() == 2)
            {
                //추후 null로 바꿀것
                myCharacterObjUIAnim[i].runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
                myCharacterShadowObjUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");

            }
            else
            {
                myCharacterObjUIAnim[i].runtimeAnimatorController =   myCharacter[i].getAnimator(false);
                myCharacterShadowObjUI[i].GetComponent<SpriteRenderer>().sprite = myCharacter[i].getShadowSprite();
            }
            
            if (enemyCharacter[i] == null || enemyCharacter[i].getCurState() == 2)
            {
                //추후 null로 바꿀것
                enemyCharacterObjUIAnim[i].runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
                enemyCharacterShadowObjUI[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }
            else
            {
                string temp = enemyCharacter[i].getDestiny().getName();
                enemyCharacterObjUIAnim[i].runtimeAnimatorController = enemyCharacter[i].getAnimator(false);
                enemyCharacterShadowObjUI[i].GetComponent<SpriteRenderer>().sprite = enemyCharacter[i].getShadowSprite();
            }

        }
        for (int i = 0; i < 4; i++)
        {
            myCharacterObjUIAnim[i].Play("Idle", -1, 0f);
            enemyCharacterObjUIAnim[i].Play("Idle", -1, 0f);
        }

        //특수 이벤트 경우 : 현재는 치와와 만
        specialVal = 0;
        specialObj.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");

        if (enemyCharacter[0] != null && enemyCharacter[0].getDestiny().getDestinyIdx() == 10067 &&
            enemyCharacter[1] != null && enemyCharacter[1].getDestiny().getDestinyIdx() == 10068 &&
            enemyCharacter[2] != null && enemyCharacter[2].getDestiny().getDestinyIdx() == 10069 )
        {
            specialVal = 1;
            specialObj.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/originalVersion/AboutOdi/ChihuahuaBody/Animator_ChihuahuaBody");
        }
        witchPowerObj[0].SetActive(false);
        witchPowerObj[1].SetActive(false);
        witchPowerObj[2].SetActive(false);
        witchPowerSelectObjEntity.SetActive(false);
        updateHp();
        InitSetOfEnemySkill();
        curPhase = 1;
        
    }
    public void setEnemyCharacter(long placeIdx, int characterIdx)
    {
        CharacterManager.Instance.emptyEnemyCharacter(placeIdx);

        CharacterManager.Instance.setCharacter(placeIdx, characterIdx); //캐릭터 세팅
        CharacterManager.Instance.character_deepCopy(ref enemyCharacter[placeIdx], CharacterManager.Instance.getCharacter(false, placeIdx));

        enemyDice[placeIdx] = new Dice();
        enemyDiceUI[placeIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");

        //캐릭터 세팅을 반영
        string temp = enemyCharacter[placeIdx].getDestiny().getName();
        enemyCharacterObjUIAnim[placeIdx].runtimeAnimatorController = enemyCharacter[placeIdx].getAnimator(false);
        enemyCharacterShadowObjUI[placeIdx].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/spr_character_shadow_" + enemyCharacter[placeIdx].getShadow().ToString());

        enemyCharacterObjUIAnim[placeIdx].Play("Create", -1, 0f);

        updateHp();
        InitSetOfEnemySkill();
    }

    
    [SerializeField]
    private RuntimeAnimatorController[] graceAnimatorPixel = new RuntimeAnimatorController[5];
    [SerializeField]
    private RuntimeAnimatorController[] graceAnimator = new RuntimeAnimatorController[5];
    public void setGraceEnemyCharacter()
    {
        
    }
   
}
