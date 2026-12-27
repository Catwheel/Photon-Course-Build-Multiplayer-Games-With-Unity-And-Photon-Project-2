using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class Shooting : MonoBehaviourPunCallbacks
{
    public Camera FPS_Camera;

    public GameObject hitEffectPrefab;
    [Header ("Health Related Stuff")]
    public float startHealth = 100f;
    private float health;
    public Image healthBar; 
    // Start is called before the first frame update
    void Start()
    {
        health = startHealth;
        healthBar.fillAmount = health/startHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Fire()
    {
        RaycastHit _Hit;
        Ray ray = FPS_Camera.ViewportPointToRay(new UnityEngine.Vector3(0.5f,0.5f));
        if(Physics.Raycast(ray,out _Hit,100f))
        {
            UnityEngine.Debug.Log(_Hit.collider.gameObject.name);
            GameObject hitEffectGameObject = Instantiate(hitEffectPrefab,_Hit.point,UnityEngine.Quaternion.identity);
            Destroy(hitEffectGameObject,0.5f);
        }

        if(_Hit.collider.gameObject.CompareTag("Player") && !_Hit.collider.gameObject.GetComponent<PhotonView>().IsMine)
        {
            _Hit.collider.gameObject.GetComponent<PhotonView>().RPC("TakeDamage", RPCTarget.AllBuffered,10f);
        }
    }
    [PunRPC]
    public void TakeDamage(float _damage, PhotonMessageInfo info)
    {
        health -= _damage;
        UnityEngine.Debug.Log(health);

        healthBar.fillAmount = health/startHealth;
        if(health <= 0f)
        {
            //Die();
            UnityEngine.Debug.Log(info.Sender.NickName + " killed " + info.PhotonView.Onwer.NickName);
        }
    }
}
