using UnityEngine;
using TMPro;

public class Volumetext : MonoBehaviour
{
    [SerializeField]private string volumename;

    [SerializeField]private string textintro;
    private TMP_Text txt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void Awake()
    {
        txt=GetComponent<TMP_Text>();
    }
    private void UpdateVolume()
    {
        float volumeValue=PlayerPrefs.GetFloat(volumename)*100;
        txt.text=textintro+PlayerPrefs.GetFloat(volumename).ToString();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateVolume();
    }
}
