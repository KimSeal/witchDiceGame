using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DollPocketManager : MonoBehaviour
{
    private static DollPocketManager instance = null;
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

    public static DollPocketManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }

    [SerializeField] public Sprite[] backSprite = new Sprite[4];
    [SerializeField] public GameObject[] characterButton = new GameObject[9];
    [SerializeField] public SpriteRenderer[] characterOutline = new SpriteRenderer[9];
    [SerializeField] public GameObject[] skinButton = new GameObject[4];
    [SerializeField] public Animator[] skinSmoke = new Animator[4];
    [SerializeField] public GameObject curSkinArrow;
    [SerializeField] public GameObject[] characterArrowButton = new GameObject[2];

    [SerializeField] public Sprite[] outlineSprite = new Sprite[2];
    [SerializeField] public Sprite[] lockSprite = new Sprite[2];

    private int curCharacterBigIdx;
    private int curCharacterIdx;

    public void hoverInCharacter(int idx)
    {
        if (CharacterManager.Instance.getCharacterEnemyFromIdx(idx + curCharacterBigIdx * 9) == -1)
        {
            return;
        }
        characterOutline[idx].sprite = outlineSprite[1];
    }
    public void hoverOutCharacter(int idx)
    {
        for (int i = 0; i < 9; i++)
        {
            if (curCharacterIdx == i + 9 * curCharacterBigIdx)
            {
                characterOutline[i].sprite = outlineSprite[1];
            }
            else
            {
                characterOutline[i].sprite = outlineSprite[0];
            }
        }
    }
    public void clickCharacter(int idx)
    {
        if (CharacterManager.Instance.getCharacterEnemyFromIdx(idx + curCharacterBigIdx * 9) == -1 ||
        !characterAble(CharacterManager.Instance.getCharacterEnemyFromIdx(idx + curCharacterBigIdx * 9)))
        {
            return;
        }
        curCharacterIdx = idx + curCharacterBigIdx * 9;
        updateFace();
        updateAll();
    }
    public bool characterAble(int i)
    {
        if (jsonDataManager.Instance.getEnemyMeet(i) > 0)
        {
            return true;
        }
        return false;
    }

    public bool skinAble(int i)
    {
        
        if (i == 0)
        {
            return true;
        }
        return true;
    }

    public void updateFace()
    {
        for (int i=0;i<9;i++)
        {
            int trueIdx = CharacterManager.Instance.getCharacterEnemyFromIdx(i + 9 * curCharacterBigIdx);

            if (trueIdx < 10001)
            {
                characterButton[i].GetComponent<SpriteRenderer>().sprite = lockSprite[0];
            }
            else if (characterAble(trueIdx))
            {
                characterButton[i].GetComponent<SpriteRenderer>().sprite = CharacterManager.Instance.getEnemyFaceImageByDestiny(trueIdx);
            }
            else
            {
                characterButton[i].GetComponent<SpriteRenderer>().sprite = lockSprite[1];
            }

            characterOutline[i].sprite = outlineSprite[0];
            if(curCharacterIdx == curCharacterBigIdx * 9 + i) { characterOutline[i].sprite = outlineSprite[1]; }
        }
    }

    public void updateAll()
    {
        int curDestinyIdx = CharacterManager.Instance.getCharacterEnemyFromIdx(curCharacterIdx);
        Debug.Log(curDestinyIdx);
        int skinNum = 0;
        for (int i = 0; i < 4; i++) {
            if (CharacterManager.Instance.getEnemyDestiny(curDestinyIdx).skinArr[i] < 0) { 
                skinNum = i;
                break;
            } 
        }

        this.GetComponent<SpriteRenderer>().sprite = backSprite[skinNum];
        int curSelectIdx = 0;
        curSkinArrow.transform.position = new Vector3(-1907f, -990f, 0f);
        for (int i = 0; i < skinButton.Length; i++)
        {
            if (i == 0)
            {
                skinButton[i].GetComponent<Animator>().runtimeAnimatorController = CharacterManager.Instance.getEnemyAnimator(curDestinyIdx);
                if (jsonDataManager.Instance.getEnemySkinIdx(curDestinyIdx) == -1) {
                    skinSmoke[i].Play("Smoke", -1, 0f);
                    skinButton[i].GetComponent<Animator>().Play("Idle", -1, 0f);
                }   //선택된 경우.
                else {
                    
                    skinButton[i].GetComponent<Animator>().Play("Dead_0", -1, 0f);
                }   //선택받지 못한 경우.
            }
            else
            {
                if (i > skinNum)
                {
                    skinButton[i].GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("sprite/TestSprite/CharacterImg/animator_noneCharacter");
                    skinButton[i].GetComponent<Animator>().Play("Dead_0", -1, 0f);
                }
                else
                {
                    skinButton[i].GetComponent<Animator>().runtimeAnimatorController = CharacterManager.Instance.getSkinEnemyAnimator(CharacterManager.Instance.getEnemyDestiny(curDestinyIdx).skinArr[i - 1]);
                    if (!skinAble(CharacterManager.Instance.getEnemyDestiny(curDestinyIdx).skinArr[i - 1]))
                    {
                        skinButton[i].GetComponent<Animator>().Play("Dead_0", -1, 0f);
                    }
                    else if (CharacterManager.Instance.getEnemyDestiny(curDestinyIdx).skinArr[i - 1] != -1 &&
                        CharacterManager.Instance.getEnemyDestiny(curDestinyIdx).skinArr[i - 1] == jsonDataManager.Instance.getEnemySkinIdx(curDestinyIdx))
                    {
                        curSelectIdx = i;   //선택된 경우
                        skinSmoke[i].Play("Smoke", -1, 0f);
                        skinButton[i].GetComponent<Animator>().Play("Idle", -1, 0f);
                    }
                    else //선택되지 않은 경우
                    {
                        skinButton[i].GetComponent<Animator>().Play("Dead_0", -1, 0f);
                    }
                }
               

            }
        }
        curSkinArrow.transform.position = new Vector3(-1907f - 65f * curSelectIdx, -990f, 0f);
    }

    public void hoverInSkin(int idx)
    {
        skinButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    } 
    public void hoverOutSkin(int idx)
    {
        for (int i=0;i<skinButton.Length; i++)
        {
            skinButton[i].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        }
    }
    public void clickSkin(int idx)
    {
        int curDestinyIdx = CharacterManager.Instance.getCharacterEnemyFromIdx(curCharacterIdx);
        if (idx > 0 && !skinAble(CharacterManager.Instance.getEnemyDestiny(curDestinyIdx).skinArr[idx - 1]))
        {
            return;
        }

        if (idx > 0)
        {
            if (CharacterManager.Instance.getEnemyDestiny(CharacterManager.Instance.getCharacterEnemyFromIdx(curCharacterIdx)).skinArr[idx - 1] == -1)
            {
                return;
            }

            jsonDataManager.Instance.setEnemySkinIdx(
                CharacterManager.Instance.getCharacterEnemyFromIdx(curCharacterIdx),
                 CharacterManager.Instance.getEnemyDestiny(CharacterManager.Instance.getCharacterEnemyFromIdx(curCharacterIdx)).skinArr[idx - 1]);
        }
        else
        {
            jsonDataManager.Instance.setEnemySkinIdx(
               CharacterManager.Instance.getCharacterEnemyFromIdx(curCharacterIdx), -1);
        }
        updateAll();
    }
    public void hoverInCharacterArrow(int idx)
    {
        characterArrowButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutCharacterArrow(int idx)
    {
        characterArrowButton[0].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        characterArrowButton[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickCharacterArrow(int idx)
    {
        int maxNum = CharacterManager.Instance.getSkinHaveListEnemyLen() / 9;
        if (maxNum > 0 && CharacterManager.Instance.getSkinHaveListEnemyLen() % 9 == 0) maxNum -= 0;

        curCharacterBigIdx += idx;
        if (curCharacterBigIdx < 0)
        {
            curCharacterBigIdx = maxNum;
        }
        else if(curCharacterBigIdx > maxNum)
        {
            curCharacterBigIdx = 0;
        }
        updateFace();
        for(int i=0;i<9;i++) characterButton[i].GetComponent<hoverRotate>().shakeStart();
    }
    public void hoverInSkinArrow(int idx)
    {

    }
    public void hoverOutSkinArrow(int idx)
    {

    }
    public void clickSkinArrow(int idx)
    {

    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void enterDollPocket()
    {
        curCharacterBigIdx = 0;
        curCharacterIdx = 0;
        updateFace();
        updateAll();
        hoverOutCharacter(0);
        hoverOutCharacterArrow(0);
        hoverOutSkin(0);
        hoverOutSkinArrow(0);
    }

}
