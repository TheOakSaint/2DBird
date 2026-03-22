using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthStates : MonoBehaviour
{

    public static HealthStates instance { get; private set; }

    Sprite[] heart;

    public Sprite healthState1;
    public Sprite healthState2;
    public Sprite healthState3;
    public Sprite healthState4;
    public Sprite healthState5;
    public Sprite healthState6;

    Image image;

    int currentState;

    // Start is called before the first frame update
    void Start()
    {
        heart = new Sprite[] { healthState1, healthState2, healthState3, healthState4, healthState5, healthState6 };
        image = GetComponent<Image>();
        currentState = 0;
        image.sprite = heart[currentState];
    }

    private void Awake()
    {
        instance = this;
    }

    public void Damaged()
    {
        if(currentState < 5)
            currentState++;
        image.sprite = heart[currentState];
    }
}
