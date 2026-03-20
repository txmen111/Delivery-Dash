using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using System.Diagnostics.CodeAnalysis;
using UnityEditor.SettingsManagement;
using Unity.VisualScripting;
using System;
using UnityEngine.UI;

public class PrintToConsole : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] TextMeshProUGUI[] uiTexts; 

    [Header("Timer Settings")]
    [SerializeField] float startTime = 0;
    [SerializeField] float currentTime;
    [SerializeField] bool timerRunning = false;
    [SerializeField] TextMeshProUGUI finaltime;
    [SerializeField] float endTime = 1;

    [Header("Movement Settings")]
    [SerializeField] float currentSpeed;
    private float boostSpeed = 12f;
    private float normalSpeed = 7f;
    [SerializeField] bool boostSpeedActive = false;

    [Header("Debug Settings")]
    [SerializeField] int currentCheckpointIndex = 0;
    [SerializeField] float[] timeArray = new float[3];
    [SerializeField] bool hasStartedTime = false;
    [SerializeField] bool hasFinishedLap = false;
    [SerializeField] bool startDisabled = true;

    [Header("Surface Settings")]
    [SerializeField] float speedMultiplier = 1f; // 1.0 = full fart, 0.5 = halv fart

    void UpdateLapUI(int index, float time)
    {
        if (index < uiTexts.Length && uiTexts[index] != null)
        {
            // Formaterar till 2 decimaler
            uiTexts[index].text = "Tid " + (index + 1) + ": " + time.ToString("F2") + "s";
        }
    }

    IEnumerator DelayedAction()
    {
        yield return new WaitForSeconds(5f);
        boostSpeedActive = false;
    }
    public GameObject targetObject;
    private void Start()
    {
        targetObject.SetActive(!startDisabled);
    }
    public void Update()
    {
        // RÖRELSE - Nu multiplicerar vi med speedMultiplier i slutet
        if (Keyboard.current.wKey.isPressed)
            currentSpeed = (boostSpeedActive ? -boostSpeed : -normalSpeed) * speedMultiplier;
        else if (Keyboard.current.sKey.isPressed)
            currentSpeed = (boostSpeedActive ? boostSpeed : normalSpeed) * speedMultiplier;
        else
            currentSpeed = 0f;

        // Rotation och Translate (samma som förut)
        float direction = 0;
        if (Keyboard.current.dKey.isPressed) direction = -160f;
        else if (Keyboard.current.aKey.isPressed) direction = 160f;
        if (Keyboard.current.rKey.isPressed)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        transform.Rotate(0, 0, direction * Time.deltaTime);
        transform.Translate(0, currentSpeed * Time.deltaTime, 0);

        if (timerRunning)
        {
            currentTime = Time.time - startTime;
        }
    }
    // När man kör in i gräset
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Gräs-logik
        if (collision.CompareTag("grASS"))
        {
            speedMultiplier = 0.5f;
        }

        // 2. Einstein (Mållinjen) - Denna sätter bara att vi är redo att logga nästa checkpoint
        if (collision.CompareTag("Einstein"))
        {
            hasFinishedLap = true;
            Debug.Log("Passerade Einstein! Nästa checkpoint kommer registreras.");
        }

        if (collision.gameObject.CompareTag("Oil"))
        {
            speedMultiplier = 0.4f; // Sänker farten ännu mer på olja
        }
        

        // 3. Checkpoint-logik
        if (collision.CompareTag("Checkpoint"))
        {

            if (!hasStartedTime)
            {
                startTime = Time.time;
                timerRunning = true;
                hasStartedTime = true; 
                Debug.Log("Startade klockan!");
                return; 
            }

            if (hasStartedTime && hasFinishedLap)
            { 
                
                if (currentCheckpointIndex < timeArray.Length)
                {
                    timeArray[currentCheckpointIndex] = currentTime;
                    UpdateLapUI(currentCheckpointIndex, currentTime);


                    startTime = Time.time; 

                    currentCheckpointIndex++;
                    hasFinishedLap = false; 
                    Debug.Log("Checkpoint loggad!");
                    endTime = endTime + currentTime;
                   

                    if (currentCheckpointIndex >= timeArray.Length)
                    {
                        targetObject.SetActive(true);
                        endTime.ToString();
                        finaltime.text = "Sluttid: " + (endTime - currentTime) + "s";

                    }
                }
            }
        }

        // 4. Boost-logik
        if (collision.CompareTag("Boost"))
        {
            boostSpeedActive = true;
            Destroy(collision.gameObject);
            StartCoroutine(DelayedAction());
        }
    }
        private void OnTriggerExit2D(Collider2D collision)
        {
           
            if (collision.CompareTag("grASS"))
            {
                speedMultiplier = 1f; // Återställ till normal fart
            }
            if (collision.CompareTag("Oil"))
        {
            speedMultiplier = 1f; // Återställ till normal fart
        }
    } 
    
    }