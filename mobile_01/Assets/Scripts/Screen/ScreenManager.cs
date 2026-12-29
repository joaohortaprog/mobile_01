using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Personal.Core.Singleton;

namespace Screens
{
    public class ScreenManager : Singleton<ScreenManager>
    {
        public List<ScreenBase> screenBases;

        public ScreenType startScreen = ScreenType.Start_Screen;

        private ScreenBase _currentScreen;

        protected override void Awake()
        {
            base.Awake();
            HideAll();
        }

        private void Start()
        {
            ShowByType(startScreen);
        }

        public void ShowByType(ScreenType type)
        {
            if (_currentScreen != null) _currentScreen.Hide();

            var nextScreen = screenBases.Find(i => i.screenType == type);

            nextScreen.Show();
            _currentScreen = nextScreen;
        }

        public void HideAll()
        {
            screenBases.ForEach(i => i.Hide());
        }


    }
}

