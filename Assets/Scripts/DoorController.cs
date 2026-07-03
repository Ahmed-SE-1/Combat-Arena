using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.AI; // <-- Yeh line laazmi hai NavMesh tools use karne ke liye

public class DoorController : MonoBehaviour
{
    public Animator doorAnimator;
    public Button openButton;
    public NavMeshObstacle doorObstacle; // <-- Naya variable Obstacle ke liye

    private bool isPlayerNear = false;
    private bool isDoorOpening = false;

    void Start()
    {
        if (openButton != null) openButton.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (openButton != null && !isDoorOpening)
            {
                openButton.gameObject.SetActive(true);
                openButton.onClick.RemoveAllListeners();
                openButton.onClick.AddListener(OpenTheDoor);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (openButton != null)
            {
                openButton.gameObject.SetActive(false);
                openButton.onClick.RemoveAllListeners();
            }
        }
    }

    public void OpenTheDoor()
    {
        if (!isPlayerNear) return;

        if (isPlayerNear && !isDoorOpening)
        {
            StartCoroutine(DoorSequence());
        }
    }

    IEnumerator DoorSequence()
    {
        isDoorOpening = true;
        if (openButton != null) openButton.gameObject.SetActive(false);

        // --- RASTA KHOLEIN ---
        // Enemy ko guzarne ki ijazat dene ke liye obstacle band kar dein
        if (doorObstacle != null) doorObstacle.enabled = false;

        doorAnimator.SetTrigger("Open");

        yield return new WaitForSeconds(5f); // 5 second khula rahega

        doorAnimator.SetTrigger("Close");

        yield return new WaitForSeconds(1f); // Darwaza band hone ka intezar

        // --- RASTA BAND KAREIN ---
        // Darwaza band hone ke baad obstacle dobara on kar dein
        if (doorObstacle != null) doorObstacle.enabled = true;

        isDoorOpening = false;

        if (isPlayerNear) openButton.gameObject.SetActive(true);
    }
}