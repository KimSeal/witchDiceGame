using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item 
{
    private int idx;
    private int type; // 0. consumable  1. dice   2. equip   3. passive   4.destiny 
    private int rare; // 0 : 일단 1 : 희귀 2 : 영웅 3 : 전설 4 : 그 이상(아직 못정함) 
    private string itemName;
    private string[] content = new string[10];
    private int[] val = new int[8];
    private int activeTiming =0;
    private int durability = 0;

    private int[] extraDesc = new int[3];

    public Item(int idx, int type, string itemName, string contentKR, string contentEN, string contentJP, string contentCH,
        int val0, int val1, int val2, int val3, int val4, int val5, int val6, int val7, int activeTiming, int durability,
        int extraDesc0, int extraDesc1, int extraDesc2)
    {
        this.type = type;
        this.idx = idx;
        this.itemName = itemName;
        this.content[0] = contentKR;
        this.content[1]= contentEN;
        this.content[2] = contentJP;
        this.content[3] = contentCH;
        this.val[0] = val0;
        this.val[1] = val1;
        this.val[2] = val2;
        this.val[3] = val3;
        this.val[4] = val4;
        this.val[5] = val5;
        this.val[6] = val6;
        this.val[7] = val7;
        this.activeTiming = activeTiming;
        this.durability = durability;

        this.extraDesc[0] = extraDesc0;
        this.extraDesc[1] = extraDesc1;
        this.extraDesc[2] = extraDesc2;
    }
    public Item(ItemReader itemReader)
    {
        this.idx = itemReader.idx;
        this.type=itemReader.type;
        this.itemName = itemReader.itemName;

        this.content[0] = TalkManager.Instance.SpecialTextChange(itemReader.contentKR);
        this.content[1] = TalkManager.Instance.SpecialTextChange(itemReader.contentEN);
        this.content[2] = TalkManager.Instance.SpecialTextChange(itemReader.contentJP);
        this.content[3] = TalkManager.Instance.SpecialTextChange(itemReader.contentCH);
        this.val[0] = itemReader.val0;
        this.val[1] = itemReader.val1;
        this.val[2] = itemReader.val2;
        this.val[3] = itemReader.val3;
        this.val[4] = itemReader.val4;
        this.val[5] = itemReader.val5;
        this.val[6] = itemReader.val6;
        this.val[7] = itemReader.val7;
        this.rare = itemReader.rare;
        this.activeTiming = itemReader.activeTiming;
        this.durability = itemReader.durability;

        extraDesc[0] = itemReader.ExtraDesc0;
        extraDesc[1] = itemReader.ExtraDesc1;
        extraDesc[2] = itemReader.ExtraDesc2;
    }

    
    public Item(Item item)
    {
        this.idx = item.idx;
        this.type = item.type;
        this.itemName = item.itemName;
        for(int i=0;i<content.Length;i++) this.content[i] = item.content[i];
        for (int i=0;i<8;i++)
        {
            this.val[i] = item.val[i];
        }
        this.rare = item.rare;
        this.activeTiming = item.activeTiming;
        this.durability = item.durability;

        for (int i=0;i<extraDesc.Length;i++)
        {
            this.extraDesc[i] = item.getExtraDesc(i);
        }
    }

    public int getExtraDesc(int idx)
    {
        return this.extraDesc[idx];
    }

    public int getDurability() { return durability; }
    public void useDurability() { this.durability -= 1; if (this.durability < 0) this.durability = 0; }
    public int getActiveTiming()
    {
        return activeTiming;
    }
    public int getRare()
    {
        return this.rare;
    }
    public int getIdx()
    {
        return this.idx;
    }
    public int getType()
    {
        return type;
    }
    public string getItemName()
    {
        return itemName;
    }
    public string getContent()
    {
        string returnString = content[jsonDataManager.Instance.getLanguage()];
        if (type == 2 && this.durability > 0) returnString += "(+" + TalkManager.Instance.getDesc(141) + " "+ this.durability +")";
        for (int i=0;i<8;i++) {
            returnString = returnString.Replace("^val" + i.ToString() + "^", this.getVal(i).ToString());
        }
        return returnString;
    }

    public string getContent(int opt)
    {
        string returnString = content[jsonDataManager.Instance.getLanguage()];
        if (type == 2 && this.durability > 0) returnString += "(+" + TalkManager.Instance.getDesc(141) + " " + this.durability + ")";
        for (int i = 0; i < 8; i++)
        {
            if(opt == 0) returnString = returnString.Replace("^val" + i.ToString() + "^", "<color=#FF9AA5>" + this.getVal(i).ToString() + "</color>");
        }

        for (int i=0;i<6;i++) {
            returnString = returnString.Replace( TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(i)),
               "<color=#" + TalkManager.Instance.getAddValColor(i)+">"+ TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(i)) + "</color>"  );
        }
        return returnString;
    }

    public string getContent_upgrade(int val)
    {
        string returnString = content[jsonDataManager.Instance.getLanguage()];
        if (type == 2 && this.durability > 0) returnString += "(+" + TalkManager.Instance.getDesc(141) + " " + this.durability + ")";
        for (int i = 0; i < 8; i++)
        {
            string newString = "<color=#FF9AA5>" + (this.getVal(i) + val).ToString();
            if (val > 0) {
                newString += "(+" + val.ToString() + ")";
            }
            else if(val < 0) { newString += "(" + val.ToString() + ")"; }
            newString += "</color>";
            returnString = returnString.Replace("^val" + i.ToString() + "^", newString);
        }

        for (int i = 0; i < 6; i++)
        {
            returnString = returnString.Replace(TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(i)),
               "<color=#" + TalkManager.Instance.getAddValColor(i) + ">" + TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(i)) + "</color>");
        }
        return returnString;
    }

    public int getVal(int idx)
    {
        return this.val[idx];
    }

    public void setVal(int idx, int inputVal)
    {
        this.val[idx] = inputVal;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
