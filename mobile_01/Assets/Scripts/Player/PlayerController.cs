using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Personal.Core.Singleton;
using TMPro;
using DG.Tweening;


public class PlayerController : Singleton<PlayerController>
{
    //public variables
    [Header("Lerp")]
    public Transform target;
    public float lerpSpeed = 1f;

    public float speed = 1f;

    public string tagToCheckEnemy = "Enemy";
    public string tagToCheckEndLine = "EndLine";

    [Header("Game Screens")]
    public GameObject startScreen;    
    public GameObject endScreen;

    public bool invincible = false;

    [Header("UI Text")]
    public TextMeshPro uiTextPowerUp;

    [Header("Coin Setup")]
    public GameObject coinCollector;

    [Header("Animation and VFX")]
    public AnimatorManager animatorManager;
    public GameObject characterScale;
    public float characterScaleDuration = 1f;
    public Ease characterEase = Ease.Linear;
    public ParticleSystem vfxDeath;

    [Header("Limits")]
    //public float limit = 4.0f;
    public Vector2 limitVector = new Vector2 (-4, 4);
    
    [SerializeField] private BounceHelper _bounceHelper;

    //private variables
    private bool _canRun;
    private Vector3 _pos;
    private float _currentSpeed;
    private Vector3 _startPosition;
    private float _baseSpeedToAnimation = 5f;


    private void Start() 
    { 
        _startPosition = transform.position; 
        ResetSpeed();
        CharacterScale();
    }

    public void Bounce()
    {
        if (_bounceHelper != null)
        {
            _bounceHelper.Bounce();
        }
    }

    private void CharacterScale()
    {
        characterScale.transform.DOScale(1, characterScaleDuration).SetEase(characterEase);
    }

    // Update is called once per frame
    void Update()
    {
        if (!_canRun) return;

        _pos = target.position;
        _pos.y = transform.position.y;
        _pos.z = transform.position.z;

        if (_pos.x < limitVector.x) _pos.x = limitVector.x;
        else if (_pos.x > limitVector.y) _pos.x = limitVector.y;

        transform.position = Vector3.Lerp(transform.position, _pos, lerpSpeed * Time.deltaTime);
        transform.Translate(transform.forward * _currentSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == tagToCheckEnemy)
        {
            if (!invincible)
            {
                MoveBack();
                EndGame(AnimatorManager.AnimationType.DEATH);
            }
        }
    }

    private void MoveBack()
    {
        transform.DOMoveZ(-1f, .3f).SetRelative();
    }

    //ALTERNATIVA PARA EMPURRAR O OBSTÁCULO PRA FRENTE
    /*private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == tagToCheckEnemy)
        {
            if (!invincible)
            {
                MoveBack(collision.transform);
                EndGame(AnimatorManager.AnimationType.DEATH);
            }
        }
    }

    private void MoveBack(Transform t)
    {
        t.DOMoveZ(1f, .3f).SetRelative();
    }*/

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == tagToCheckEndLine)
        {
            if(!invincible) EndGame();
        }

    }

    public void StartToRun()
    {
        _canRun = true;
        animatorManager.Play(AnimatorManager.AnimationType.RUN, _currentSpeed / _baseSpeedToAnimation);
        startScreen.SetActive(false);
    }

    private void EndGame(AnimatorManager.AnimationType animationType = AnimatorManager.AnimationType.IDLE)
    {
        _canRun = false;
        animatorManager.Play(animationType);
        if(vfxDeath != null) vfxDeath.Play();
        endScreen.SetActive(true);
    }

    #region POWER UP
    public void SetPowerUpText(string s)
    {
        uiTextPowerUp.text = s;
    }

    public void PowerUpSpeedUp(float f)
    {
        _currentSpeed = f;
    }

    public void ResetSpeed()
    {
        _currentSpeed = speed;
    }

    public void SetInvincible(bool b = true)
    {
        invincible = b;
    }

    public void ChangeHeight(float amount, float duration, float animationDuration, Ease ease)
    {
        /*var p = transform.position;
        p.y = _startPosition.y + amount;
        transform.position = p;*/

        transform.DOMoveY(_startPosition.y + amount, animationDuration).SetEase(ease);
        Invoke(nameof(ResetHeight), duration);
    }

    //FORMA ALTERNATIVA DE AJUSTAR A ANIMAÇÃO
    //public void ResetHeight(float animationDuration)
    //{
        //var p = transform.position;
        //p.y = _startPosition.y;
        //transform.position = p;

        //transform.DOMoveY(_startPosition.y, animationDuration);
    //}

    public void ResetHeight()
    {
        /*var p = transform.position;
        p.y = _startPosition.y;
        transform.position = p;*/

        transform.DOMoveY(_startPosition.y, .1f);
    }

    public void ChangeCoinCollectorSize(float amount)
    {
        coinCollector.transform.localScale = Vector3.one * amount;
    }

    #endregion


}
