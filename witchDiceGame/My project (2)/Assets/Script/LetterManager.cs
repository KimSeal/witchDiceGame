using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterManager : MonoBehaviour
{
    private static LetterManager instance = null;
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

    public static LetterManager Instance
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
    
    public void enterLetter()
    {
        clickLetter(false);
    }

}
