using UnityEngine;
using UnityEngine.UI;

public class UIHandle : MonoBehaviour
{
    public Text levelText;
    public GameObject levelImage;

    void Awake()
    {
        GameManager.instance.levelImage = levelImage;
        GameManager.instance.levelText = levelText;
    }

}
