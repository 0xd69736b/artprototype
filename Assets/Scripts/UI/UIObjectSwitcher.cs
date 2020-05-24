using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIObjectSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private int clicksToShow = 3;
    [SerializeField] private int clicksToHide = 4;

    private int clicksDone = 0;

    public void OnClick()
    {
        ++clicksDone;

        if (clicksDone == clicksToShow)
        {
            target.SetActive(true);
        }

        if (clicksDone == clicksToHide)
        {
            target.SetActive(false);
            clicksDone = 0;
        }
    }

}
