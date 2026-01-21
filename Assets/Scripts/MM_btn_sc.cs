using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MM_btn_sc : MonoBehaviour
{
    public void MM_Click (string ScaneName)
    {
        SceneManager.LoadScene(ScaneName);
    }
}
