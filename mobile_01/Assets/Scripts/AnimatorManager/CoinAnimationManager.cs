using DG.Tweening;
using Personal.Core.Singleton;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinAnimationManager : Singleton<CoinAnimationManager>
{
    public List<CollectableCoin> items = new List<CollectableCoin>();

    [Header("Scaling")]
    public float scalingTime = 0.2f;
    public float scalingDelay = 0.1f;
    public Ease ease = Ease.OutBack;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            StartAnimation();
        }
    }

    public void RegisterCoin(CollectableCoin i)
    {
        if (i != null && !items.Contains(i))
        {
            items.Add(i);
            i.transform.localScale = Vector3.zero;
        }
    }

    public void StartAnimation()
    {
        StopAllCoroutines();

        items.RemoveAll(p => p == null);

        StartCoroutine(ScaleCoinsByTime());
    }

    IEnumerator ScaleCoinsByTime()
    {
        foreach (var p in items)
        {
            if (p != null)
            {
                p.transform.DOKill();
                p.transform.localScale = Vector3.zero;
            }
        }

        yield return null;

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null)
            {
                continue;
            }

            items[i].transform
                .DOScale(1, scalingTime)
                .SetEase(ease)
                .SetLink(items[i].gameObject, LinkBehaviour.KillOnDestroy);

            yield return new WaitForSeconds(scalingDelay);
        }
    }
}