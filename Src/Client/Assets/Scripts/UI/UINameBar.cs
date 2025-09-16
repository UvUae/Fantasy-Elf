using Entities;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UINameBar : MonoBehaviour
{
    public TMP_Text avatarName;

    public Character character;

    void Start()
    {
        if (this.character != null)
        {

        }   
    }

    void Update()
    {
        this.UpdateInfo();
    }

    void UpdateInfo()
    {
        if (this.character != null)
        {
            string name = this.character.Name + "Lv." + this.character.Info.Level;
            if (name != this.avatarName.text)
            {
                this.avatarName.text = name;
            }
        }
    }
}