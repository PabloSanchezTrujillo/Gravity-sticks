using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private int LivesLeft = 3;
    [SerializeField] private float missilesFireRate = 5f;
    [SerializeField] private float vortexCooldown = 5f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform vortexPoint;
    [SerializeField] private MissilesSet missilesSet;
    [SerializeField] private VortexSet blueVortexSet;
    [SerializeField] private VortexSet redVortexSet;
    [SerializeField] private InputActionReference spawnRepulsionVortexAction;
    [SerializeField] private InputActionReference spawnAttractionVortexAction;
    [SerializeField] private Slider vortexCooldownBar;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private TweenBehaviours livesTween;
    [SerializeField] private TextAsset scoresFile;
    
    private BoxCollider2D _boxCollider2D;
    private Animation _damageAnimation;
    private float _nextTimeToShoot = 0f;
    private Queue<GameObject> _missilesQueue;
    private Queue<GameObject> _blueVortexQueue;
    private Queue<GameObject> _redVortexQueue;
    private float _nextVortexTime = 0f;
    private bool _enableVortexSpawn = true;
    
    private void Start()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _damageAnimation = GetComponent<Animation>();
        _missilesQueue = missilesSet.MissilesQueue;
        _blueVortexQueue = blueVortexSet.VortexQueue;
        _redVortexQueue = redVortexSet.VortexQueue;
        vortexCooldownBar.value = vortexCooldownBar.maxValue;
        
        livesText.text = LivesLeft.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        AutoShoot();

        if (Time.time >= _nextVortexTime)
        {
            _nextVortexTime = Time.time + vortexCooldown;
            _enableVortexSpawn = true;
        }

        if (!_enableVortexSpawn)
        {
            float remainingTime = _nextVortexTime - Time.time;
            float progress = 1 - remainingTime / vortexCooldown;
            vortexCooldownBar.value = Mathf.Clamp01(progress);
        }
    }

    private void AutoShoot()
    {
        if (Time.time >= _nextTimeToShoot)
        {
            _nextTimeToShoot = Time.time + missilesFireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (_missilesQueue.Count > 0)
        {
            GameObject missile = _missilesQueue.Dequeue();
            missile.transform.position = firePoint.position;
            missile.transform.rotation = firePoint.parent.rotation;
            missile.SetActive(true);
        }
    }

    private void OnEnable()
    {
        spawnRepulsionVortexAction.action.started += SpawnBlueVortex;
        spawnAttractionVortexAction.action.started += SpawnRedVortex;
    }

    private void OnDisable()
    {
        spawnRepulsionVortexAction.action.started -= SpawnBlueVortex;
        spawnAttractionVortexAction.action.started -= SpawnRedVortex;
    }

    private void SpawnBlueVortex(InputAction.CallbackContext context)
    {
        if (_blueVortexQueue.Count > 0 && _enableVortexSpawn)
        {
            GameObject blueVortex = _blueVortexQueue.Dequeue();
            blueVortex.transform.position = vortexPoint.position;
            blueVortex.transform.rotation = vortexPoint.rotation;
            blueVortex.SetActive(true);
            
            vortexCooldownBar.value = 0;
            _enableVortexSpawn = false;
        }
    }

    private void SpawnRedVortex(InputAction.CallbackContext context)
    {
        if (_redVortexQueue.Count > 0 && _enableVortexSpawn)
        {
            GameObject redVortex = _redVortexQueue.Dequeue();
            redVortex.transform.position = vortexPoint.position;
            redVortex.transform.rotation = vortexPoint.rotation;
            redVortex.SetActive(true);

            vortexCooldownBar.value = 0;
            _enableVortexSpawn = false;
        }
    }

    public void TakeDamage()
    {
        _damageAnimation.Play();
        
        LivesLeft--;
        livesText.text = LivesLeft.ToString();
        livesTween.ScaleDownText();
        scoreManager.ComboFinished();

        if (LivesLeft <= 0)
        {
            Time.timeScale = 0;
            gameOverPanel.SetActive(true);
            
            SaveScore();
        }
    }
    
    private void DisableCollider()
    {
        _boxCollider2D.enabled = false;
    }

    private void EnableCollider()
    {
        _boxCollider2D.enabled = true;
    }

    private void SaveScore()
    {
        ScoreEntry scoreEntry = new()
        {
            Player = "AAA",
            Score = scoreManager.TotalScore
        };
        
        string rawJson = scoresFile.text;
        ScoreListWrapper wrapper = JsonUtility.FromJson<ScoreListWrapper>(rawJson);
        wrapper.Scores.Add(scoreEntry);
        
        string filePath = AssetDatabase.GetAssetPath(scoresFile);
        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(filePath, json);
        
        AssetDatabase.ImportAsset(filePath);
    }
}
