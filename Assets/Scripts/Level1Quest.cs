using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Level1Quest : MonoBehaviour
{
    private int enemiesDefeated = 0;
    private bool isCompleted = false;
    public static Level1Quest instance;
    public int desiredEnemies;
    private bool Briefcasefound = false;

    public GameObject questScreen;

    public Text quest1Text, quest2Text;

    public GameObject caseFoundScreen;

    public Animator cutSceneAnimator;
    public Camera mainCamera;
    public Camera cutSceneCamera;
    public GameObject findPortalScreen;

    public GameObject portalEffect;


    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cutSceneCamera.gameObject.SetActive(false); // Disable cutscene camera at start of game
        portalEffect.SetActive(false); // Set portal effect to be inactive at the start of the game

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            questScreen.SetActive(!questScreen.activeSelf); // Press Tab to open and close quest screen
        }
    }

    public void DefeatEnemey()
    {
        enemiesDefeated++;
        CheckQuestsCompletion();
        UpdateQuestStatus();

    }

    private void CheckQuestsCompletion() // Check that quest is completed 
    {
        if(Briefcasefound && enemiesDefeated >= desiredEnemies)
        {
            isCompleted = true; // Boolean used to Flag completed quests
            Debug.Log("Quest is completed");
            portalEffect.SetActive(true); // Activate portal effect when quest is completed
            StartCoroutine(PlayCutScene()); // Call Coroutine function to play cutscene when quest is completed
        }
    }

    public void BriefCaseFound()
    {
        StartCoroutine(FoundCaseCO()); // Call Coroutine function when briefcase is found 
        Briefcasefound = true;
        CheckQuestsCompletion(); // Call functions to create new quests 
        quest2Text.color = Color.green; // Change quest text to green when completed
    }

    private void UpdateQuestStatus()
    {
        if(enemiesDefeated >= desiredEnemies)
        {
            quest1Text.color = Color.green; // Change quest text to green when completed
        }
    }

    public bool IsCompleted()
    {
        return isCompleted;
    }
    IEnumerator FoundCaseCO() //Track when briefcase is found and display text for 3 seconds
    {
        caseFoundScreen.SetActive(true);
        yield return new WaitForSeconds(3f);
        caseFoundScreen.SetActive(false);

    }

    IEnumerator PlayCutScene() // Coroutine to activate and deactivate the cutscene camerra 
    {
        mainCamera.gameObject.SetActive(false);
        cutSceneCamera.gameObject.SetActive(true);

        cutSceneAnimator.Play("Cutscene");
        yield return new WaitForSeconds(3f);
        findPortalScreen.SetActive(true);
        yield return new WaitForSeconds(3f);    
        findPortalScreen.SetActive(false);

        yield return new WaitForSecondsRealtime(cutSceneAnimator.GetCurrentAnimatorStateInfo(0).length); // Play Animation for duration of animation length

        cutSceneCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);

        Time.timeScale = 1f; // Resume game time after cutscene is finished once cutscene camera is deactivated 

        // Update quest text to indicate next objective 
        quest1Text.color = Color.red;  
        quest1Text.text = "FIND HIDDEN PORTAL";
        quest2Text.text = ""; // null string to remove quest text
    }
}
