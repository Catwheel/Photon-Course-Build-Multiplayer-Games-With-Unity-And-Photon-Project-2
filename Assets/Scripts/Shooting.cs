using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Camera FPS_Camera;

    public GameObject hitEffectPrefab;
    // Start is called before the first frame update
    void Start()
    {
        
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
    }
}
