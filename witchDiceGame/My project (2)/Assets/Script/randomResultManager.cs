using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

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

    private Skill[,] skillArr = new Skill[3, 2];

    public void hoverInCancleBtn() { }
    public void hoverOutCancleBtn() { }
    public void clickCancleBtn() { }

    public void hoverInResultObj(int idx)
    {
        resultObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutResultObj(int idx) {
        resultObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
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
        resultText[idx].text = item.getContent_upgrade(val);
    }

    public void printCharacterSkill(int idx, Character character, int skillIdx)
    {
        //item Off, character off
        resultSprites[idx].enabled = false;
        resultTitle[idx].text = "";
        resultText[idx].text = "";

        //skill active
        resultAnim[idx].runtimeAnimatorController = character.getAnimator(true);

        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillObj[idx * 2].GetComponent<BoxCollider2D>().enabled = true;
        resultSkillObj[idx * 2 + 1].GetComponent<BoxCollider2D>().enabled = true;
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().enabled = true;
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = true;

        skillArr[idx, 0] = character.getDestiny().findSkill(character.getSkillIdx(skillIdx));
        skillArr[idx, 1] = character.getDestiny().findSkill(character.getSkillIdx(skillIdx + 2));

        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().sprite = CharacterManager.Instance.getSkillImage(skillArr[idx, 0]);
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().sprite = CharacterManager.Instance.getSkillImage(skillArr[idx, 1]);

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

    public void printCharacterInfo(int idx, Character character, int infoType0, long val0, int infoType1, long val1, int infoType2, long val2 )
    {
        //item Off, character off
        resultSprites[idx].enabled = false;
        resultTitle[idx].text = "";

        //skill off
        resultSkillObj[idx * 2].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillObj[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillObj[idx * 2].GetComponent<BoxCollider2D>().enabled = false;
        resultSkillObj[idx * 2 + 1].GetComponent<BoxCollider2D>().enabled = false;
        resultSkillOutline[idx * 2].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillOutline[idx * 2 + 1].GetComponent<SpriteRenderer>().enabled = false;
        resultSkillArrowObj[idx].enabled = false;
        resultSkillText[idx].text = "";

        resultAnim[idx].runtimeAnimatorController = character.getAnimator(true);
        resultText[idx].text = "";

        if(val0 != 0)
        {
            resultText[idx].text += changeStatToString(infoType0, character, val0);
        }
        if (val1 != 0)
        {
            resultText[idx].text += "\n" + changeStatToString(infoType1, character, val1);
        }
        if (val2 != 0)
        {
            resultText[idx].text += "\n" + changeStatToString(infoType2, character, val2);
        }
    }
    public string changeStatToString(int opt, Character character, long changeVal)
    {
        // 0 : 체력 1 : 최대 체력 4: 방어도 5: 공격력 6:필연성 7:스피드
        // => 공격력, 마법감응력, 스피드, 방어도, HP, 최대 HP

        long initVal = 0;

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
        string returnString = "<color=#" + TalkManager.Instance.getAddValColor(opt) + ">" + TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(opt)) + "</color>\n";
        
        if (changeVal > 0) { 
            returnString += "<color=#8CFF64>" + initVal.ToString() + " -> " + (initVal + changeVal).ToString() + "</color>"; 
        }
        else if(changeVal < 0 ){
            returnString += "<color=#FF6464>";

            returnString += initVal.ToString() + " -> ";
            if (initVal + changeVal >= 0) returnString += (initVal + changeVal).ToString();
            else { returnString += "0"; }

            returnString += "</color>";
        }

       
        return returnString;
    }

    public void clickResultObj(int idx)
    {

    }

}
