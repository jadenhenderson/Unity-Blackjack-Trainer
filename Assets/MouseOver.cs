using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MouseOver : EventTrigger
{

    public Image panel;

    void Start(){
        panel = gameObject.GetComponent(typeof(Image)) as Image;
    }

    public override void OnPointerEnter(PointerEventData data){
        panel.color = new Color32(255,255,255,0);
    }

    public override void OnPointerExit(PointerEventData data){
        panel.color = new Color32(255,255,255,255);
    }
}
