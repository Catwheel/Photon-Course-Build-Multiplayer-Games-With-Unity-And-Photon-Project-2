using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using System.Numerics;

public class MobileFPSGameManager : MonoBehaviour
{
    [SerializeField] GameObject playerPrefab;
    // Start is called before the first frame update
    void Start()
    {
        if(PhotonNetwork.IsConnectedAndReady)
        {
            if(playerPrefab != null)
            {
                int RandomPoint = Random.Range(-10,10);
                PhotonNetwork.Instantiate(playerPrefab.name, new UnityEngine.Vector3(RandomPoint,0f,RandomPoint),UnityEngine.Quaternion.identity);
            }
            else
            {
                Debug.Log("Please allocate playerprefab for mobilefpsgamemanager");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
