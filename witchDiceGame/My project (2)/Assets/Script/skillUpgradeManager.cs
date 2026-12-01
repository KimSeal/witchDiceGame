using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class skillUpgradeManager : MonoBehaviour
{
    private static skillUpgradeManager instance = null;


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

    public static skillUpgradeManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

    [SerializeField]
    public GameObject curSelectSkillObj;
    public TextMeshPro[] skillDesc = new TextMeshPro[2];
    public GameObject[] originDiceArr = new GameObject[4];
    public GameObject[] newDiceArr = new GameObject[4];
    public GameObject[] newDiceButtonArr = new GameObject[4];
    public GameObject rerollButton;

    public GameObject[] characterButton = new GameObject[2];
    public GameObject[] characterArrow = new GameObject[2];
    public GameObject[] skillButton = new GameObject[2];
    public GameObject[] skillButtonOutline = new GameObject[2];
    public GameObject[] skillArrow = new GameObject[2];
    public Sprite[] outlineSprite = new Sprite[2];
    private int curCharacter = 0;
    private int curSkill = -1;

    private Character[] curCharacterArr = new Character[2];

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void updateCharacter(ref Character characterTemp) //curCharacter update
    {
        if (jsonDataManager.Instance.getUpgradeSkillIdx() >= 0)
        {
            characterTemp.setSkillIdx(jsonDataManager.Instance.getUpgradeSkillIdx(), 2 + jsonDataManager.Instance.getUpgradeSkillIdx());
            characterTemp.upgradeSkill(2 + jsonDataManager.Instance.getUpgradeSkillIdx());
            characterTemp.skillDiceUpgrade(jsonDataManager.Instance.getUpgradeSkillIdx(),
                jsonDataManager.Instance.getUpgradeSkillDice(0), jsonDataManager.Instance.getUpgradeSkillDice(1), jsonDataManager.Instance.getUpgradeSkillDice(2), jsonDataManager.Instance.getUpgradeSkillDice(3));
        }
    }

    public void updateAll()
    {
        Debug.Log(curCharacter);
        Debug.Log(curSkill);

        if (curCharacter == 0)
        {
            characterArrow[0].GetComponent<Animator>().Play("downArrow");
            characterArrow[1].GetComponent<Animator>().Play("Empty");
        }
        else
        {
            characterArrow[1].GetComponent<Animator>().Play("downArrow");
            characterArrow[0].GetComponent<Animator>().Play("Empty");
        }

        if (curSkill == -1)
        {
            skillArrow[0].GetComponent<Animator>().Play("Empty");
            skillArrow[1].GetComponent<Animator>().Play("Empty");
        }
        else
        {
            skillArrow[curSkill].GetComponent<Animator>().Play("downArrow");
            skillArrow[(curSkill+1) % 2].GetComponent<Animator>().Play("Empty");
        }
        curCharacterArr[0] = CharacterManager.Instance.makeCurCharacter(0);
        curCharacterArr[1] = CharacterManager.Instance.makeCurCharacter(1);

        skillButton[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_"
               + new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(0)).getSkillName());
        skillButton[1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_"
            + new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(1)).getSkillName());

        if (curSkill >= 0)
        {
            curSelectSkillObj.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_"
                + new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill)).getSkillName());
        }
        else
        {
            curSelectSkillObj.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
        }
        for (int i = 0; i < 4; i++)
        {
            if (jsonDataManager.Instance.getUpgradeSkillDice(i) <= 0)
            {
                newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_0");
            }
            else
            {
                newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" +
                      jsonDataManager.Instance.getUpgradeSkillDice(i).ToString());
            }

            newDiceArr[i].GetComponent<SpriteRenderer>().sprite = newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite;
        }


        if (curSkill >= 0)
        {
            skillDesc[0].text = new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill)).getCommand();
            skillDesc[1].text = new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill + 2)).getCommand();

            for (int i = 0; i < 4; i++)
            {
                originDiceArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" +
                    new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill)).getNeedDice(i).ToString());
            }
        }
        else
        {
            skillDesc[0].text = "";
            skillDesc[1].text = "";
            
            for (int i = 0; i < 4; i++)
            {
                originDiceArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_0");
            }
        }
        
        

    }

    public void hoverInSkillButton(int opt)
    {
        if (curCharacter >= 0)
        {
            ToolBarManager.Instance.setToolBar(new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(opt)));
            skillButtonOutline[opt].GetComponent<SpriteRenderer>().sprite = outlineSprite[1];
        }
    }
    public void hoverOutSkillButton()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        skillButtonOutline[0].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
        skillButtonOutline[1].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
    }
    public void clickSkillButton(int idx)
    {
        
        if (jsonDataManager.Instance.getUpgradeSkillIdx() == idx)
        {
            jsonDataManager.Instance.setUpgradeSkillIdx(-1);
            curSkill = -1;
        }
        else
        {
           
            jsonDataManager.Instance.setUpgradeSkillIdx(idx);
            curSkill = idx;
        }
        updateAll();
    }

    public void hoverInCharacter(int idx)
    {
        ToolBarManager.Instance.setToolBar(curCharacterArr[idx]);
        characterButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutCharacter()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        characterButton[0].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        characterButton[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickCharacter(int idx)
    {
        
        jsonDataManager.Instance.setUpgradeSkillCharacter(idx);

        curCharacter = idx;
        updateAll();
    }

    public void hoverInNewDice(int idx)
    {
        ToolBarManager.Instance.activeToolBarNeedDice(true);
        newDiceButtonArr[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutNewDice()
    {
        ToolBarManager.Instance.activeToolBarNeedDice(false);
        for(int idx=0;idx<4;idx++) newDiceButtonArr[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickNewDice(int idx)
    {

    }
    public void hoverInRerollButton()
    {
        rerollButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutRerollButton()
    {
        rerollButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickRerollButton()
    {

    }

    public void enterSkillUpgrade()
    {
        curCharacter = jsonDataManager.Instance.getUpgradeSkillCharacter();
        curSkill = jsonDataManager.Instance.getUpgradeSkillIdx();

        updateAll();
        characterButton[0].GetComponent<Animator>().runtimeAnimatorController = curCharacterArr[0].getAnimator(true);
        characterButton[1].GetComponent<Animator>().runtimeAnimatorController = curCharacterArr[1].getAnimator(true);
    }
    public void exitSkillUpgrade()
    {
        hoverOutNewDice();
    }

}
