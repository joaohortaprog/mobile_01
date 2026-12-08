using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(MeshRenderer))]

public class ColorChange : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public float colorChangeDuration = 0.2f;

    public Color startColor = Color.white;

    private Color _correctColor;
        
    private void OnValidate()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        _correctColor = meshRenderer.materials[0].GetColor("_Color");
        LerpColor();
    }

    private void LerpColor()
    {
        meshRenderer.materials[0].SetColor("_Color", startColor);
        meshRenderer.materials[0].DOColor(_correctColor, colorChangeDuration).SetDelay(0.5f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)) 
        {
            LerpColor();
        }
    }
}
