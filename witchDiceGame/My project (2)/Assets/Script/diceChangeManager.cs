using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class diceChangeManager : MonoBehaviour
{
    private static diceChangeManager instance = null;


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

    public static diceChangeManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

    [SerializeField]
    public GameObject[] diceChangeButton = new GameObject[6];
    public Animator[] diceChangeAnim = new Animator[6];
    public GameObject[] diceChangeUpDownEntity = new GameObject[6];
    public GameObject[] diceChangeUpButton = new GameObject[6];
    public Sprite[] diceChangeUpButtonSprite = new Sprite[6];
    public GameObject[] diceChangeDownButton = new GameObject[6];
    public Sprite[] diceChangeDownButtonSprite = new Sprite[6];
    public Sprite[] diceChangeSprite = new Sprite[6];

    public GameObject[] diceButtonOutline = new GameObject[6];
    public Sprite[] outlineSprite =new Sprite[2];

    public GameObject[] characterObj = new GameObject[4];
    public GameObject characterChangeButton;
    public Sprite[] characterChangeSprite = new Sprite[2];

    public GameObject[] skillObj = new GameObject[2];
    public GameObject[] skillOutline = new GameObject[2];

    public GameObject fireObj;
    public GameObject drawfObj;
    public GameObject woodObj;
    public GameObject remainNumObj;
    public GameObject witchObj;
    public Sprite[] woodSpriteArr = new Sprite[7];
    public GameObject[] remainObj = new GameObject[7];
    public Sprite[] remainNumSprite = new Sprite[10];

    public GameObject diceChangeBack;
    public Sprite[] diceChangeBackSprite = new Sprite[2];


    private int curCharacter = 0;
    private int fullCost = 0;
    private int[,] useCost = {{ 0, 0, 0, 0, 0, 0 },
                                { 0, 0, 0, 0, 0, 0 }};

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void hoverInWood()
    {
        ToolBarManager.Instance.setToolBarStat(6);
        woodObj.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        for (int i=0;i<6;i++)
        {
            diceButtonOutline[i].GetComponent<SpriteRenderer>().sprite = outlineSprite[1];
        }
    }
    public void hoverOutWood()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        woodObj.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        for (int i = 0; i < 6; i++)
        {
            diceButtonOutline[i].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
        }
    }
    public void clickWood()
    {
        for (int i=0;i<6;i++)
        {
            useCost[0, i] = 0;
            useCost[1,i] = 0;
            diceChangeAnim[i].Play("Fire", -1, 0f);
            characterObj[0].GetComponent<Animator>().Play("Hit", -1, 0f);
            characterObj[1].GetComponent<Animator>().Play("Hit", -1, 0f);
        }
        updateAll();
        hoverInWood();
    }

    public void hoverInUpDownButton(int idx)
    {

        hoverInDiceButton(idx % 10);
        //ex 05 : down 6th dice  ,  13 : up 4th dice
        if (idx / 10 == 1) // up
        {
            ToolBarManager.Instance.setToolBarStat(10);
            diceChangeUpButton[idx % 10].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        }
        else if(idx / 10 == 0) // down
        {
            ToolBarManager.Instance.setToolBarStat(11);
            diceChangeDownButton[idx % 10].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        }
    }
    public void hoverOutUpDownButton(int idx)
    {
        diceChangeUpButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        diceChangeDownButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        hoverOutDiceButton();
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void clickUpDownButton(int idx)
    {
        // ex 03 : down 4th dice    14 : up 5th dice
        if (idx / 10 == 0) // down
        {
            if (useCost[curCharacter, idx % 10] > 0) //now add num
            {
                useCost[curCharacter, idx % 10] -= 1;
            }
            else if (fullCost - getRemainCost() > 0)// now sub or no use num
            {
                if ((getDiceInitNum(idx % 10) - 1 + useCost[curCharacter, idx % 10] + 6) % 6 == 0)
                {
                    //더이상 아래로 못가는 경우
                    fullUI.showFull(140);
                    return;
                }
                else
                {
                    useCost[curCharacter, idx % 10] -= 1;
                }
            }
            else
            {
                fullUI.showFull(307);
                return;
            }
        }
        else if (idx / 10 == 1) // up
        {
            if (useCost[curCharacter, idx % 10] < 0) //now sub num
            {
                useCost[curCharacter, idx % 10] += 1;
            }
            else if (fullCost - getRemainCost() > 0)// now add or no use num
            {
                if ((getDiceInitNum(idx % 10) - 1 + useCost[curCharacter, idx % 10] + 6) % 6 == 5)
                {
                    //더이상 아래로 위로 못가는 경우
                    fullUI.showFull(140);
                    return;
                }
                else
                {
                    useCost[curCharacter, idx % 10] += 1;
                }
            }
            else
            {
                fullUI.showFull(307);
                return;
            }
        }

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                jsonDataManager.Instance.setDiceChangeCost(i, j, useCost[i, j]);
                Debug.Log("diceChangeSave");
            }
        }
        jsonDataManager.Instance.SavePlayerDataToJson();
        diceChangeAnim[idx % 10].Play("Fire", -1, 0f);
        diceChangeButton[idx % 10].GetComponent<hoverRotate>().shakeStart();
        fireObj.GetComponent<Animator>().Play("Hit", -1, 0f);
        characterObj[curCharacter].GetComponent<Animator>().Play("Hit", -1, 0f);

        updateAll();
    }

    public void hoverInDiceButton(int idx)
    {
        ToolBarManager.Instance.setToolBarStat(12);
        diceButtonOutline[idx].GetComponent<SpriteRenderer>().sprite = outlineSprite[1];
        drawfObj.GetComponent<Animator>().Play("Watch");
    }
    public void hoverOutDiceButton()
    {
        for (int idx=0;idx<6;idx++)
        {
            diceButtonOutline[idx].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
        }
        drawfObj.GetComponent<Animator>().Play("Idle");
        ToolBarManager.Instance.toolBarOnOff(0);

    }
    public void clickDiceButton(int idx)
    {
        if(useCost[curCharacter, idx] == 0)
        {
            return;
        }
        jsonDataManager.Instance.setDiceChangeCost(curCharacter,idx, 0);
        jsonDataManager.Instance.SavePlayerDataToJson();
        useCost[curCharacter, idx] = 0;

        diceChangeAnim[idx].Play("Fire", -1, 0f);
        fireObj.GetComponent<Animator>().Play("Hit", -1, 0f);
        characterObj[curCharacter].GetComponent<Animator>().Play("Hit",-1,0f);
        updateAll();
    }

    public void hoverInCharacter(int idx)
    {
        if (idx != 0 || characterObj[0].GetComponent<Animator>().runtimeAnimatorController != Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter"))
        {
            characterObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
            if (curCharacter == idx)
            {
                ToolBarManager.Instance.setToolBar(CharacterManager.Instance.makeCurCharacter(idx));
            }
            else
            {
                ToolBarManager.Instance.setToolBarStat(7 + idx);
            }
        }
        
    }
    public void hoverOutCharacter()
    {
        if (characterObj[0].GetComponent<Animator>().runtimeAnimatorController != Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter"))
        {
            characterObj[0].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        }
        characterObj[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void clickCharacter(int idx)
    {
        if(idx == 0 && CharacterManager.Instance.makeCurCharacter(0) == null)
        {
            return;
        }
        if (curCharacter != idx) clickCharacterChangeButton();
        hoverInCharacter(idx);
    }

    public void hoverInCharacterChangeButton()
    {
        characterChangeButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutCharacterChangeButton()
    {
        characterChangeButton.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickCharacterChangeButton()
    {
        if (curCharacter == 1 && jsonDataManager.Instance.getCharacterSelect(0) == 0)
        {
            return; //사용불가인 경우
        }

        if (curCharacter == 0) curCharacter = 1;
        else curCharacter = 0;

        if (curCharacter == 0)
        {
            characterObj[3].GetComponent<Animator>().Play("Empty");
            characterObj[2].GetComponent<Animator>().Play("downArrow");
            characterObj[0].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            characterObj[1].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);   
        }
        else
        {
            characterObj[2].GetComponent<Animator>().Play("Empty");
            characterObj[3].GetComponent<Animator>().Play("downArrow");
            characterObj[1].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            characterObj[0].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
        }
        diceChangeBack.GetComponent<SpriteRenderer>().sprite = diceChangeBackSprite[curCharacter];


        for (int skillIdx = 0; skillIdx < 2; skillIdx++)
        {
            skillObj[skillIdx].GetComponent<SpriteRenderer>().sprite = CharacterManager.Instance.getSkillImage(CharacterManager.Instance.makeCurCharacter(curCharacter).skillUse(skillIdx));
        }
        hoverOutSkill();
        updateAll();
    }

    public void hoverInSkill(int idx)
    {
        ToolBarManager.Instance.setToolBar(CharacterManager.Instance.makeCurCharacter(curCharacter).skillUse(idx));
        skillOutline[idx].GetComponent<SpriteRenderer>().sprite = outlineSprite[1];
    }
    public void hoverOutSkill()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        skillOutline[0].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
        skillOutline[1].GetComponent<SpriteRenderer>().sprite = outlineSprite[0];
    }

    public int getRemainCost()
    {
        int tempRemainCost = 0;
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (useCost[i, j] < 0) tempRemainCost -= useCost[i, j];
                else tempRemainCost += useCost[i, j];
            }
        }

        return tempRemainCost;
    }

    public void updateAll()
    {
        for (int i = 0; i < 6; i++) {
            if (useCost[curCharacter, i] > 0) diceChangeUpButton[i].GetComponent<SpriteRenderer>().sprite = diceChangeUpButtonSprite[useCost[curCharacter, i]];
            else diceChangeUpButton[i].GetComponent<SpriteRenderer>().sprite = diceChangeUpButtonSprite[0];

            if (useCost[curCharacter, i] < 0) diceChangeDownButton[i].GetComponent<SpriteRenderer>().sprite = diceChangeDownButtonSprite[useCost[curCharacter, i] * -1];
            else diceChangeDownButton[i].GetComponent<SpriteRenderer>().sprite = diceChangeDownButtonSprite[0];

            diceChangeButton[i].GetComponent<SpriteRenderer>().sprite = diceChangeSprite[((getDiceInitNum(i) - 1 + useCost[curCharacter, i] + 6) % 6)];
        }
        characterChangeButton.GetComponent<SpriteRenderer>().sprite = characterChangeSprite[curCharacter];

        for (int i = 0; i < remainObj.Length; i++)
        {
            if (i < fullCost - getRemainCost())
            {
                remainObj[i].GetComponent<Animator>().Play("Idle");
            }
            else { remainObj[i].GetComponent<Animator>().Play("Empty"); }
        }
        remainNumObj.GetComponent<Animator>().Play((fullCost - getRemainCost()).ToString());
        woodObj.GetComponent<SpriteRenderer>().sprite = woodSpriteArr[fullCost - getRemainCost()];
    }

    public int getDiceInitNum(int idx)
    {
        return CharacterManager.Instance.getDestiny( jsonDataManager.Instance.getCharacterSelect(curCharacter) ).getBaseDiceNum(idx) ;
    }
    public int getDiceInitNum(int characterIdx, int idx)
    {
        return CharacterManager.Instance.getDestiny(jsonDataManager.Instance.getCharacterSelect(characterIdx)).getBaseDiceNum(idx);
    }

    public void updateDiceChange(int idx, ref Character characterTemp)
    {
        for (int i = 0; i < 6; i++)
        {
            if (((getDiceInitNum(idx, i) + jsonDataManager.Instance.getDiceChangeCost(idx, i) + 6) % 6) == 0)
            {
                characterTemp.changeDiceNum(i, 6);
            }
            else
            {
                characterTemp.changeDiceNum(i, ((getDiceInitNum(idx, i) + jsonDataManager.Instance.getDiceChangeCost(idx, i) + 6) % 6));
            }
        }
    }

    public void enterDiceChange()
    {
        if(jsonDataManager.Instance.getChapterRead(4,2) == 2)
        {
            witchObj.GetComponent<SpriteRenderer>().enabled = false;
        }
        else witchObj.GetComponent<SpriteRenderer>().enabled = true;

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 6; j++) {
                useCost[i, j] = jsonDataManager.Instance.getDiceChangeCost(i, j);
            } 
        }
        fullCost = 0;
        for (int i = 5; i >= 0; i--)
        {
            if (jsonDataManager.Instance.getChapterRead(i, 2) == 2)
            {
                fullCost = i + 1;
                break;
            }
        }
        if (CharacterManager.Instance.makeCurCharacter(0) != null && jsonDataManager.Instance.getChapterRead(3, 1) > 0)
        {
            characterObj[0].GetComponent<Animator>().runtimeAnimatorController = CharacterManager.Instance.makeCurCharacter(0).getAnimator(true);
            characterObj[0].GetComponent<BoxCollider2D>().enabled = true;
        }
        else
        {
            characterObj[0].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
            characterObj[0].GetComponent<BoxCollider2D>().enabled = false;
        }
        characterObj[1].GetComponent<Animator>().runtimeAnimatorController = CharacterManager.Instance.makeCurCharacter(1).getAnimator(true);

        hoverOutCharacterChangeButton();
        hoverOutSkill();
        hoverOutWood();

        hoverInDiceButton(0);
        drawfObj.GetComponent<Animator>().Play("Idle",-1,0f);
        curCharacter = 0;
        clickCharacterChangeButton();
    }
    public void exitDiceChange()
    {
        //if(jsonDataManager.Instance.getCharacterSelect(0) == 0) // 동료 없을 시, cost를 0으로
        //{
         //   for (int i = 0; i < 6; i++) useCost[0,i] = 0;
        //}

        
    }
}
