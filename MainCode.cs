using System;
using UnityEngine;
using BepInEx;
using HarmonyLib;
using System.Collections;
using Photon.Pun;
using TMPro;
using Gorilla_Clicker;

namespace Gorilla_Clicker
{
    [BepInPlugin("GorillaClicker", "GorillaClicker", "1.0.0")]
    public class MainCode : BaseUnityPlugin
    {
        public static int Clicks = 0;
        public static TextMeshPro ClickerTMP;

        GameObject Clicker;
        GameObject ClickerText;

        void Awake()
        {
            Debug.Log("Loading Clicker");
        }

        void Start()
        {
            Debug.Log("DONE!");
            StartCoroutine(SpawnAfterLoad());
        }

        IEnumerator SpawnAfterLoad()
        {
            yield return new WaitForSeconds(5f);

            Clicker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var cubeRend = Clicker.GetComponent<Renderer>();
            cubeRend.material.shader = Shader.Find("GorillaTag/UberShader");
            cubeRend.material.color = Color.gray;

            var player = GorillaLocomotion.GTPlayer.Instance;

            ClickerText = new GameObject("ClickerText");
            ClickerText.transform.position = new Vector3(-63.1349f, 13f, -81.9488f);

            ClickerTMP = ClickerText.AddComponent<TextMeshPro>();
            ClickerTMP.text = "Clicks: 0\n This mod was made by UnityCube";
            ClickerTMP.fontSize = 30;
            ClickerTMP.color = Color.white;
            ClickerTMP.alignment = TextAlignmentOptions.Center;
            ClickerTMP.rectTransform.sizeDelta = new Vector2(50f, 50f);
            ClickerTMP.transform.localScale = new Vector3(0.02f, 0.02f, 0.02f);

            

            BoxCollider col = Clicker.GetComponent<BoxCollider>();
            col.isTrigger = true;

            Rigidbody rb = Clicker.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            Clicker.AddComponent<ClickerTrigger>();

            Clicker.layer = 18;

            Clicker.transform.position = new Vector3(-63.1349f, 12.3531f, -81.9488f);
            Clicker.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            Debug.Log("Clicker Spawned After Load!");
            ClickerText.AddComponent<RotateCLickerText>();
        }

        public static void AddClick()
        {
            Clicks++;
            if (ClickerTMP != null)
            {
                ClickerTMP.text = $"Clicks: {Clicks}\nThis mod was made by UnityCube";
            }
        }

    }
}

public class ClickerTrigger : GorillaPressableButton
{
    public override void ButtonActivation()
    {
        Debug.Log("Clicker Pressed!");
        MainCode.AddClick();
    }
}



public class RotateCLickerText : MonoBehaviour
{
    void Update()
    {
        var player = GorillaLocomotion.GTPlayer.Instance;
        if (player != null)
        {
            transform.LookAt(player.headCollider.transform);
            transform.Rotate(0, 180f, 0);
        }
    }
}