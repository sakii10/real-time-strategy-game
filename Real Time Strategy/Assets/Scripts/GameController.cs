using System.Collections;
using System.Collections.Generic;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public int Gold;
    public Text goldText;
    public Transform alliesGroup;
    public Text alliesLeftText;
    public Transform enemiesGroup;
    public Text enemiesLeftText;
    private AudioSource myAudio;

    private void Awake()
    {
        Gold = 500;
        myAudio = GetComponent<AudioSource>();
        myAudio.Play();
    }

    private void Start()
    {
        StartCoroutine(GetMoney());
    }

    private void Update()
    {
        goldText.text = $"Gold: {Gold}";
        alliesLeftText.text = $"Allies left: {alliesGroup.childCount}";
        enemiesLeftText.text = $"Enemies left: {enemiesGroup.childCount}";
    }

    IEnumerator GetMoney()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            Gold += 100;
        }
    }
}
