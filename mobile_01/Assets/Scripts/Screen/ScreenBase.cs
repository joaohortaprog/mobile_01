using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using DG.Tweening;

namespace Screens
{

    public enum ScreenType
    {
        Panel,
        Info_Panel,
        Shop
    }

    public class ScreenBase : MonoBehaviour
    {
        public ScreenType screenType;

        public List<Transform> listOfObjects;
        public List<Typer> listOfPhrases;

        public bool startHidden = false;

        [Header("Animation")]
        public float animationDuration = 1f;
        public float delayBetweenObjects = 0.1f;

        private void Start()
        {
            if (startHidden)
            {
                HideObjects();
            }
        }

        [Button]
        protected virtual void Show()
        {
            Debug.Log("Show");
            ShowObjects();
        }

        [Button]
        protected virtual void Hide()
        {
            Debug.Log("Hide");
            HideObjects();
        }

        private void ShowObjects()
        {
            if (!Application.isPlaying)
            {
                ForceShowObjects();
                return;
            }

            float delay = 0f;

            foreach (var i in listOfObjects)
            {
                i.DOKill();

                i.localScale = Vector3.zero;
                i.gameObject.SetActive(true);

                i.DOScale(Vector3.one, animationDuration)
                    .SetDelay(delay)
                    .SetEase(Ease.OutBack);

                delay += delayBetweenObjects;
            }

            Invoke(nameof(StartType), delayBetweenObjects * listOfObjects.Count);

        }

        private void StartType()
        {
            for (int i = 0; i < listOfPhrases.Count; i++)
            {
                listOfPhrases[i].StartType();
            }
        }

        private void ForceShowObjects()
        {
            foreach (var i in listOfObjects)
            {
                i.localScale = Vector3.one;
                i.gameObject.SetActive(true);
            }
        }

        private void HideObjects()
        {
            foreach (var i in listOfObjects)
            {
                if (Application.isPlaying)
                {
                    i.DOKill();
                }

                i.gameObject.SetActive(false);
            }
        }

    }
}
