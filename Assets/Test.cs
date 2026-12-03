using PrimeTween;
using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Sequence.Create()
            .Chain(Tween.PositionX(transform, 5f, 1f))
            .Chain(Tween.PositionY(transform, 3f, 1f))
            .Chain(Tween.Scale(transform, 2f, 1f));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
