
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject[] slides;

    private int currentSlide = 0;

    void Start()
    {
        ShowSlide();
    }

    void ShowSlide()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            slides[i].SetActive(i == currentSlide);
        }
    }

    public void NextSlide()
    {
        if (currentSlide < slides.Length - 1)
        {
            currentSlide++;
            ShowSlide();
        }
        else
        {
            CoffeeBeanTransition.Instance.LoadScene("CafeGame");
        }
    }

    public void PreviousSlide()
    {
        if (currentSlide > 0)
        {
            currentSlide--;
            ShowSlide();
        }
    }
}
