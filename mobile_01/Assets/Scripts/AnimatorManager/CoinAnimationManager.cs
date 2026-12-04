using DG.Tweening;
using Personal.Core.Singleton;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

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
        if (!items.Contains(i))
        {
            items.Add(i);
            i.transform.localScale = Vector3.zero;

        }
    }

    public void StartAnimation()
    {
        StartCoroutine(ScaleCoinsByTime());
    }

    IEnumerator ScaleCoinsByTime()
    {
        foreach (var p in items)
        {
            p.transform.localScale = Vector3.zero;
        }

        //Sort(); NÃO FOI NECESSÁRIO USAR NESSE PROJETO, DEPOIS QUE EU CORRIGI
        // UM ERRO NO PFB_COIN

        yield return null;

        for (int i = 0; i < items.Count; i++)
        {
            items[i].transform.DOScale(1, scalingTime).SetEase(ease);
            yield return new WaitForSeconds(scalingDelay);
        }
    }

    /*private void Sort()
    {
        items = items.OrderBy(
            x => Vector3.Distance(this.transform.position, x.transform.position)).ToList();
    }*/
}
