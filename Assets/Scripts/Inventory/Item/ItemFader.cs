using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using DG.Tweening;

public class ItemFader : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void FadeIn()
    {
        Color targetColor = new Color(1,1,1,1);
        spriteRenderer.DOColor(targetColor, Settings.fadeDuration);
    }
    public void FadeOut()
    {
        Color targetColor = new Color(1,1,1,Settings.targetAlpa);
        spriteRenderer.DOColor(targetColor, Settings.fadeDuration);
    }
}
