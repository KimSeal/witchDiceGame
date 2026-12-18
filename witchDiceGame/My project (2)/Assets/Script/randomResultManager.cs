using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class randomResultManager : MonoBehaviour
{
    private static randomResultManager instance = null;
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

    public static randomResultManager Instance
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
    public GameObject[] resultObj = new GameObject[3];
    public Animator[] resultAnim = new Animator[3];
    public SpriteRenderer[] resultSprites = new SpriteRenderer[3];
    public TextMeshPro[] resultTitle = new TextMeshPro[3];
    public TextMeshPro[] resultText = new TextMeshPro[3];

    public GameObject cancleBtn;

    public void hoverInCancleBtn() { }
    public void hoverOutCancleBtn() { }
    public void clickCancleBtn() { }

    public void hoverInResultObj(int idx)
    {

    }
    public void hoverOutResultObj(int idx) { 

    }
    public void clickResultObj(int idx)
    {

    }

}
