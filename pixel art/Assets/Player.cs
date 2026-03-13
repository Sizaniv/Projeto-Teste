using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private float _vida = 100f;


    void Awake()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        

    }

    public void RecebeDano(float dano)
    {
        _vida -= dano;
        
    }

    public void VerificarSeEstaMorto()
    {
        if(_vida <= 0)
        {
            _vida = 0;

            SceneManager.LoadScene(1);
        }
    }
}
