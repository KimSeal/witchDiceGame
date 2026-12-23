using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToolBarManager : MonoBehaviour
{

    private static ToolBarManager instance = null;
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
    public static ToolBarManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

    [SerializeField]
    public GameObject toolBarObj;
    public GameObject toolBarCharacterInfo;
    public GameObject toolBarImage;
    public TextMeshProUGUI toolBarTitle;
    public TextMeshProUGUI toolBarDesc;
    public GameObject[] toolBarDice = new GameObject[6];
    public TextMeshProUGUI[] toolBarCharacterInfoText = new TextMeshProUGUI[5];
    [SerializeField]
    public Sprite[] backgroundSprite = new Sprite[6];

    [SerializeField]
    public GameObject toolBarDiceInfo;
    public TextMeshProUGUI[] toolBarDiceText = new TextMeshProUGUI[6];

    [SerializeField]
    public GameObject toolBarNeedDiceInfo;
    public TextMeshProUGUI toolBarNeedDiceInfo_title;
    public GameObject[] toolBarNeedDiceInfo_dice = new GameObject[4];
    public TextMeshProUGUI[] toolBarNeedDiceInfo_text = new TextMeshProUGUI[4];
    private Skill curSkillForToolBar2;
    private int[] curNeedDice = new int[4];

    [SerializeField]
    public GameObject toolbarExtraFullObj;
    public Image[] toolbarExtraObj = new Image[3];
    public TextMeshProUGUI[] toolbarExtraText = new TextMeshProUGUI[3];

    public int toolBarState = 0;
    public int toolBarState_needDice = 0;
    // Start is called before the first frame update
    void Start()
    {
        toolBarState = 0;
        toolBarOnOff(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        
        if (toolBarState != 0)
        {
            toolBarObj.GetComponent<RectTransform>().position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0);
        }
        else if(toolBarState_needDice != 0)
        {
            toolBarNeedDiceInfo.GetComponent<RectTransform>().position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0);
        }
        else
        {
            toolBarNeedDiceInfo.GetComponent<RectTransform>().position = new Vector3(-30000, -30000, 0);
        }
        
    }
    public void activeToolBarNeedDice(bool onOff)
    {
        if(onOff) toolBarState_needDice = 1;
        else toolBarState_needDice = 0;

    }
    public void toolbar2Update(Skill skill)
    {
        toolBarNeedDiceInfo_title.text = TalkManager.Instance.getDesc(116);
        curSkillForToolBar2 = skill;

        for (int i=0;i<4;i++)
        {
            curNeedDice[i] = skill.getNeedDice(i);
            toolBarNeedDiceInfo_dice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + curNeedDice[i].ToString());
            if (curNeedDice[i] <= 6 && curNeedDice[i] >= 1) toolBarNeedDiceInfo_text[i].text = curNeedDice[i].ToString() + " " + TalkManager.Instance.getDesc(99);
            else if (curNeedDice[i] == 7) toolBarNeedDiceInfo_text[i].text = TalkManager.Instance.getDesc(27);
            else if (curNeedDice[i] == 8) toolBarNeedDiceInfo_text[i].text = TalkManager.Instance.getDesc(28);
            else if (curNeedDice[i] == 9) toolBarNeedDiceInfo_text[i].text = TalkManager.Instance.getDesc(29);
            else if (curNeedDice[i] >= 11 && curNeedDice[i] <= 16) toolBarNeedDiceInfo_text[i].text = (curNeedDice[i] % 10).ToString() + " " + TalkManager.Instance.getDesc(25);
            else if (curNeedDice[i] >= 21 && curNeedDice[i] <= 26) toolBarNeedDiceInfo_text[i].text = (curNeedDice[i] % 10).ToString() + " " + TalkManager.Instance.getDesc(26);
            else toolBarNeedDiceInfo_text[i].text = "";
        }
    }

    public void matchDiceForToolBar2(int idx)
    {
        toolbar2Update(curSkillForToolBar2);
        int[] curDiceArr = { -999, -999, -999, -999 };
        int tmpIdx = 0;
        for (; idx<4;idx++)
        {
            if (BattleManager.Instance.getDiceNum(idx) > 0 && BattleManager.Instance.getDiceNum(idx) < 6)
            {
                curDiceArr[tmpIdx] = BattleManager.Instance.getDiceNum(idx);
                tmpIdx++;
            }
        }
        for (int i = 0; i < 4; i++)
        {
            if ( curDiceArr[i] != -999 &&
                ((curNeedDice[i] <= 6 && curNeedDice[i] >= 1 && curNeedDice[i] == curDiceArr[i]) ||
            (curNeedDice[i] == 7 && curDiceArr[i] % 2 == 1) ||
            (curNeedDice[i] == 8 && curDiceArr[i] % 2 == 0) ||
            (curNeedDice[i] == 9 ) ||
            (curNeedDice[i] >= 11 && curNeedDice[i] <= 16 && (curNeedDice[i] % 10) >= curDiceArr[i] ) ||
            (curNeedDice[i] >= 21 && curNeedDice[i] <= 26 && (curNeedDice[i] % 10) <= curDiceArr[i])))
            {
                toolBarNeedDiceInfo_text[i].color =  new Color32(134, 229, 127, 255);
            }
            else
            {
                toolBarNeedDiceInfo_text[i].color = new Color32(234, 132, 132, 255);
            }
        }
    }
    public void toolBarOnOff(int idx)
    {
        for (int i=0;i<toolbarExtraObj.Length;i++)
        {
            setExtraToolbar(i, -1);
        }

        toolBarState = idx;
        if (idx == 0){
            toolBarObj.SetActive(false);
            ToolBarManager.Instance.activeToolBarNeedDice(false);
            return;
        }
        toolBarObj.SetActive(true);
        toolBarObj.GetComponent<RectTransform>().position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0);
        if (Input.mousePosition.y < Screen.height / 2)
        {
            if (Input.mousePosition.x < Screen.width / 3)
            {
                toolBarObj.GetComponent<RectTransform>().pivot = new Vector2(0, 0);
                toolBarObj.GetComponent<Image>().sprite = backgroundSprite[0];
            }
            else if (Input.mousePosition.x > Screen.width * 2 / 3)
            {
                toolBarObj.GetComponent<RectTransform>().pivot = new Vector2(1, 0);
                toolBarObj.GetComponent<Image>().sprite = backgroundSprite[2];
            }
            else
            {
                toolBarObj.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
                toolBarObj.GetComponent<Image>().sprite = backgroundSprite[1];
            }
        }
        else
        {
            if (Input.mousePosition.x < Screen.width / 3)
            {
                toolBarObj.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
                toolBarObj.GetComponent<Image>().sprite = backgroundSprite[3];
            }
            else if (Input.mousePosition.x > Screen.width * 2 / 3)
            {
                toolBarObj.GetComponent<RectTransform>().pivot = new Vector2(1, 1);
                toolBarObj.GetComponent<Image>().sprite = backgroundSprite[5];
            }
            else
            {
                toolBarObj.GetComponent<RectTransform>().pivot = new Vector2(0.5f,1);
                toolBarObj.GetComponent<Image>().sprite = backgroundSprite[4];
            }
        }
    }
    public void setToolBar(Character character)
    {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(true);

        if (Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + character.getName() + "_face") == null)
        {
            toolBarImage.GetComponent<Image>().sprite =
                Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_enemy_face");
        }
        else
        {
            toolBarImage.GetComponent<Image>().sprite =
            Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/faceImage/spr_" + character.getName() + "_face");
        }
        toolBarCharacterInfoText[0].text = character.getHp().ToString() + "/" + character.getMaxHp().ToString();
        toolBarCharacterInfoText[1].text = character.getArmor().ToString();
        toolBarCharacterInfoText[2].text = character.getPhyAtk().ToString();// + "(" + character.getPhyAtk(0) + "/" + character.getPhyAtk(1) + ")";
        toolBarCharacterInfoText[3].text = character.getMagAtk().ToString();// + "(" + character.getMagAtk(0) + "/" + character.getMagAtk(1) + ")"; ;
        toolBarCharacterInfoText[4].text = character.getSpeed().ToString();// + "(" + character.getSpeed(0) + "/" + character.getSpeed(1) + ")"; ;
        toolBarTitle.text = character.getName();
        for (int i=0;i<6;i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + character.getDice(i).ToString());
        }
        toolBarDesc.text = "";
    }
    public void setToolBar(Skill skill) {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        toolBarImage.GetComponent<Image>().sprite = skill.getSprite(1);
        toolBarTitle.text = skill.getSkillName();
        for (int i = 0; i < 4; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" + skill.getNeedDice(i).ToString());
        }
        toolBarDice[4].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        toolBarDice[5].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        toolBarDesc.text = skill.getCommand(0);

        for(int i=0;i<3;i++) setExtraToolbar(i, skill.getExtraDesc(i));
    }
    public void setToolBar(Item item) {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);


        if(item == null)
        {
            toolBarImage.GetComponent<Image>().sprite
            = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            toolBarTitle.text = "Empty";
            toolBarDesc.text = " ";
            for (int i = 0; i < 6; i++)
            {
                toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
            }
            return;
        }

        if (item.getType() == 0) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_consume");
        if (item.getType() == 1) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_dice");
        if (item.getType() == 2) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_equip");
        if (item.getType() == 3) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_passive");



        toolBarTitle.text = item.getItemName();
        for (int i = 0; i <6; i++)
        {
            if (item.getRare() >= i) toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_star1111");
            else toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarDesc.text = item.getContent(0);

        for (int i = 0; i < 3; i++) setExtraToolbar(i, item.getExtraDesc(i));

    }
    //공격력, 마법감응력, 스피드, 방어도, HP, 최대 HP
    //전투, 보물, 불운, 행운, 랜덤, 상점, 보스, ???, 미확인 이벤트, 우연, 성장,
    //(11, 12, 13 - 21)
    //아카이브수직이동, 아카이브수직이동, 아카이브종료, 지도화살표, 모험선택지, 가방버튼, 전투시작버튼, 대화 이전버튼, 대화 스킵버튼, 대화 폰트변경버튼, 전투 보상 리롤 버튼
    //(22, 23, 24), 25, 26, 27,28, 29, 30 
    //주사위 배치 가능여부 설명(배치가능, 사용중, 불가능), 모험중 캐릭터 선택, 주사위 변경 이벤트, auto 버튼 설명,cool time, 전투 보상 포기 버튼, 주사위 자동 배치 기능
    //31, 32, 33, 34(level select 효과 관련), 35(게임 오버창의 집 돌아가는 것 관련)
    //36, 37, 38, 39, 40, 41, 42, 43, 44, 45(1번 특수 보상 이벤트 설명)
    //46, 47, 48, 49, 50, 51, 52, 53, 54, 55(2번 특수 보상 이벤트 설명)

    private int[] toolBarStatTitleIdx = { 72, 73, 74, 83, 85, 124, 155 , 290, 290, 293,
                                        295, 295, 295, 299, 299, 302,304, 308, 271, 272};
    private int[] toolBarStatContentIdx = { 75, 76, 77, 84, 86, 125, 154 , 291, 292, 294,
                                        296, 297, 298 , 300, 301, 303,305, 309,310, 311 };

    private int[] toolBarTitleIdx = {   100, 102, 104, 106, 108, 110, 112, 114, 117, 119, 121,
                                     156,156,159, 161,163,165,167, 170,172,174, 178,
                                     183, 183, 183, 185, 190, 209, 247, 254, 256,
                                    263, 265, 267, 269, 276,
                                320,321,322,323,324,325,326,327,328,329,
                                330,331,332,333,334,335,336,337,338,339,};
    private int[] toolBarContentIdx = {101, 103, 105, 107, 109, 111, 113, 115 ,118, 120, 122,
                                     157,158,160, 162,164,166,168, 171,173,175, 179,
                                    180,181,182, 186, 191, 210,248, 255, 257,
                                264,266,268,270, 277 ,
                                340,341,342,343,344,345,346,347,348,349,
                                350,351,352,353,354,355,356,357,358,359,};

    private int[] toolBarItemTypeTitleIdx = { 78,79,80,81};
    private int[] toolBarItemTypeContentIdx = { 134,135,136, 137}; 

    public int getStatTitleIdx(int idx) { return toolBarStatTitleIdx[idx]; }
    public int getStatContentIdx(int idx) { return toolBarStatContentIdx[idx]; }


    public void setExtraToolbar(int idx, int val)
    {
        if (Input.mousePosition.x < Screen.width / 2)
        {
            toolbarExtraFullObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(126, 0);
        }
        else
        {
            toolbarExtraFullObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-126, 0);
        }

        if (val < 0)
        {
            toolbarExtraObj[idx].enabled = false;
            toolbarExtraText[idx].text = "";
        }
        else
        {
            toolbarExtraObj[idx].enabled = true;
            toolbarExtraText[idx].text = "<color=#" + TalkManager.Instance.getAddValColor(val) +"><size=6>" + 
                TalkManager.Instance.getDesc(toolBarStatTitleIdx[val]) + "</size></color>\n" 
                + TalkManager.Instance.getDesc(toolBarStatContentIdx[val]);
        }
        
    }

    public void setToolBarRandom(int idx)
    {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_knowButton");

        toolBarTitle.text = TalkManager.Instance.getDesc(128 + idx);
        toolBarDesc.text = TalkManager.Instance.getDesc(130 + idx);
    }
    public void setToolBarDiceChange(int opt)
    {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_knowButton");

        toolBarTitle.text = TalkManager.Instance.getDesc(187);

        if (opt == 0) toolBarDesc.text = TalkManager.Instance.getDesc(189);
        else toolBarDesc.text = TalkManager.Instance.getDesc(188) + "\n(";

        if (opt >= 1 && opt <= 6) toolBarDesc.text += opt.ToString() + ")";
        if (opt >= 7 && opt <= 9) toolBarDesc.text += TalkManager.Instance.getDesc(20 + opt) + ")";
        if (opt >= 11 && opt <= 16) toolBarDesc.text += (opt%10).ToString() + " " + TalkManager.Instance.getDesc(25) + ")";
        if (opt >= 21 && opt <= 26) toolBarDesc.text += (opt%10).ToString() + " " + TalkManager.Instance.getDesc(26) + ")";
    }
    public void setToolBar(int idx)
    {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_knowButton");
        toolBarTitle.text = TalkManager.Instance.getDesc(toolBarTitleIdx[idx]);
        Debug.Log(idx);
        toolBarDesc.text = TalkManager.Instance.getDesc(toolBarContentIdx[idx]);
        if (idx == 21) toolBarDesc.text += ("\n( $" + BattleManager.Instance.getRerollNeedGold().ToString() + ")");
    }
    public void setToolBarCooltime(int idx)
    {

        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_knowButton");
        toolBarTitle.text = TalkManager.Instance.getDesc(toolBarTitleIdx[28]);
        toolBarDesc.text = TalkManager.Instance.getDesc(313);
        toolBarDesc.text += BattleManager.Instance.getMyCoolTime(idx).ToString() + " )";
    }
    public void setToolBarStat(int idx)
    {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_knowButton");
        toolBarTitle.text = TalkManager.Instance.getDesc(toolBarStatTitleIdx[idx]);
       
        toolBarDesc.text = TalkManager.Instance.getDesc(toolBarStatContentIdx[idx]);
        /*
        if (idx == 0) toolBarDesc.text += AdventureManager.Instance.getAtkMaxVal() + " )";
        if (idx == 1) toolBarDesc.text += AdventureManager.Instance.getMagMaxVal() + " )";
        if (idx == 2) toolBarDesc.text += AdventureManager.Instance.getSpdMaxVal() + " )";
        if (idx == 3) toolBarDesc.text += AdventureManager.Instance.getArmorMaxVal() + " )";
        */
    }
    public void setToolBarItemType(int idx)
    {
        if (idx == 0) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_consume");
        if (idx == 1) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_dice");
        if (idx == 2) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_equip");
        if (idx == 3) toolBarImage.GetComponent<Image>().sprite
                 = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_itemType_passive");
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarTitle.text = TalkManager.Instance.getDesc(toolBarItemTypeTitleIdx[idx]);
        toolBarDesc.text = TalkManager.Instance.getDesc(toolBarItemTypeContentIdx[idx]);
    }
    public void setToolBar(string title, string content, Sprite spriteImage)
    {
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(false);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = spriteImage;
        toolBarTitle.text = title;
        toolBarDesc.text = content;
    }
    public void setToolBarJewelImage(int num)
    {
        for (int i=0;i<num;i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/spr_jewel_11_11");
        }
        
    }
    public void setToolBarDiceInfo()
    {
        /*
        if(!AdventureManager.Instance.getBattleEventChk()){
            return;
        }
        */
        toolBarOnOff(1);
        toolBarDiceInfo.SetActive(true);
        toolBarCharacterInfo.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            toolBarDice[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/CharacterImg/empty_0");
        }
        toolBarImage.GetComponent<Image>().sprite = Resources.Load<Sprite>("sprite/TestSprite/extraUIButton/spr_knowButton");

        toolBarTitle.text = TalkManager.Instance.getDesc(116);
        toolBarDesc.text = "";

        toolBarDiceText[0].text = TalkManager.Instance.getDesc(29);
        toolBarDiceText[1].text = TalkManager.Instance.getDesc(27);
        toolBarDiceText[2].text = TalkManager.Instance.getDesc(28);
        toolBarDiceText[3].text = "3 " + TalkManager.Instance.getDesc(99);
        toolBarDiceText[4].text = "3 " + TalkManager.Instance.getDesc(26);
        toolBarDiceText[5].text = "3 " + TalkManager.Instance.getDesc(25);
    }
}
