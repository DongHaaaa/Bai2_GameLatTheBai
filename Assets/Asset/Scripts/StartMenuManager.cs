using UnityEngine;

public class StartMenuManager : MonoBehaviour
{
    void Start()
    {
        gameObject.SetActive(true);
    }
    public void ClickStartButton()
    {
        gameObject.SetActive(false);
    }
}
