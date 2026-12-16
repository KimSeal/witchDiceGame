using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FoodStreetManager : MonoBehaviour
{
    private static FoodStreetManager instance = null;


    [SerializeField] public GameObject[] foodTower = new GameObject[4];
    [SerializeField] public GameObject[] foodTowerBowl = new GameObject[4];
    [SerializeField] public GameObject[] statText = new GameObject[4];

    [SerializeField] public GameObject foodInHand;
    [SerializeField] public GameObject womanSayRemainFood;

    [SerializeField] public Sprite[] foodInHandSpriteArr = new Sprite[8];

    [SerializeField] public GameObject[] upgradeAnim = new GameObject[4];

    [SerializeField] public GameObject[] ailBodyObj = new GameObject[2];
    [SerializeField] public GameObject[] ailFaceObj = new GameObject[2];
    [SerializeField] public GameObject[] ailArrow = new GameObject[2];
    [SerializeField] public GameObject grinFaceObj;
    [SerializeField] public GameObject grinBodyObj;
    private Vector3 grinPosition;
    [SerializeField] public GameObject womanFaceObj;

    [SerializeField] public GameObject odiObj;

    [SerializeField] public GameObject[] skillObj = new GameObject[2];
    [SerializeField] public GameObject[] skillOutline = new GameObject[2];

    private float FoodTowerInitY = 0;
    public int[,] statArr = {{ 0, 0, 0, 0 },{ 0,0,0,0} };
    public int[] preArr = { 0,0,0,0};
    public int maxRemainFood = 0;
    public int curRemainFood = 0;

    public int curCharacterIdx=0;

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

    public static FoodStreetManager Instance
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
        grinPosition = grinBodyObj.transform.position;
        curCharacterIdx = 1;
        FoodTowerInitY = foodTower[0].transform.position.y;
        for(int i=0;i<4;i++) upgradeAnim[i].GetComponent<Animator>().Play("0_2");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        

    }

    public void makePreArr()
    {
        for (int i = 0; i < preArr.Length; i++) preArr[i] = statArr[curCharacterIdx, i];
    }
    public void clickFoodTower(int idx)
    {
        makePreArr();

        if (curRemainFood == 0) {
            curRemainFood = statArr[curCharacterIdx, idx];
            statArr[curCharacterIdx, idx] = 0;
        }
        else{
            curRemainFood -= 1;
            statArr[curCharacterIdx, idx] += 1;
        }

        jsonDataManager.Instance.setFoodStreetStat(curCharacterIdx ,idx, statArr[curCharacterIdx ,idx]);
        animAboutWoman();
        updateFoodTowerChange();
    }
    public void hoverInFoodTower(int idx)
    {
        foodTower[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        foodTowerBowl[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        ToolBarManager.Instance.setToolBarStat(9);
        //if (idx == 0) itemManager.Instance.hoverInInfo(4);
        //else itemManager.Instance.hoverInInfo(idx - 1);
    }
    public void hoverOutFoodTower(int idx)
    {
        foodTower[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        foodTowerBowl[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void clickWoman()
    {
        makePreArr();
        curRemainFood = maxRemainFood;
        for (int i = 0; i < 4; i++) {
            statArr[0,i] = 0; jsonDataManager.Instance.setFoodStreetStat(0,i, 0);
            statArr[1,i] = 0; jsonDataManager.Instance.setFoodStreetStat(1,i, 0);
            jsonDataManager.Instance.setFoodStreetStat(0,i, 0);
            jsonDataManager.Instance.setFoodStreetStat(1, i, 0);
        }
       
        animAboutWoman();
        updateFoodTowerChange();
    }
    public void hoverInWoman()
    {
        foodInHand.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        ToolBarManager.Instance.setToolBarStat(6);

    }
    public void hoverOutWoman()
    {
        foodInHand.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        ToolBarManager.Instance.toolBarOnOff(0);
    }

    public void hoverInAil(int idx)
    {
        if (CharacterManager.Instance.makeCurCharacter(idx) != null)
        {
            ailBodyObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
            if (idx == curCharacterIdx) {
                ToolBarManager.Instance.setToolBar(CharacterManager.Instance.makeCurCharacter(idx));
            }
            else
            {
                ToolBarManager.Instance.setToolBarStat(7 + idx);
            }
        }
    }
    public void hoverOutAil(int idx)
    {
        ailBodyObj[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        ToolBarManager.Instance.toolBarOnOff(0);
    }
    public void clickAil(int idx)
    {
        if (CharacterManager.Instance.makeCurCharacter(idx) != null)
        {
            curCharacterIdx = idx;
            if (curCharacterIdx == 0)
            {
                ailArrow[0].GetComponent<Animator>().Play("downArrow");
                ailArrow[1].GetComponent<Animator>().Play("Empty");
                grinBodyObj.GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
                grinFaceObj.GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);
            }
            else
            {
                ailArrow[0].GetComponent<Animator>().Play("Empty");
                ailArrow[1].GetComponent<Animator>().Play("downArrow");
                grinBodyObj.GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
                grinFaceObj.GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            }
            makePreArr();
            updateFoodTowerChange();

            ailBodyObj[idx].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            ailBodyObj[(idx + 1) % 2].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);

            ailFaceObj[idx].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.0f);
            ailFaceObj[(idx + 1) % 2].GetComponent<SpriteRenderer>().material.SetFloat("_Transparency", 0.7f);

            hoverInAil(idx);
        }
    }

    public void hoverInSkill(int skillIdx)
    {
        ToolBarManager.Instance.setToolBar(CharacterManager.Instance.makeCurCharacter(curCharacterIdx).skillUse(skillIdx));
        //skillObj[skillIdx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        skillOutline[skillIdx].SetActive(true);
    }
    public void hoverOutSkill()
    {
        ToolBarManager.Instance.toolBarOnOff(0);
        skillOutline[0].SetActive(false);
        skillOutline[1].SetActive(false);
        //skillObj[0].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        //skillObj[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void enterFoodStreet()
    {
        if (jsonDataManager.Instance.getChapterRead(3, 2) == 2)
        {
            odiObj.GetComponent<foodStreetOdiMove>().setOdiActive(false);
        }
        else
        {
            odiObj.GetComponent<foodStreetOdiMove>().setOdiActive(true);
        }

        curCharacterIdx = 1;
        
        //about teru able
        if (jsonDataManager.Instance.getChapterRead(2, 1) == 0 || jsonDataManager.Instance.getCharacterSelect(0) == 0)
        {
            ailBodyObj[0].GetComponent<Animator>().Play("Empty", -1, 0f);
            ailFaceObj[0].GetComponent<Animator>().Play("Empty", -1, 0f);
            ailBodyObj[0].GetComponent<BoxCollider2D>().enabled = false;
        }
        else
        {
            ailBodyObj[0].GetComponent<Animator>().Play("Idle", -1, 0f);
            ailFaceObj[0].GetComponent<Animator>().Play("0", -1, 0f);
            ailBodyObj[0].GetComponent<BoxCollider2D>().enabled = true;
        }

        if (jsonDataManager.Instance.getChapterRead(4, 0) == 0 &&
            jsonDataManager.Instance.getChapterRead(2, 2) == 2) {
            ailBodyObj[1].GetComponent<Animator>().Play("idle2", -1, 0f);
        }
        else
        {
            ailBodyObj[1].GetComponent<Animator>().Play("idle", -1, 0f);
        }

        //about grin able
        if (jsonDataManager.Instance.getChapterRead(4,2) == 2)
        {
            grinBodyObj.transform.position = grinPosition - new Vector3(100f,0f,0f);
        }
        else
        {
            grinBodyObj.transform.position = grinPosition;
        }

        for (int i = 5; i >= 0; i--)
        {
            if (jsonDataManager.Instance.getChapterRead(i, 2) == 2) { maxRemainFood = i + 2; break; }
        }
        curRemainFood = maxRemainFood;
        for (int i = 0; i < 4; i++)
        {
            if (CharacterManager.Instance.makeCurCharacter(0) == null)
            {
                statArr[0, i] = 0;
                jsonDataManager.Instance.setFoodStreetStat(0, i, 0);
            }
            else { statArr[0, i] = jsonDataManager.Instance.getFoodStreetStat(0, i); }
            statArr[1, i] = jsonDataManager.Instance.getFoodStreetStat(1, i);
            curRemainFood -= statArr[0, i];
            curRemainFood -= statArr[1, i];
        }
        for (int i = 0; i < skillOutline.Length; i++) skillOutline[i].SetActive(false);
        clickAil(curCharacterIdx);
        ToolBarManager.Instance.toolBarOnOff(0);
        updateFoodTowerChange();

        hoverOutAil(0);
        hoverOutAil(1);
        hoverOutFoodTower(0); hoverOutFoodTower(1); hoverOutFoodTower(2); hoverOutFoodTower(3);
        hoverOutSkill();
        hoverOutWoman();
    }
    public void exitFoodStreet()
    {
        odiObj.GetComponent<foodStreetOdiMove>().setOdiActive(false);
        for (int i = 0; i < 4; i++)
        {
            statArr[0,i] = jsonDataManager.Instance.getFoodStreetStat(0,i);
            statArr[1,i] = jsonDataManager.Instance.getFoodStreetStat(1,i);
        }
    }

    public void upgradeInitStat(int idx, ref Character character)
    {
        character.upGrade(1, statArr[idx, 0] * 5);
        character.upGrade(5, statArr[idx, 1]);
        character.upGrade(6, statArr[idx, 2]);
        character.upGrade(7, statArr[idx, 3]);
    }
    public void updateFoodTowerChange()
    {
        Character ailCharacter = CharacterManager.Instance.makeCurCharacter(curCharacterIdx);

        for (int i=0;i<4;i++){ //food tower Y update
            foodTower[i].transform.position = new Vector3(foodTower[i].transform.position.x,
                FoodTowerInitY + (-15f * (7 - statArr[curCharacterIdx, i])), foodTower[i].transform.position.z);
            if(i==0) statText[i].GetComponent<TextMeshPro>().text = ailCharacter.getMaxHp().ToString() + "(+" + (statArr[curCharacterIdx, i] *5).ToString() + ")";
            else if(i==1) statText[i].GetComponent<TextMeshPro>().text    = ailCharacter.getPhyAtk() + "(+" + statArr[curCharacterIdx, i].ToString() + ")";
            else if (i == 2) statText[i].GetComponent<TextMeshPro>().text = ailCharacter.getMagAtk() + "(+" + statArr[curCharacterIdx, i].ToString() + ")";
            else if (i == 3) statText[i].GetComponent<TextMeshPro>().text = ailCharacter.getSpeed() + "(+" + statArr[curCharacterIdx, i].ToString() + ")";

            if(statArr[curCharacterIdx, i] == 0) upgradeAnim[i].GetComponent<Animator>().Play("0_2", -1, 0f);
            else upgradeAnim[i].GetComponent<Animator>().Play("Empty", -1, 0f);
        }
        int ailNum = 0;
        int teruNum = 0;
        for (int i=0;i<4;i++)
        {
            ailNum += statArr[1, i];
            teruNum += statArr[0, i];
        }
        ailFaceObj[1].GetComponent<Animator>().Play((ailNum).ToString(), -1, 0f);
        if(jsonDataManager.Instance.getChapterRead(4, 0) == 0 &&
            jsonDataManager.Instance.getChapterRead(2, 2) == 2)
        {
            if (ailNum == 0) ailFaceObj[1].GetComponent<Animator>().Play("onlyMouse0", -1, 0f);
            else ailFaceObj[1].GetComponent<Animator>().Play("onlyMouse1", -1, 0f);
            
        }

        if (jsonDataManager.Instance.getCharacterSelect(0) != 0)
        {
            Debug.Log("faceChange!");
            ailFaceObj[0].GetComponent<Animator>().Play(teruNum.ToString(), -1, 0f);
        }
        grinFaceObj.GetComponent<Animator>().Play(ailNum.ToString(), -1, 0f);


        foodInHand.GetComponent<SpriteRenderer>().sprite = foodInHandSpriteArr[curRemainFood];
        animAboutWoman();

        skillObj[0].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + ailCharacter.skillUse(0).getSkillName());
        skillObj[1].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + ailCharacter.skillUse(1).getSkillName());
    }
    public void animAboutWoman()
    {
        
        if (statArr[curCharacterIdx, 0] > preArr[0] || statArr[curCharacterIdx, 1] > preArr[1] 
            || statArr[curCharacterIdx, 2] > preArr[2] || statArr[curCharacterIdx, 3] > preArr[3])
        {
            womanSayRemainFood.GetComponent<Animator>().Play("happy " + curRemainFood.ToString(), -1, 0f);
            womanFaceObj.GetComponent<Animator>().Play("womanHappy", -1, 0f);
        }
        else {
            womanSayRemainFood.GetComponent<Animator>().Play(curRemainFood.ToString(), -1, 0f);
        }
        for (int i=0;i<4;i++)
        {
            //if(statArr[i] > preArr[i]) upgradeAnim[i].GetComponent<Animator>().Play("2");
            //else if(statArr[i] < preArr[i]) upgradeAnim[i].GetComponent<Animator>().Play("3");
        }
    }
}
