using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UITest : UIWindow
{
    public TMP_Text title;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetTitle(string title)
    {
        this.title.text = title;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
