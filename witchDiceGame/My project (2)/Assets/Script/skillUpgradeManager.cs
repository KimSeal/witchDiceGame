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
    public GameObject cancleButton;
    public Sprite[] cancleButtonSprite = new Sprite[3];
    public SpriteRenderer newDiceBack;
    public Sprite[] newDiceBackSprite = new Sprite[2];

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

    public void updateCharacter(int idx, ref Character characterTemp) //curCharacter update
    {
        if (jsonDataManager.Instance.getUpgradeSkillIdx(idx) >= 0)
        {
            characterTemp.setSkillIdx(jsonDataManager.Instance.getUpgradeSkillIdx(idx), 2 + jsonDataManager.Instance.getUpgradeSkillIdx(idx));
            characterTemp.upgradeSkill(2 + jsonDataManager.Instance.getUpgradeSkillIdx(idx));
            if (jsonDataManager.Instance.getUpgradeSkillDiceActive(idx) == 1)
            {
                characterTemp.skillDiceUpgrade(jsonDataManager.Instance.getUpgradeSkillIdx(idx),
                    jsonDataManager.Instance.getUpgradeSkillDice(idx, 0), jsonDataManager.Instance.getUpgradeSkillDice(idx, 1), 
                    jsonDataManager.Instance.getUpgradeSkillDice(idx, 2), jsonDataManager.Instance.getUpgradeSkillDice(idx, 3));
            }

        }
    }

    public void updateAll()
    {
        if (curCharacter == 0)
        {
            characterArrow[0].GetComponent<Animator>().Play("downArrow");
            characterButton[0].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            characterArrow[1].GetComponent<Animator>().Play("Empty");
            characterButton[1].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
        }
        else
        {
            characterArrow[1].GetComponent<Animator>().Play("downArrow");
            characterButton[1].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            characterArrow[0].GetComponent<Animator>().Play("Empty");
            characterButton[0].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
        }

        if (curSkill == -1)
        {
            skillArrow[0].GetComponent<Animator>().Play("Empty");
            skillArrow[1].GetComponent<Animator>().Play("Empty");
            skillButton[0].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            skillButton[1].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
        }
        else
        {
            skillArrow[curSkill].GetComponent<Animator>().Play("downArrow");
            skillArrow[(curSkill+1) % 2].GetComponent<Animator>().Play("Empty");

            skillButton[curSkill].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            skillButton[(curSkill + 1) % 2].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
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
        if (jsonDataManager.Instance.getUpgradeSkillDiceActive(curCharacter) == 1)
        {
            for (int i = 0; i < 4; i++)
            {
                if (jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, i) <= 0)
                {
                    newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_0");
                }
                else
                {
                    newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" +
                          jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, i).ToString());
                }
                newDiceArr[i].GetComponent<SpriteRenderer>().sprite = newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite;
            }
            if (jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 0) != -1 &&
            jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 1) != -1 &&
            jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 2) != -1 &&
            jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 3) != -1)
            {
                cancleButton.GetComponent<SpriteRenderer>().sprite = cancleButtonSprite[1];
            }
            else
            {
                cancleButton.GetComponent<SpriteRenderer>().sprite = cancleButtonSprite[2];
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                newDiceButtonArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_0");
                if (curSkill >= 0)
                {
                    newDiceArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_" +
                        new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill + 2)).getNeedDice(i).ToString());
                }
                else
                {
                    newDiceArr[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/diceImage/needDice_0");
                }
            }
            cancleButton.GetComponent<SpriteRenderer>().sprite = cancleButtonSprite[0];
        }

        if (curSkill >= 0)
        {
            skillDesc[0].text = new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill)).getCommand(0);
            skillDesc[1].text = new Skill(curCharacterArr[curCharacter].getDestiny().findSkill(curSkill + 2)).getCommand(0);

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
        
        if (jsonDataManager.Instance.getUpgradeSkillIdx(curCharacter) == idx)
        {
            jsonDataManager.Instance.setUpgradeSkillIdx(curCharacter, -1);
            curSkill = -1;
        }
        else
        {
           
            jsonDataManager.Instance.setUpgradeSkillIdx(curCharacter, idx);
            curSkill = idx;
        }
        updateAll();
    }

    public void hoverInCharacter(int idx)
    {
        if (curCharacterArr[idx] != null) {
            if (idx == curCharacter)
            {
                ToolBarManager.Instance.setToolBarStat(7 + idx);
            }
            else
            {
                ToolBarManager.Instance.setToolBar(curCharacterArr[idx]);
            }
            characterButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        } 
    }
    public void hoverOutCharacter()
    {
      
        {
            ToolBarManager.Instance.toolBarOnOff(0);
            if (curCharacterArr[0] != null) characterButton[0].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
            if (curCharacterArr[1] != null) characterButton[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        }
    }
    public void clickCharacter(int idx)
    {
        if (idx == 0 && curCharacterArr[0] == null)
        {
            return;
        }
        curCharacter = idx;
        curSkill = jsonDataManager.Instance.getUpgradeSkillIdx(curCharacter);
        hoverInCharacter(idx);
        updateAll();
    }

    public void hoverInNewDice(int idx)
    {
        ToolBarManager.Instance.setToolBarStat(14);
        //ToolBarManager.Instance.activeToolBarNeedDice(true);
        newDiceButtonArr[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutNewDice()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        //ToolBarManager.Instance.activeToolBarNeedDice(false);
        for(int idx=0;idx<4;idx++) newDiceButtonArr[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickNewDice(int idx)
    {

    }
    public void hoverInRerollButton()
    {
        ToolBarManager.Instance.setToolBarStat(13);
        rerollButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutRerollButton()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        rerollButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickRerollButton()
    {
        int diceNum = Random.Range(1, 5);
        for (int i = 0; i < 4; i++)
        {
            if (i < diceNum)
            {
                jsonDataManager.Instance.setUpgradeSkillDice(curCharacter, i, randomToDice(Random.Range(1, 18)));
            }
            else
            {
                jsonDataManager.Instance.setUpgradeSkillDice(curCharacter, i, 0);
            }
        }
        jsonDataManager.Instance.setUpgradeSkillDiceActive(curCharacter, 1);
        updateAll();
    }

    public void hoverInCancleButton()
    {
        if (jsonDataManager.Instance.getUpgradeSkillDiceActive(curCharacter) == 1)
        {
            ToolBarManager.Instance.setToolBarStat(15);
        }
        else
        {
            ToolBarManager.Instance.setToolBarStat(16);
        }
        cancleButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutCancleButton()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        cancleButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickCancleButton()
    {
        if (jsonDataManager.Instance.getUpgradeSkillDiceActive(curCharacter) == 1)
        {
            jsonDataManager.Instance.setUpgradeSkillDiceActive(curCharacter, 0);
        }
        else if(jsonDataManager.Instance.getUpgradeSkillDice(curCharacter,  0) != -1 &&
            jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 1) != -1 &&
            jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 2) != -1 &&
            jsonDataManager.Instance.getUpgradeSkillDice(curCharacter, 3) != -1 )
        {
            jsonDataManager.Instance.setUpgradeSkillDiceActive(curCharacter, 1);
        }
        else
        {
            fullUI.showFull(306);
        }
        updateAll();
        hoverInCancleButton();
        
    }

    public int randomToDice(int val)
    {
        if (val <= 9) return val;
        else if (val >= 14) return val + 8;
        else if(val >=10) return val + 2;
        return 0;
    }

    public void enterSkillUpgrade()
    {
        curCharacter = 1;
        curSkill = jsonDataManager.Instance.getUpgradeSkillIdx(curCharacter);
        if (jsonDataManager.Instance.getCharacterSelect(0) == 0 || 
            jsonDataManager.Instance.getChapterRead(4, 1) == 0)
        {            
            characterButton[0].GetComponent<BoxCollider2D>().enabled = false;
            characterButton[0].GetComponent<SpriteRenderer>().enabled = false;

            jsonDataManager.Instance.SavePlayerDataToJson();
        }
        else
        {
            curSkill = jsonDataManager.Instance.getUpgradeSkillIdx(curCharacter);
            characterButton[0].GetComponent<BoxCollider2D>().enabled = true;
            characterButton[0].GetComponent<SpriteRenderer>().enabled = true;
        }

        if (jsonDataManager.Instance.getChapterRead(4, 2) != 2)
        {
            for (int i=0;i<4;i++)
            {
                newDiceButtonArr[i].GetComponent<BoxCollider2D>().enabled = false;
                newDiceButtonArr[i].GetComponent<SpriteRenderer>().enabled = false;
            }
            rerollButton.GetComponent<CircleCollider2D>().enabled = false;
            rerollButton.GetComponent<SpriteRenderer>().enabled = false;
            cancleButton.GetComponent<CircleCollider2D>().enabled = false;
            cancleButton.GetComponent<SpriteRenderer>().enabled = false;
            newDiceBack.sprite = newDiceBackSprite[0];
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                newDiceButtonArr[i].GetComponent<BoxCollider2D>().enabled = true;
                newDiceButtonArr[i].GetComponent<SpriteRenderer>().enabled = true;
            }
            rerollButton.GetComponent<CircleCollider2D>().enabled = true;
            rerollButton.GetComponent<SpriteRenderer>().enabled = true;
            cancleButton.GetComponent<CircleCollider2D>().enabled = true;
            cancleButton.GetComponent<SpriteRenderer>().enabled = true;
            newDiceBack.sprite = newDiceBackSprite[1];
        }
        
        hoverOutSkillButton();
        hoverOutCharacter();
        hoverOutNewDice();
        hoverOutRerollButton();
        hoverOutCancleButton();

        updateAll();

        if (curCharacterArr[0] != null) {
            characterButton[0].GetComponent<Animator>().runtimeAnimatorController = curCharacterArr[0].getAnimator(true);
        }
        else
        {
            characterButton[0].GetComponent<Animator>().runtimeAnimatorController =
            Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
        }
        characterButton[1].GetComponent<Animator>().runtimeAnimatorController = curCharacterArr[1].getAnimator(true);
    }
    public void exitSkillUpgrade()
    {
        hoverOutNewDice();
    }

}
