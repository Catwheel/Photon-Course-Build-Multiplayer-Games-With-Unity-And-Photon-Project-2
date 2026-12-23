using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityStandardAssets.Characters.FirstPerson;
using System.Runtime.CompilerServices;

public class PlayerSetup : MonoBehaviourPunCallbacks
{
    public GameObject[] FPS_Hands_ChildGameObjects;
    public GameObject[] Soldier_ChildGameObjects;
    public GameObject playerUIPrefab;
    private PlayerMovementController playerMovemnetController;

    public Camera FPSCamera;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        playerMovemnetController = GetComponent<PlayerMovementController>();
        if(photonView.IsMine)
        { 
            foreach(GameObject gameObject in FPS_Hands_ChildGameObjects)
            {
                gameObject.SetActive(true);
            }
            foreach(GameObject gameObject in Soldier_ChildGameObjects)
            {
                gameObject.SetActive(false);
            }

            //Instantiate PlayerUI
            GameObject playerUIGameObject = Instantiate(playerUIPrefab);
            playerMovemnetController.joystick = playerUIGameObject.transform.Find("Fixed Joystick").GetComponent<Joystick>();
            playerMovemnetController.fixedTouchField = playerUIGameObject.transform.Find("RotationTouchField").GetComponent<FixedTouchField>();

            FPSCamera.enabled = true;
            animator.SetBool("IsSoldier", false);
        }
        else
        {
            foreach(GameObject gameObject in FPS_Hands_ChildGameObjects)
            {
                gameObject.SetActive(false);
            }
            foreach(GameObject gameObject in Soldier_ChildGameObjects)
            {
                gameObject.SetActive(true);
            }

            playerMovemnetController.enabled = false;
            GetComponent<RigidbodyFirstPersonController>().enabled = false;

            FPSCamera.enabled = false;
            animator.SetBool("IsSoldier", true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
