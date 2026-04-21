using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssistantEngineerGitSceneManager : MonoBehaviour
{
    // Water color is suppossed to be blue.
    Color waterColor = new Color(0.2f, 0.2f, 0.2f);

    public GameObject waterPrefab = null ;
    public Camera mainCamera = null;

    public TMPro.TextMeshProUGUI centerText= null;
    // Start is called before the first frame update
    void Start()
    {
        if(null!=this.centerText)
        {
            this.centerText.text = "Press left muse button to shoot." ;   
        }
    }

    // Update is called once per frame
    void Update()
    {
        CheckUserInput();
    }
    void CheckUserInput()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if(null!=this.centerText)
            {
                this.centerText.enabled = false ;
            }
        }

        if( null != mainCamera 
        && Input.GetMouseButton(0) 
        && Time.time>shootTimer)
        {
            shootTimer = Time.time + shootInterval;
            var ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            var waterBulletPrefab = Instantiate(waterPrefab
                , mainCamera.transform.position
                , Quaternion.identity);

            if(null!=waterBulletPrefab)
            {
                var renderer =waterBulletPrefab.GetComponent<MeshRenderer>();
                if(null!=renderer)
                {
                    renderer.material.color = waterColor;
                }
            }

            var offset = new Vector3(0.2f, 0.2f, 0);
            var forceDirection = ray.direction + offset;
            forceDirection.Normalize();

            waterBulletPrefab.GetComponent<Rigidbody>().AddForce(forceDirection * 700f);

        }
    }

    float shootInterval = 0.1f;
    float shootTimer = 0f;  
}
