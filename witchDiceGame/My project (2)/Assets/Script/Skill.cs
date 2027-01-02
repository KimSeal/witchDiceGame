using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SendSkillPacket //단일 공격에 대한 Packet이다.
{
    public int useCharacterIdx; //스킬을 사용한 주체
    public int useSkillIdx; //사용된 스킬이 플레이어의 몇번째 스킬인지 Idx
    public int[] targetIdx = new int[8]; // 대상이 되는 캐릭터의 index
    public int[] diceNum = new int[4];  // 현재 사용되는 주사위들에 배치된 값
    public int curChanceNum = 0;
    public SendSkillPacket(int useCharacterIdx, int useSkillIdx, int[] targetIdx,  int[] diceNum2)
    {
        this.useCharacterIdx = useCharacterIdx;
        this.useSkillIdx = useSkillIdx;
        for (int i=0;i<targetIdx.Length;i++)
        {
            this.targetIdx[i] = targetIdx[i];
        }
        int curIdx=0;
        for (int i = 0; i < 4; i++) 
        {
            this.diceNum[i] = -999;
        }
        for (int i=0;i<4;i++)
        {
            if(diceNum2[i] != -999)
            {
                this.diceNum[curIdx] = diceNum2[i];
                curIdx++;
            }
        }
        curChanceNum = 0;
    }
    public int getClickCharacter(int idx)
    {
        return targetIdx[idx];
    }
    public void addClickCharacter(int[] characterArr)
    {
        for (int i = 0; i < targetIdx.Length; i++) { 
            targetIdx[i] = characterArr[i];
        }
    }
    public void addChanceNum()
    {
        curChanceNum += 1;
    }
    
}
public class TakeSkillPacket //각각이 공격 하나하나에 대한 Packet
{
    public TakeSkillPacket(int targetIdx, long val, int stateChange)
    {
        this.targetIdx = targetIdx;

        if (val < 99999999999999999L) {
            this.val = val;
        }
        else
        {
            this.val = 99999999999999999L;
        }
        this.stateChange = stateChange;
        this.skillType = 0;
        this.critical = false;
        this.useCharacterIdx = -999;
    }

    public TakeSkillPacket(int targetIdx, long val, int stateChange, int skillType)
    {
        this.targetIdx = targetIdx;
        this.val = val;
        this.stateChange = stateChange;
        this.skillType =skillType;
        this.critical = false;
        this.useCharacterIdx = -999;
    }


    private int targetIdx;
    private long val;
    private int stateChange;
    private int diceChange;
    private int useCharacterIdx = 0;

    private int skillType;
    private bool critical = false;
    // 0 : 데미지. 1: 회복, 2: 단순 상태 변경

    public void setUseCharacterIdx(int idx)
    {
        this.useCharacterIdx = idx;
    }
    public int getUseCharacterIdx()
    {
        return this.useCharacterIdx;
    }
    public int getTargetIdx()
    {
        return targetIdx;
    }
    public int getSkillType() { 
        return this.skillType;
    }

    public long getVal () { return val; }
    public int getStateChange() { return stateChange; }
    public void addVal(int val) { 

        if (this.val + val > 99999999999999999L)
        {
            this.val = 99999999999999999L;
        }
        else
        {
            if(this.val + val > this.val)
            {
                this.val += val;
            }
            else if(val > 0)
            {
                this.val = 99999999999999999L;
            }
        }
    }
    public void mulVal(int val) {

        if (this.val * val > 99999999999999999L)
        {
            this.val = 99999999999999999L;
        }
        else
        {
            if (this.val * val > this.val)
            {
                this.val *= val;
            }
            else if (val > 0)
            {
                this.val = 99999999999999999;
            }
        }
    }
    public void setStateChange(int val) { this.stateChange = val; }
    public bool getCritical() { return critical; }
    public void setCritical() { this.critical = true; }
}


public class Skill 
{
    public int SkillIdx;
    public string SkillName;
    public int SkillImageType;
    public int NeedDiceNum;
    public int[] NeedDice = new int[4];

    public int myEffType = 0;
    public int enemyEffType = 0;

    public int TargetAuto;
    public int TargetTeam;
    public int TargetObj;
    public int TargetNum;
    public int TargetChance;
    public int Var0;
    public int Var1;
    public int Var2;
    public string[] Command = new string[4];
    public int Anim;
    public int AnimMove;

    public int skillType=0, damage=5;
    public int atkCh=-1, defCh=-1;
    public int SpecialVal;

    public int[] extraDesc = new int[3];

    public int skillUpgradeNum;

    public Skill(SkillReader skillReader)
    {
       this.SkillIdx = skillReader.SkillIdx;
        this.SkillName = skillReader.SkillName;
        this.SkillImageType = skillReader.SkillImageType;

        this.NeedDiceNum = skillReader.NeedDiceNum;
        this.NeedDice[0] = skillReader.NeedDice0;
        this.NeedDice[1] = skillReader.NeedDice1;
        this.NeedDice[2] = skillReader.NeedDice2;
        this.NeedDice[3] = skillReader.NeedDice3;

        this.myEffType = skillReader.myEffType;
        this.enemyEffType = skillReader.enemyEffType;

        this.TargetAuto = skillReader.TargetAuto;
        this.TargetTeam = skillReader.TargetTeam;
        this.TargetObj = skillReader.TargetObj;
        this.TargetNum = skillReader.TargetNum;
        this.TargetChance = skillReader.TargetChance;
        this.Var0 = skillReader.Var0;
        this.Var1 = skillReader.Var1;
        this.Var2 = skillReader.Var2;
        this.Command[0] = TalkManager.Instance.SpecialTextChange(skillReader.CommandKR);
        this.Command[1] = TalkManager.Instance.SpecialTextChange(skillReader.CommandEN);
        this.Command[2] = TalkManager.Instance.SpecialTextChange(skillReader.CommandJP);
        this.Command[3] = TalkManager.Instance.SpecialTextChange(skillReader.CommandCH);
        
        this.Anim = skillReader.Anim;
        this.AnimMove = skillReader.AnimMove;
        this.SpecialVal = skillReader.SpecialVal;

        this.extraDesc[0] = skillReader.ExtraDesc0;
        this.extraDesc[1] = skillReader.ExtraDesc1;
        this.extraDesc[2] = skillReader.ExtraDesc2;

        this.skillUpgradeNum = 0;
    }
    public Skill(Skill skillReader)
    {
        this.myEffType = skillReader.myEffType;
        this.enemyEffType = skillReader.enemyEffType;

        this.SkillIdx = skillReader.SkillIdx;
        this.SkillName = skillReader.SkillName;
        this.SkillImageType = skillReader.SkillImageType;

        this.NeedDiceNum = skillReader.NeedDiceNum;
        this.NeedDice[0] = skillReader.NeedDice[0];
        this.NeedDice[1] = skillReader.NeedDice[1];
        this.NeedDice[2] = skillReader.NeedDice[2];
        this.NeedDice[3] = skillReader.NeedDice[3];

        this.TargetAuto = skillReader.TargetAuto;
        this.TargetTeam = skillReader.TargetTeam;
        this.TargetObj = skillReader.TargetObj;
        this.TargetNum = skillReader.TargetNum;
        this.TargetChance = skillReader.TargetChance;
        this.Var0 = skillReader.Var0;
        this.Var1 = skillReader.Var1;
        this.Var2 = skillReader.Var2;
        for(int i=0;i<Command.Length;i++) this.Command[i] = skillReader.Command[i];

        this.Anim = skillReader.Anim;
        this.AnimMove = skillReader.AnimMove;
        this.SpecialVal = skillReader.SpecialVal;

        for(int i=0;i<extraDesc.Length;i++) extraDesc[i] = skillReader.extraDesc[i];
    
        skillUpgradeNum = skillReader.skillUpgradeNum;
    }

    public int getSkillUpgradeNum() { return skillUpgradeNum; }
    public void setSkillUpgradeNum(int idx) { skillUpgradeNum = idx; }

    public int getExtraDesc(int idx) { return this.extraDesc[idx]; }

    public int getMySkillEffType()
    {
        return myEffType;
    }
    public int getEnemySkillEffType()
    {
        return enemyEffType;
    }
    //예전 전투 시스템에 사용된것

    public void setNeedDice(int idx, int val)
    {
        if (val >= 0) this.NeedDice[idx] = val;
    }
    public int getNeedDice(int idx)
    {
        return this.NeedDice[idx];
    }
    public int getNeedDiceNum()
    {
        return this.NeedDiceNum;
    }
    public void setNeedDiceNum(int idx)
    {
        this.NeedDiceNum = idx;
    }

    public Sprite getSprite(int noImageOpt) //noimage -> 
    {
        if (Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + SkillName) == null)
        {
            if(noImageOpt == 2)
            {
                return getSkillTypeSprite();
            }
            else if (noImageOpt == 1)
            {
                return Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_noImage");
            }
            else if(noImageOpt == 0)
            {
                return Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_none");
            }
        }
        return Resources.Load<Sprite>("sprite/TestSprite/characterSkill/spr_skill_" + SkillName);
    }

    public Sprite getSkillTypeSprite()
    {
        Debug.Log("loadType");
        Debug.Log("sprite/TestSprite/characterSkill/skillType/spr_skillType_" + SkillImageType.ToString());
        return Resources.Load<Sprite>("sprite/TestSprite/characterSkill/skillType/spr_skillType_" + SkillImageType.ToString());
    }

    public string getSkillName()
    {
        string returnString = this.SkillName;
        if(skillUpgradeNum == 999) { returnString += "(MAX)"; }
        else if(skillUpgradeNum > 0) { returnString += "(+" + skillUpgradeNum.ToString() + ")"; }
        return returnString;
    }
    // Start is called before the first frame update
    public int getTargetNum()
    {
        return (int)this.TargetNum;
    }
    public int getTargetChance()
    {
        return ((int)this.TargetChance);
    }
    public int getSpecialVal() { return this.SpecialVal; }
    public int getTargetTeam()
    {
        return this.TargetTeam;
    }
    public int getSkillIdx()
    {
        return SkillIdx;
    }
    public string getCommand()
    {
        if(getSkillIdx() == 79) return this.Command[jsonDataManager.Instance.getLanguage()] + (" ( " + (itemManager.Instance.getItemNum(0) + itemManager.Instance.getItemNum(3)).ToString() + " )"); 
        if (getSkillIdx() == 80) return this.Command[jsonDataManager.Instance.getLanguage()] + (" ( " + itemManager.Instance.getItemNum(0).ToString() + " / " + itemManager.Instance.getItemNum(3).ToString() + " )");
        if (getSkillIdx() == 81) return this.Command[jsonDataManager.Instance.getLanguage()] + (" ( " + AdventureManager.Instance.getDeadEnemyCount().ToString() + " )");
        return this.Command[jsonDataManager.Instance.getLanguage()];
    }

    public string getCommand(int opt)
    {
        string returnString = getCommand();
        for (int i = 0; i < 6; i++)
        {
            returnString = returnString.Replace(TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(i)),
               "<color=#" + TalkManager.Instance.getAddValColor(i) + ">" + TalkManager.Instance.getDesc(ToolBarManager.Instance.getStatTitleIdx(i)) + "</color>");
        }
        return returnString;
    }

    public int getVal(int idx)
    {
        if (idx == 0) return Var0;
        if (idx == 1) return Var1;
        if (idx == 2) return Var2;
        return -999;
    }
}


