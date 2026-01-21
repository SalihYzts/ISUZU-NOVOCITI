using UnityEngine;

public class Sf2_complate_sc : MonoBehaviour
{
    public degisken_sc degisken;
    public GameObject button1;
    public GameObject button2;
    public GameObject button3;
    public GameObject button4;
    public GameObject tamamlandi1;
    public GameObject tamamlandi2;
    public GameObject tamamlandi3;
    public GameObject tamamlandi4;
    private void Start()
    {
        degisken.Button_sayac = 0;
        button1.SetActive(true);
        button2.SetActive(false);
        button3.SetActive(false);
        button4.SetActive(false);
        tamamlandi1.SetActive(false);
        tamamlandi2.SetActive(false);
        tamamlandi3.SetActive(false);
        tamamlandi4.SetActive(false);
    }
    public void Button_Click()
    {
        Debug.Log("t");
        degisken.Button_sayac++;

        switch (degisken.Button_sayac)
        {
            case 1:
                button1.SetActive(false);
                button2.SetActive(true);
                button3.SetActive(false);
                button4.SetActive(false);
                tamamlandi1.SetActive(true);
                tamamlandi2.SetActive(false);
                tamamlandi3.SetActive(false);
                tamamlandi4.SetActive(false);
                break;
            case 2:
                button1.SetActive(false);
                button2.SetActive(false);
                button3.SetActive(true);
                button4.SetActive(false);
                tamamlandi1.SetActive(true);
                tamamlandi2.SetActive(true);
                tamamlandi3.SetActive(false);
                tamamlandi4.SetActive(false);
                break;
            case 3:
                button1.SetActive(false);
                button2.SetActive(false);
                button3.SetActive(false);
                button4.SetActive(true);
                tamamlandi1.SetActive(true);
                tamamlandi2.SetActive(true);
                tamamlandi3.SetActive(true);
                tamamlandi4.SetActive(false);
                break;
            case 4:
                button1.SetActive(false);
                button2.SetActive(false);
                button3.SetActive(false);
                button4.SetActive(false);
                tamamlandi1.SetActive(true);
                tamamlandi2.SetActive(true);
                tamamlandi3.SetActive(true);
                tamamlandi4.SetActive(true);
                break;
            default:
                break;
        }
    }
}
