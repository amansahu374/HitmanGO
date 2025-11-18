using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItweenEample : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        iTween.MoveTo(gameObject, iTween.Hash(
            "y", 0,
            "time", 1f,
            "delay", 1f,
            "easetype", iTween.EaseType.easeOutElastic,
            "looptype", iTween.LoopType.pingPong));

        iTween.RotateTo(gameObject, iTween.Hash(
            "y", 90,
            "time", 1f,
            "delay", 1f,
            "easetype", iTween.EaseType.easeOutElastic,
            "looptype", iTween.LoopType.pingPong));

        iTween.ColorTo(gameObject, iTween.Hash(
            "r", 1f,
            "g", .8f,
            "b", .1f,
            "time", 1f,
            "delay", 1f,
            "easetype", iTween.EaseType.easeOutElastic,
            "looptype", iTween.LoopType.pingPong));

        iTween.PunchScale(gameObject, iTween.Hash(
            "y", .5f,
            "time", 1f,
            "delay", 1f,
            "easetype", iTween.EaseType.easeOutElastic,
            "looptype", iTween.LoopType.pingPong));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
