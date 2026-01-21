using UnityEngine;
using UnityEngine.SceneManagement;

public class Geri_sc : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Sf1_scn");
        }

    }
}
