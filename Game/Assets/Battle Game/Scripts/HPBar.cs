using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HPBar : MonoBehaviour
{
    [SerializeField] Slider HpBar;
    
    public void CurrentHP(float HP,float maxHP)
    {
        // Unit 체력 / Unit 맥스 체력
        HpBar.value = HP / maxHP;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
