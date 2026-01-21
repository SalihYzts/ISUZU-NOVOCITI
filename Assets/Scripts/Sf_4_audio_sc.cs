using UnityEngine;

public class Sf_4_audio_sc : MonoBehaviour
{
    public AudioSource yangin;
    public AudioSource su;
    public AudioSource sizinti;
    public void yangin_btn()
    {
        stope();
        yangin.Play();
    }
    public void su_btn()
    {
        stope();
        su.Play();
    }
    public void sizinti_btn()
    {
        stope();
        sizinti.Play();
    }
    public void stope()
    {
        yangin.Stop();
        su.Stop();
        sizinti.Stop();
    }
}
