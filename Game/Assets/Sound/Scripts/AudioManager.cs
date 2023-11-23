using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] RawImage rawImage;
    [SerializeField] AudioClip[] audioClip;
    [SerializeField] AudioSource audioSource;

    private void Awake()
    {
        StartCoroutine(GetTextures("https://search.pstatic.net/common/?src=http%3A%2F%2Fblogfiles.naver.net%2FMjAyMzEwMjRfMzkg%2FMDAxNjk4MDc2MjE5NjY3.h8IBVop9xTAZMpeFzs1lyWGdzX6IdSJH1ZhwtxWKG20g.cp7cVrOQwKX3zO6kPQWdv_ba3JwHg8Vb_DYijdKLO_cg.JPEG.wown1101%2F%25C6%25FA8.jpg&type=sc960_832"));
    }

    public void Search()
    {
        GameObject objectSearched = GameObject.Find("Drone");

        objectSearched.transform.GetChild(0).gameObject.SetActive(false);

        AudioSource.PlayClipAtPoint(audioClip[0], objectSearched.transform.position);
    }

    public void Signal()
    {
        audioSource.PlayOneShot(audioClip[1]);
    }

    IEnumerator GetTextures(string url)
    {
        UnityWebRequest www=UnityWebRequestTexture.GetTexture(url);

        yield return www.SendWebRequest();

        if(www.result!=UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            Texture textures = ((DownloadHandlerTexture)www.downloadHandler).texture;
            rawImage.texture = textures;
        }
    }
}
