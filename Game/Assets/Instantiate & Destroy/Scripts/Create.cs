using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Create : MonoBehaviour
{
    public Button button;
    public GameObject prefeb;

    private bool active = true;
    private float currentTime = 5.0f;

    public void CreateGeneric()
    {
        active = false;

        Instantiate
        (
        prefeb, // 생성할 게임 오브젝트
        new Vector3(0,-1.25f,0),
        prefeb.transform.rotation
        ).AddComponent<Delete>();
            
            
    }

    // Update is called once per frame
    void Update()
    {
        if(active == false)
        {
            button.interactable = false;
            currentTime-=Time.deltaTime;
            button.image.fillAmount = currentTime / 5f;

            if(currentTime<=0)
            {
                active = true;
                button.interactable = true;
                button.image.fillAmount = currentTime = 5f;
            }

        }
    }
}
