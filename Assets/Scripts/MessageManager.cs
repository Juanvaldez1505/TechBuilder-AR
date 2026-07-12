using TMPro;
using UnityEngine;
using System.Collections;

public class MessageManager : MonoBehaviour
{
    public static MessageManager Instance;

    public GameObject panel;
    public TMP_Text messageText;

    private Coroutine coroutine;

    private void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }

    public void ShowMessage(string mensaje, float tiempo = 2f)
    {
        if (coroutine != null)
            StopCoroutine(coroutine);

        coroutine = StartCoroutine(Show(mensaje, tiempo));
    }

    IEnumerator Show(string mensaje, float tiempo)
    {
        panel.SetActive(true);

        messageText.text = mensaje;

        yield return new WaitForSeconds(tiempo);

        panel.SetActive(false);
    }
}