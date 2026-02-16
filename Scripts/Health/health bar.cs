using UnityEngine;
using UnityEngine.UI;

public class healthbar : MonoBehaviour
{
    [SerializeField] private Healthsystem playerhealth;
    [SerializeField] private Image totalhealthBar;
    [SerializeField] private Image currentHealthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalhealthBar.fillAmount=playerhealth.cHealth/10f;
    }

    // Update is called once per frame
    void Update()
    {
        currentHealthBar.fillAmount=playerhealth.cHealth/10f;
    }
}
