using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class upgradePacket
{
    public int type;
    public int idx;
    public int[] val = new int[8];
    public int level = 0;

    public upgradePacket(int type, int idx, int level, int val0, int val1, int val2, int val3, int val4, int val5, int val6, int val7)
    {
        this.type = type;
        this.idx = idx;
        this.level = level;
        val[0] = val0;
        val[1] = val1;
        val[2] = val2;  
        val[3] = val3;
        val[4] = val4;
        val[5] = val5;
        val[6] = val6;
        val[7] = val7;
    }
}

public class randomResultManager : MonoBehaviour
{
    private static randomResultManager instance = null;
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

    public static randomResultManager Instance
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
        active = false;
        upgradeReaderList = CSVReader.Read<upgradeReader>("upgrade");
        for (int i=0;i<upgradeReaderList.Count;i++)
        {
            if(upgradeReaderList[i].type == 0)
            {
                upgradeList.Add(new upgradePacket(upgradeReaderList[i].type, upgradeReaderList[i].idx, upgradeReaderList[i].level,
                    upgradeReaderList[i].val0, upgradeReaderList[i].val1, upgradeReaderList[i].val2, upgradeReaderList[i].val3,
                     upgradeReaderList[i].val4, upgradeReaderList[i].val5, upgradeReaderList[i].val6, upgradeReaderList[i].val7));
            }
            if (upgradeReaderList[i].type <= 1)
            {
                bothgradeList.Add(new upgradePacket(upgradeReaderList[i].type, upgradeReaderList[i].idx, upgradeReaderList[i].level,
                    upgradeReaderList[i].val0, upgradeReaderList[i].val1, upgradeReaderList[i].val2, upgradeReaderList[i].val3,
                     upgradeReaderList[i].val4, upgradeReaderList[i].val5, upgradeReaderList[i].val6, upgradeReaderList[i].val7));
            }
            if (upgradeReaderList[i].type == 2)
            {
                downgradeList.Add(new upgradePacket(upgradeReaderList[i].type, upgradeReaderList[i].idx, upgradeReaderList[i].level,
                    upgradeReaderList[i].val0, upgradeReaderList[i].val1, upgradeReaderList[i].val2, upgradeReaderList[i].val3,
                     upgradeReaderList[i].val4, upgradeReaderList[i].val5, upgradeReaderList[i].val6, upgradeReaderList[i].val7));
            }
        }

        bothgradeList.Sort((a, b) => a.level.CompareTo(b.level));

        upgradeChapterLen.Add(0);
        downgradeChapterLen.Add(0);
        bothgradeChapterLen.Add(0);
        for (int i=1;i<upgradeList.Count;i++)
        {
            if (upgradeList[i - 1].level != upgradeList[i].level)
            {
                upgradeChapterLen.Add(i);
            }
        }
        for (int i = 1; i < downgradeList.Count; i++)
        {
            if (downgradeList[i - 1].level != downgradeList[i].level)
            {
                downgradeChapterLen.Add(i);
            }
        }
        for (int i = 1; i < bothgradeList.Count; i++)
        {
            if (bothgradeList[i - 1].level != bothgradeList[i].level)
            {
                bothgradeChapterLen.Add(i);
            }
        }

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [SerializeField]
    public GameObject[] resultEntity = new GameObject[3];

    public GameObject[] resultObj = new GameObject[3];
    public Animator[] resultAnim = new Animator[3];
    public SpriteRenderer[] resultSprites = new SpriteRenderer[3];
    public TextMeshPro[] resultTitle = new TextMeshPro[3];
    public TextMeshPro[] resultText = new TextMeshPro[3];

    public GameObject[] resultSkillObj = new GameObject[6];
    public SpriteRenderer[] resultSkillArrowObj = new SpriteRenderer[3];
    public TextMeshPro[] resultSkillText = new TextMeshPro[3];
    public SpriteRenderer[] resultSkillOutline = new SpriteRenderer[6];
    public Sprite[] outlineSprite = new Sprite[2];

    public GameObject cancleBtn;

    private int[] curOpt = {-1, -1, -1 };  //선택시, 작동할 동작
                                        // 0 : 아이템 강화
                                        // 1 : 능력치 강화
                                        // 2 : 스킬 강화
                                        // 3 : 
    
    private Skill[,] skillArr = new Skill[3, 2];
    private int[,,] infoArr = new int[3, 3, 2]; //강화될 캐릭터의 idx, statType, val

    private int[] randomCharacterArr = { -1, -1, -1 };
    private int[] randomValArr = { -1,-1,-1 };
    List<int> randomList = new List<int>();
    private int randomLen;

    public List<upgradeReader> upgradeReaderList = new List<upgradeReader>();

    public List<int> upgradeChapterLen = new List<int>();
    public List<int> downgradeChapterLen = new List<int>();
    public List<int> bothgradeChapterLen = new List<int>();

    public List<upgradePacket> upgradeList = new List<upgradePacket>();
    public List<upgradePacket> downgradeList = new List<upgradePacket>();
    public List<upgradePacket> bothgradeList = new List<upgradePacket>();

    public bool active = false;

    private List<string> tempStringList = new List<string>();

    public bool getActive() { return active; }

    public void RandomResultOnOff(bool onOff)
    {
        active = onOff;


        if (onOff)
        {
            this.transform.position = new Vector3(-500f, 0f, 0f);
            upDownManager.Instance.randomResultStart();

            TalkManager.Instance.saveLastDesc();
            TalkManager.Instance.setDescClickLock(true);
            TalkManager.Instance.setDescIdx(319);
        }
        else
        {
            this.transform.position = new Vector3(-1000f, 500f, 0f);
            upDownManager.Instance.randomResultEnd();

            TalkManager.Instance.setDescClickLock(false);
            TalkManager.Instance.updateTalkByLock(false);
            TalkManager.Instance.setDescLastDesc();

        }
    }

    public void hoverInCancleBtn() { }
    public void hoverOutCancleBtn() { }
    public void clickCancleBtn() { }

    public void hoverInResultObj(int idx)
    {
        resultObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        if(curOpt[idx] == 0)
        {
            ToolBarManager.Instance.setToolBar(itemManager.Instance.getItemFromBag(3, randomCharacterArr[idx]));
        }
        if (curOpt[idx] == 1)
        {
            ToolBarManager.Instance.setToolBar(CharacterManager.Instance.getCharacter(randomCharacterArr[idx] % 4));
            for (int i = 0; i < 3; i++)
            {
                if (infoArr[idx, i, 0] >= 0)
                {
                    ToolBarManager.Instance.setExtraToolbar(i, typeToExtraToolbarIdx(infoArr[idx, i, 0]));
                }
            }
        }
    }

    public int typeToExtraToolbarIdx(int idx) {
        if (idx == 0) return 4;
        if (idx == 1) return 5;

        if (idx == 4) return 3;
        if (idx == 5) return 0;
        if (idx == 6) return 1;
        if (idx == 7) return 2;
        return -1;
    }

    public void hoverOutResultObj(int idx) {
        resultObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void initRandomArr() {
        for (int i = 0; i < curOpt.Length; i++) curOpt[i] = -1;
        randomList.Clear();
        randomLen = 0; 
        for (int i = 0; i < randomValArr.Length; i++) randomValArr[i] = -1;
        for (int i = 0; i < randomCharacterArr.Length; i++) randomCharacterArr[i] = -1;
        for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) for (int k = 0; k < 2; k++) infoArr[i, j, k] = -1;
    }
    public void getRandomCharacter(int dupMax) //존재하는 캐릭터로 중복
    {
        int randomLen = 0;
        int[] existCharacterArr = { -1, -1, -1, -1 };

        for (int i = 0; i < 4; i++)
        {
            if (CharacterManager.Instance.getCharacter(i) != null)
            {
                for (int j = 0; j < dupMax; j++) { randomList.Add(i + j * 4); }
                randomLen += dupMax;
            }
        }

        for (int i = randomLen - 1; i > 0; i--)
        {
            int k = Random.Range(0, i + 1);
            int temp = randomList[k];
            randomList[k] = randomList[i];
            randomList[i] = temp;
        }
        for (int i=0;i<3;i++) {
            if (i < randomLen)
            {
                randomCharacterArr[i] = randomList[i];
            }
            else { randomCharacterArr[i] = -1; }
        } 
    }

    public void getRandomInfo(int depth, int eventType)
    {
        randomList.Clear();
        
        if(eventType == 0) {
            for (int i = upgradeChapterLen[depth]; i <upgradeChapterLen[depth+1];i++ ) {
                randomList.Add(i);
            }
        }
        if (eventType == 1)
        {
            for (int i = bothgradeChapterLen[depth]; i < bothgradeChapterLen[depth + 1]; i++)
            {
                randomList.Add(i);
            }
        }
        if (eventType == 2)
        {
            for (int i = downgradeChapterLen[depth]; i < downgradeChapterLen[depth + 1]; i++)
            {
                randomList.Add(i);
            }
        }
        for (int i = randomList.Count - 1; i > 0; i--)
        {
            int k = Random.Range(0, i + 1);
            int temp = randomList[k];
            randomList[k] = randomList[i];
            randomList[i] = temp;
        }

        upgradePacket tempPacket = new upgradePacket(0,0,0,0,0,0,0,0,0,0,0);
        for (int i = 0; i < 3; i++)
        {
            if (eventType == 0) tempPacket = upgradeList[randomList[i]];
            if (eventType == 1) tempPacket = bothgradeList[randomList[i]];
            if (eventType == 2) tempPacket = downgradeList[randomList[i]];
            for (int j = 0; j < 3; j++)
            {
                infoArr[i, j, 0] = tempPacket.val[j * 2];
                infoArr[i, j, 1] = tempPacket.val[j * 2 + 1];
            }
            if (tempPacket.type == 0) { 
                resultObj[i].GetComponent<Animator>().Play("upgrade");
            }
            if (tempPacket.type == 1)
            {
                resultObj[i].GetComponent<Animator>().Play("bothgrade");
            }
            if (tempPacket.type == 2)
            {
                resultObj[i].GetComponent<Animator>().Play("downgrade");
            }
        }
    }

    public void makeRandomCharacterInfo(int depth, int eventType)
    {
        setChoiceNum(3);
        initRandomArr();
        getRandomCharacter(3);
        getRandomInfo(depth,eventType);

        curOpt[0] = 1;
        curOpt[1] = 1;
        curOpt[2] = 1;

        for (int i = 0; i < 3; i++)
        {
            if (randomCharacterArr[i] >= 0)
            {
                printCharacterInfo(i, CharacterManager.Instance.getCharacter(randomCharacterArr[i] % 4));//, 0,10,1,10010,2,-10010);
            }
        }
        RandomResultOnOff(true);
    }
    public void makeRandomCharacterInfo(int characterIdx, int depth, int eventType)
    {
        setChoiceNum(3);
        initRandomArr();

        randomCharacterArr[0] = characterIdx;
        randomCharacterArr[1] = characterIdx + 4;
        randomCharacterArr[2] = characterIdx + 8;

        getRandomInfo(depth, eventType);

        curOpt[0] = 1;
        curOpt[1] = 1;
        curOpt[2] = 1;

        for (int i = 0; i < 3; i++)
        {
            if (randomCharacterArr[i] >= 0)
            {
                printCharacterInfo(i, CharacterManager.Instance.getCharacter(randomCharacterArr[i] % 4));//, 0,10,1,10010,2,-10010);
            }
        }
        RandomResultOnOff(true);
    }

    public void makeRandomSkillUpgrade()
    {
        initRandomArr();
        getRandomCharacter(2); //스킬 강화 Max면 안되도록 변경해야함;;

        randomCharacterArr[0] = -1;
        randomCharacterArr[1] = -1;
        randomCharacterArr[2] = -1;

        curOpt[0] = 2; curOpt[1] = 2; curOpt[2] = 2;

        int chk = 0;

        for (int i = 0; i < randomList.Count; i++)
        {
            if (CharacterManager.Instance.getCharacter(randomList[i] % 4).getSkillIdx(randomList[i] / 4) <
                CharacterManager.Instance.getCharacter(randomList[i] % 4).getDestiny().getMaxSkillIdx(randomList[i] / 4))
            {
                randomCharacterArr[chk] = randomList[i];
                chk += 1;
                if (chk == 3) break;
            }
        }
        if (chk == 0)
        {
            makeRandomCharacterInfo(7,1); //스킬이 다 max일경우 강화 이벤트로 변경
        }
        else
        {
            setChoiceNum(chk);

            for (int i = 0; i < chk; i++)
            {
                printCharacterSkill(i, CharacterManager.Instance.getCharacter(randomCharacterArr[i] % 4),
                    randomCharacterArr[i] / 4);
                resultObj[i].GetComponent<Animator>().Play("skill" + (randomCharacterArr[i]/4).ToString());
            }
            RandomResultOnOff(true);
        }
    }

    public void makeRandomSkillUpgrade(int idx)
    {
        initRandomArr();

        randomCharacterArr[0] = -1;
        randomCharacterArr[1] = -1;
        randomCharacterArr[2] = -1;

        randomList.Add(idx);
        randomList.Add(idx + 4);

        curOpt[0] = 2; curOpt[1] = 2; curOpt[2] = 2;

        int chk = 0;

        for (int i = 0; i < randomList.Count; i++)
        {
            if (CharacterManager.Instance.getCharacter(randomList[i] % 4).getSkillIdx(randomList[i] / 4) <
                CharacterManager.Instance.getCharacter(randomList[i] % 4).getDestiny().getMaxSkillIdx(randomList[i] / 4))
            {
                randomCharacterArr[chk] = randomList[i];
                chk += 1;
                if (chk == 3) break;
            }
        }
        if (chk == 0)
        {
            makeRandomCharacterInfo(idx, 7, 1); // 스킬 강화횟수가 Max일경우, 강화 이벤트로 변경. 
        }
        else
        {
            setChoiceNum(chk);

            for (int i = 0; i < chk; i++)
            {
                printCharacterSkill(i, CharacterManager.Instance.getCharacter(randomCharacterArr[i] % 4),
                    randomCharacterArr[i] / 4);
                resultObj[i].GetComponent<Animator>().Play("skill" + (randomCharacterArr[i] / 4).ToString());
            }
            RandomResultOnOff(true);
        }
    }

    public void getRandomItem(int dupMax)
    {
        int randomLen = 0;

        for (int i = 0; i < itemManager.Instance.getItemMaxNum(); i++)
        {
            if (itemManager.Instance.getItemExistArr(3, i))
            {
                for (int j = 0; j < dupMax; j++) { randomList.Add(i + j * itemManager.Instance.getItemMaxNum()); }
                randomLen += dupMax;
            }
        }

        for (int i = randomLen - 1; i > 0; i--)
        {
            int k = Random.Range(0, i + 1);
            int temp = randomList[k];
            randomList[k] = randomList[i];
            randomList[i] = temp;
        }
        randomCharacterArr[0] = randomList[0];
        randomCharacterArr[1] = randomList[1];
        randomCharacterArr[2] = randomList[2];
    }

    public void makeItemUpgrade()
    {
        initRandomArr();
        getRandomItem(1);
        
        printItem(0, itemManager.Instance.getItemFromBag(3, randomCharacterArr[0]), 1);
        printItem(1, itemManager.Instance.getItemFromBag(3, randomCharacterArr[1]), 3);
        printItem(2, itemManager.Instance.getItemFromBag(3, randomCharacterArr[2]), 5);
        resultObj[0].GetComponent<Animator>().Play("fire0");
        resultObj[1].GetComponent<Animator>().Play("fire1");
        resultObj[2].GetComponent<Animator>().Play("fire2");
        setChoiceNum(3);
        curOpt[0] = 0; curOpt[1] = 0; curOpt[2] = 0;
        RandomResultOnOff(true);
    }

    public void makeItemUpgrade_onlyOne()
    {
        initRandomArr();
        getRandomItem(1);

        printItem(0, itemManager.Instance.getItemFromBag(3, randomCharacterArr[0]), 1);
        printItem(1, itemManager.Instance.getItemFromBag(3, randomCharacterArr[0]), 3);
        printItem(2, itemManager.Instance.getItemFromBag(3, randomCharacterArr[0]), 5);
        resultObj[0].GetComponent<Animator>().Play("fire0");
        resultObj[1].GetComponent<Animator>().Play("fire1");
        resultObj[2].GetComponent<Animator>().Play("fire2");
        setChoiceNum(3);
        curOpt[0] = 0; curOpt[1] = 0; curOpt[2] = 0;
        RandomResultOnOff(true);
    }

    public void makeItemUpgrade(int idx)
    {
        Debug.Log("?");
        initRandomArr();
        randomCharacterArr[0] = idx;
        randomCharacterArr[1] = idx;
        randomCharacterArr[2] = idx;

        printItem(0, itemManager.Instance.getItemFromBag(3, randomCharacterArr[0]), 1);
        printItem(1, itemManager.Instance.getItemFromBag(3, randomCharacterArr[1]), 3);
        printItem(2, itemManager.Instance.getItemFromBag(3, randomCharacterArr[2]), 5);
        resultObj[0].GetComponent<Animator>().Play("fire0");
        resultObj[1].GetComponent<Animator>().Play("fire1");
        resultObj[2].GetComponent<Animator>().Play("fire2");
        setChoiceNum(3);
        curOpt[0] = 0; curOpt[1] = 0; curOpt[2] = 0;
        RandomResultOnOff(true);
    }

    public void setChoiceNum(int idx)
    {
        if (idx == 1)
        {
            resultEntity[0].transform.localPosition = new Vector3(0f, 0f, 0f);
            resultEntity[1].transform.localPosition = new Vector3(0f, -500f, 0f);
            resultEntity[2].transform.localPosition = new Vector3(0f, -500f, 0f);
        }
        if (idx == 2)
        {
            resultEntity[0].transform.localPosition = new Vector3(-50f, 0f, 0f);
            resultEntity[1].transform.localPosition = new Vector3(50f, 0f, 0f);
            resultEntity[2].transform.localPosition = new Vector3(0f, -500f, 0f);
        }
        if (idx == 3) {
            resultEntity[0].transform.localPosition = new Vector3(-100f, 0f, 0f);
            resultEntity[1].transform.localPosition = new Vector3(0f, 0f, 0f);
            resultEntity[2].transform.localPosition = new Vector3(100f, 0f, 0f);
        }
    }

    public void printItem(int idx, Item item, int val)
    {
        //캐릭터 off
        resultAnim[idx].GetComponent<SpriteRenderer>().enabled = false;
        
        //skill off
        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillObj[idx * 2].GetComponent<BoxCollider2D>().enabled = false;
        resultSkillObj[idx * 2 + 1].GetComponent<BoxCollider2D>().enabled = false;
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillArrowObj[idx].enabled = false;
        resultSkillText[idx].text = "";

        resultSprites[idx].enabled = true;
        resultSprites[idx].sprite = itemManager.Instance.getItemSprite(item.getType(), item.getIdx());
        resultTitle[idx].text = item.getItemName();
        string[] arr = { "#FFFFFF", "#FF666E", "#FF1621" };
        resultText[idx].text = "<color="+ arr[idx] +">-"+ TalkManager.Instance.getDesc(316 + idx)+"-</color>\n";
        resultText[idx].text += item.getContent_upgrade(val);
    }

    public void printCharacterSkill(int idx, Character character, int skillIdx)
    {
        //item Off, character off
        resultSprites[idx].enabled = false;
        resultTitle[idx].text = "";
        resultText[idx].text = "";

        //skill active
        resultAnim[idx].runtimeAnimatorController = character.getAnimator(true);
        resultAnim[idx].GetComponent<SpriteRenderer>().enabled = true;

        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillObj[idx * 2].GetComponent<BoxCollider2D>().enabled = true;
        resultSkillObj[idx * 2 + 1].GetComponent<BoxCollider2D>().enabled = true;
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = true;

        resultSkillObj[idx * 2].transform.localPosition = new Vector3(-18f, -8f, 0f);
        resultSkillObj[idx * 2 + 1].transform.localPosition = new Vector3(18f, -8f, 0f);
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];

        skillArr[idx, 0] = character.skillUse(skillIdx);//character.getDestiny().findSkill(character.getSkillIdx(skillIdx));
        skillArr[idx, 1] = character.getDestiny().findSkill(character.getSkillIdx(skillIdx) + 2);
        /*
        if (skillArr[idx, 0].getSkillUpgradeNum() + 1 ==
            CharacterManager.Instance.getCharacter(randomList[idx] % 4).getDestiny().getMaxSkillIdx(randomList[idx] / 4))
        {
            skillArr[idx, 1].setSkillUpgradeNum(999);
        }
        else
        {
            skillArr[idx, 1].setSkillUpgradeNum(skillArr[idx, 0].getSkillUpgradeNum() + 1);
        }
        */
        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().sprite = skillArr[idx, 0].getSprite(1);
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().sprite = skillArr[idx, 1].getSprite(1);

        resultSkillArrowObj[idx].enabled = true;
        resultSkillText[idx].text = TalkManager.Instance.getDesc(314 + skillIdx);
    }

    public void hoverInSkill(int idx)
    {
        resultSkillOutline[idx].sprite = outlineSprite[1];
        ToolBarManager.Instance.setToolBar(skillArr[idx / 2, idx % 2]);
    }
    public void hoverOutSkill(int idx)
    {
        resultSkillOutline[idx].sprite = outlineSprite[0];
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void printCharacterInfo(int idx, Character character)//, int infoType0, long val0, int infoType1, long val1, int infoType2, long val2 )
    {

        resultSprites[idx].enabled = false;
        resultTitle[idx].text = "";
        resultText[idx].text = "";

        //skill active
        resultAnim[idx].GetComponent<SpriteRenderer>().enabled = true;
        resultAnim[idx].runtimeAnimatorController = character.getAnimator(true);

        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillObj[idx * 2].GetComponent<BoxCollider2D>().enabled = true;
        resultSkillObj[idx * 2 + 1].GetComponent<BoxCollider2D>().enabled = true;
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = true;

        resultSkillObj[idx * 2].transform.localPosition = new Vector3(-14f, -8f, 0f);
        resultSkillObj[idx * 2 + 1].transform.localPosition = new Vector3(14f, -8f, 0f);
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];

        skillArr[idx, 0] = character.skillUse(0);//character.getDestiny().findSkill(character.getSkillIdx(skillIdx));
        skillArr[idx, 1] = character.skillUse(1);

        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().sprite = skillArr[idx, 0].getSprite(1);
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().sprite = skillArr[idx, 1].getSprite(1);

        resultSkillArrowObj[idx].enabled = false;
        resultSkillText[idx].text = "";

        for (int i=0;i<3;i++)
        {
            if(infoArr[idx, i, 0] < 0 ) { break; }

            if (i > 0) resultSkillText[idx].text += "\n<size=15>\n</size>";
            if (infoArr[idx, i, 1] > 10000)     resultSkillText[idx].text += changeStatToString(infoArr[idx, i, 0], character, infoArr[idx, i, 1] - 10000, true);
            else if (infoArr[idx, i, 1] < -10000) resultSkillText[idx].text += changeStatToString(infoArr[idx, i, 0], character, infoArr[idx, i, 1] + 10000, true);
            else resultSkillText[idx].text += changeStatToString(infoArr[idx, i, 0], character, infoArr[idx, i, 1], false);
        }
        /*
        if (val0 != 0)
        {
            if(val0 > 10000) resultText[idx].text += changeStatToString(infoType0, character, val0 - 10000, true);
            else if(val0 < -10000) resultText[idx].text += changeStatToString(infoType0, character, val0 + 10000, true);
            else resultText[idx].text += changeStatToString(infoType0, character, val0, false);
        }
        if (val1 != 0)
        {
            resultText[idx].text += "\n<size=15>\n</size>";
            if (val1 > 10000) resultText[idx].text += changeStatToString(infoType1, character, val1 - 10000, true);
            else if (val1 < -10000) resultText[idx].text += changeStatToString(infoType1, character, val1 + 10000, true);
            else resultText[idx].text += changeStatToString(infoType1, character, val1, false);
        }
        if (val2 != 0)
        {
            resultText[idx].text += "\n<size=15>\n</size>";
            if (val2 > 10000) resultText[idx].text += changeStatToString(infoType2, character, val2 - 10000, true);
            else if (val2 < -10000) resultText[idx].text += changeStatToString(infoType2, character, val2 + 10000, true);
            else resultText[idx].text += changeStatToString(infoType2, character, val2, false);
        }
        */
    }
    public string changeStatToString(int opt, Character character, long changeVal, bool percent)
    {
        // 0 : 체력 1 : 최대 체력 4: 방어도 5: 공격력 6:필연성 7:스피드
        // => 공격력, 마법감응력, 스피드, 방어도, HP, 최대 HP

        long initVal = 0;
        long originChangeVal = changeVal;
        

        if (opt == 0) {
            opt = 4;
            initVal = character.getHp();
        }
        else if (opt == 1) {
            opt = 5;
            initVal = character.getMaxHp();
        }
        else if (opt == 4) {
            opt = 3;
            initVal = character.getArmor();
        }
        else if (opt == 5) {
            opt = 0;
            initVal = character.getPhyAtk();
        }
        else if (opt == 6) {
            opt = 1;
            initVal=character.getMagAtk();
        }
        else if (opt == 7) {
            opt = 2;
            initVal = character.getSpeed();
        }

        if (percent) { changeVal = initVal * changeVal / 100; }
        string returnString = "<color=#" + TalkManager.Instance.getAddValColor(opt) + ">" + TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(opt)) + "</color>\n";

        if (originChangeVal > 0)
        {
            if (opt < 3 && initVal + changeVal > 99) //능력치 3개고, max넘을 경우
            {
                returnString += "<color=#8CFF64>" + initVal.ToString() + " -> 99";
            }
            else if (opt == 4 && initVal + changeVal > character.getMaxHp())
            {
                returnString += "<color=#8CFF64>" + initVal.ToString() + " -> " + (character.getMaxHp()).ToString();
            }
            else
            {
                returnString += "<color=#8CFF64>" + initVal.ToString() + " -> " + (initVal + changeVal).ToString();
            }

            returnString += " (+" + originChangeVal.ToString();
        }
        else if (originChangeVal < 0) 
        {
            returnString += "<color=#FF6464>" + initVal.ToString() + " -> ";
            if (opt > 3 && initVal + changeVal < 1) // hp or maxHp
            {
                returnString += "1";
            }
            else if (initVal + changeVal >= 0)
            {
                returnString += (initVal + changeVal).ToString();
            }
            else { returnString += "0"; }

            returnString += " (" + originChangeVal.ToString();
           
        }

        if (percent) returnString += "%";
        returnString += ")</color>";

        return returnString;
    }

    public void clickResultObj(int idx)
    {
        if (curOpt[idx] == 0) // 아이템 강화
        {
            if (idx == 0)
            {
                itemManager.Instance.upgradeItem(randomCharacterArr[idx], 1);
            }
            if (idx == 1)
            {
                if ( Random.Range(0, 2) >= 1) {
                    itemManager.Instance.upgradeItem(randomCharacterArr[idx], 3);
                } 
            }
            if(idx == 2)
            {
                if (Random.Range(0, 2) >= 1)
                {
                    itemManager.Instance.upgradeItem(randomCharacterArr[idx], 5);
                }
                else
                {
                    itemManager.Instance.useItem(3, randomCharacterArr[idx]);
                }
            }
            
        }
        if (curOpt[idx] == 1) // 능력치 강화
        {
            for (int i = 0; i < 3; i++)
            {
                if (infoArr[idx, i, 0] >= 0) {
                    if (infoArr[idx, i, 1] > 0) {
                        CharacterManager.Instance.getCharacter(randomCharacterArr[idx] % 4).upGrade(infoArr[idx, i, 0], infoArr[idx, i, 1]);
                    }
                    else if(infoArr[idx, i, 1] < 0)
                    {
                        CharacterManager.Instance.getCharacter(randomCharacterArr[idx] % 4).downGrade(infoArr[idx, i, 0], infoArr[idx, i, 1]);
                    }
                }
            }
        }
        if (curOpt[idx] == 2) // 스킬 강화
        {
            CharacterManager.Instance.getCharacter(randomCharacterArr[idx] % 4).
            upgradeSkill(2 + CharacterManager.Instance.getCharacter(randomCharacterArr[idx] % 4).getSkillIdx(randomCharacterArr[idx] / 4));
        }
        RandomResultOnOff(false);
    }



}
