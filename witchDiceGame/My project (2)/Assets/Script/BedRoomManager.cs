using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BedRoomManager : MonoBehaviour
{
    private static BedRoomManager instance = null;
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

    public static BedRoomManager Instance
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
    public Animator bedObj;
    public GameObject tableObj;
    public Animator arrowObj;

    public GameObject letterObj;
    public GameObject letterFullObj;
    public void hoverInLetter()
    {
        if(jsonDataManager.Instance.getEndingMeet(1) != 0)
        {
            letterObj.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        }
    }
    public void hoverOutLetter()
    {
        letterObj.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickLetter(bool onOff)
    {
        if (onOff)
        {
            letterFullObj.GetComponent<SpriteRenderer>().enabled = true;
            letterFullObj.GetComponent<BoxCollider2D>().enabled = true;
        }
        else
        {
            letterFullObj.GetComponent<SpriteRenderer>().enabled = false;
            letterFullObj.GetComponent<BoxCollider2D>().enabled = false;
        }
    }


    public void hoverInTable()
    {
        if (jsonDataManager.Instance.getPie() >= 10)
        {
            tableObj.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 1);
        }    
    }
    public void hoverOutTable()
    {
        tableObj.GetComponent<SpriteRenderer>().material.SetInt("_Radius", 0);
    }
    public void clickTable()
    {
        if (jsonDataManager.Instance.getPie() == 10)
        {
            jsonDataManager.Instance.setPie(11);
            tableObj.GetComponent<Animator>().Play("On");
        }
        else if (jsonDataManager.Instance.getPie() == 11)
        {
            jsonDataManager.Instance.setPie(10);
            tableObj.GetComponent<Animator>().Play("Off");
        }
    }
    
    public void enterBedRoom()
    {
        if (jsonDataManager.Instance.getChapterRead(4,2) == 0)
        {
            bedObj.Play("Off");
        }
        else
        {
            bedObj.Play("On");
        }

        if (jsonDataManager.Instance.getPie() >= 10){ arrowObj.Play("downArrow"); }
        else { arrowObj.Play("Empty"); }

        hoverOutTable();
        if (jsonDataManager.Instance.getPie() == 11) { 
            tableObj.GetComponent<Animator>().Play("On"); 
        }
        else {
            tableObj.GetComponent<Animator>().Play("Off");
        }

        if(jsonDataManager.Instance.getEndingMeet(1) != 0)
        {
            letterObj.GetComponent<SpriteRenderer>().enabled = true;
            letterObj.GetComponent<BoxCollider2D>().enabled = true;
            hoverOutLetter();
        }
        else
        {
            letterObj.GetComponent<SpriteRenderer>().enabled = false;
            letterObj.GetComponent<BoxCollider2D>().enabled = false;
        }

        hoverOutTable();
        clickLetter(false);
    }

}
