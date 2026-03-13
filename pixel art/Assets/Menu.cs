using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
[SerializeField] private GameObject menuPrincipal;

[SerializeField] private GameObject config;

[SerializeField] private GameObject credito;

[SerializeField] private GameObject sair;

[SerializeField] private Slider sliderlVolume;

[SerializeField] private Slider sliderlMusica;

[SerializeField] private TMP_Text textNome;

    public void LoadGameScene()
    {
        SceneManager.LoadScene(0);
        
    }

    public void AbreConfig()
    {
        menuPrincipal.SetActive(false);
        config.SetActive(true);
    }

    public void AbraCreditos()
    {
        menuPrincipal.SetActive(false);
        credito.SetActive(true);
    }

    public void Sair()
    {
        menuPrincipal.SetActive(false);
        sair.SetActive(true);
    }

    public void ButtonVolta()
    {
        if(config.activeSelf)
        {
            config.SetActive(false);
            menuPrincipal.SetActive(true);
        }
        
        if(credito.activeSelf)
        {
            credito.SetActive(false);
            menuPrincipal.SetActive(true);
        }

        if(sair.activeSelf)
        {
            sair.SetActive(false);
             menuPrincipal.SetActive(true);
        }
    }

    public void OnVolumeChange()
    {
        Debug.Log(sliderlVolume.value);

        
    }

    public void OnMusicaChange()
    {
        Debug.Log(sliderlMusica.value);
    }

    public void SetPlayerUserName(TMP_InputField input)
    {
        Debug.Log(input.text);
    }
}