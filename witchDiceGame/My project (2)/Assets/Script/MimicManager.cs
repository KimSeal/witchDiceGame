using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MimicManager : MonoBehaviour
{
    private static MimicManager instance = null;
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

    public static MimicManager Instance
    {
        get
        {
            if (null == instance) { return null; }
            return instance;
        }
    }
    [SerializeField] GameObject[] itemButton = new GameObject[20];
    [SerializeField] SpriteRenderer[] itemOutline = new SpriteRenderer[20];
    [SerializeField] SpriteRenderer[] itemNewMark = new SpriteRenderer[20];
    [SerializeField] GameObject[] itemTypeButton = new GameObject[4];
    [SerializeField] SpriteRenderer[] itemTypeOutline = new SpriteRenderer[4];
    [SerializeField] GameObject[] ArrowButton = new GameObject[2];
    [SerializeField] GameObject selectItem;
    [SerializeField] TextMeshPro selectItemInfo;
    [SerializeField] TextMeshPro boardIdxInfo;

    [SerializeField] Sprite[] outlineSprite = new Sprite[2];
    [SerializeField] Sprite[] newMarkSprite = new Sprite[2];
    [SerializeField] Sprite[] lockItemSprite = new Sprite[2];
    private int curBoardIdx;
    private int curSelectIdx;
    private int typeIdx;


    public void updateBoard()
    {
        for (int i = 0; i < 20; i++)
        {
            if(curBoardIdx * 20 + i >= itemManager.Instance.getItemListCount(typeIdx))
            {
                itemNewMark[i].GetComponent<SpriteRenderer>().sprite = newMarkSprite[0];
                itemButton[i].GetComponent<SpriteRenderer>().sprite = lockItemSprite[0];
            }
            else if (jsonDataManager.Instance.getItemMeet(typeIdx, curBoardIdx * 20 + i + 1) == 2)
            {
                itemNewMark[i].GetComponent<SpriteRenderer>().sprite = newMarkSprite[0];
                itemButton[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(itemManager.Instance.getItemSprite(typeIdx, curBoardIdx * 20 + i + 1));
                itemButton[i].GetComponent<hoverRotate>().shakeStart();
            }
            else if (jsonDataManager.Instance.getItemMeet(typeIdx, curBoardIdx * 20 + i + 1) == 1)
            {
                itemNewMark[i].GetComponent<SpriteRenderer>().sprite = newMarkSprite[1];
                itemButton[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(itemManager.Instance.getItemSprite(typeIdx, curBoardIdx * 20 + i + 1));
                itemButton[i].GetComponent<hoverRotate>().shakeStart();
            }
            else
            {
                itemNewMark[i].GetComponent<SpriteRenderer>().sprite = newMarkSprite[0];
                itemButton[i].GetComponent<SpriteRenderer>().sprite = lockItemSprite[1];
            }
            itemOutline[i].sprite = outlineSprite[0];
        }
        if(curSelectIdx >= 0)
        {
            itemOutline[curSelectIdx].sprite = outlineSprite[1];
        }
        boardIdxInfo.text = "-" + (curBoardIdx + 1).ToString() + "-";
    }

    public void updateInfo(int itemType, int idx)
    {
        if (idx <= 0 ||
            idx >= itemManager.Instance.getItemListCount(typeIdx) ||
            jsonDataManager.Instance.getItemMeet(itemType, idx) == 0
            ) {

            selectItem.GetComponent<SpriteRenderer>().sprite = lockItemSprite[1];
            selectItemInfo.text = "???";
        }
        else {
            if (curSelectIdx >= 0 && curBoardIdx * 20 + curSelectIdx + 1 == idx) {
                itemNewMark[curSelectIdx].sprite = newMarkSprite[0];
                jsonDataManager.Instance.readItemMeet(itemType, idx);
            }
            selectItem.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(itemManager.Instance.getItemSprite(itemType, idx));
            selectItemInfo.text =  "<size=80>"+itemManager.Instance.getItemName(itemType, idx) + "</size>\n" + itemManager.Instance.getItemContent(itemType, idx);
        } 
    }

    public void hoverInItemButton(int idx)
    {
        if (curBoardIdx * 20 + idx < itemManager.Instance.getItemListCount(typeIdx))
        {
            itemOutline[idx].sprite = outlineSprite[1];
            updateInfo(typeIdx, curBoardIdx * 20 + idx + 1);

            itemOutline[idx].sortingOrder = 2;
            itemButton[idx].GetComponent<SpriteRenderer>().sortingOrder = 3;
            itemNewMark[idx].sortingOrder = 4;
        }
    }
    public void hoverOutItemButton(int idx)
    {
        if (idx != curSelectIdx) {
            itemOutline[idx].sprite = outlineSprite[0];
        }
        updateInfo(typeIdx, curBoardIdx * 20 + curSelectIdx + 1);

        itemOutline[idx].sortingOrder = -1;
        itemButton[idx].GetComponent<SpriteRenderer>().sortingOrder = 0;
        itemNewMark[idx].sortingOrder = 2;
    }
    public void clickItemButton(int idx)
    {
        if(curSelectIdx >= 0) itemOutline[curSelectIdx].sprite = outlineSprite[0];
        curSelectIdx = idx;
        itemOutline[idx].sprite = outlineSprite[1];
        updateInfo(typeIdx, curBoardIdx * 20 + curSelectIdx + 1);
    
        
    }
    public void hoverInTypeButton(int idx)
    {
        itemTypeOutline[idx].sprite = outlineSprite[1];

        itemTypeButton[idx].GetComponent<SpriteRenderer>().sortingOrder = 3;
        itemTypeOutline[idx].sortingOrder = 2;
    }
    public void hoverOutTypeButton(int idx)
    {
        for (int i = 0; i < 4; i++)
        {
            if (i == typeIdx)
            {
                itemTypeOutline[i].sprite = outlineSprite[1];
            }
            else
            {
                itemTypeOutline[i].sprite = outlineSprite[0];
            }
        }
        itemTypeButton[idx].GetComponent<SpriteRenderer>().sortingOrder = 0;
        itemTypeOutline[idx].sortingOrder = -1;
    }
    public void clickTypeButton(int idx)
    {
        typeIdx = idx;
        curBoardIdx = 0;
        curSelectIdx = -1;
        updateBoard();
        updateInfo(0,0);
        hoverOutTypeButton(0);
    }
    public void hoverInArrowButton(int idx)
    {
        ArrowButton[idx].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
    }
    public void hoverOutArrowButton(int idx)
    {
        ArrowButton[0].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
        ArrowButton[1].GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }

    public void clickArrowButton(int idx)
    {
        curBoardIdx += idx;

        int maxIdx = itemManager.Instance.getItemListCount(typeIdx) / 20;
        if(maxIdx != 0 && itemManager.Instance.getItemListCount(typeIdx) % 20 == 0)
        {
            maxIdx -= 1;
        }
        if (curBoardIdx < 0)
        {
            curBoardIdx = maxIdx;
        }
        else if (maxIdx < curBoardIdx)
        {
            curBoardIdx = 0;
        }

        curSelectIdx = -1;
        updateBoard();
        updateInfo(0, 0);
    }
   

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void enterMimic()
    {
        typeIdx = 0;
        curSelectIdx = -1;
        curBoardIdx = 0;
        hoverOutArrowButton(0);
        hoverOutTypeButton(0);
        updateBoard();
        updateInfo(0, 0);
    }


}
