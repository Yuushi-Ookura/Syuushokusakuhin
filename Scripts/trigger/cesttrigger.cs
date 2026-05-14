using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class cesttrigger : MonoBehaviour
{
    [SerializeField] MeshFilter mesh;
    [SerializeField] Mesh GetMesh;
    [SerializeField] Mesh resetmesh;
    [SerializeField] bool GetMeshBool;

    [SerializeField] AudioSource Audio;

    [SerializeField] ParticleSystem system;
    [SerializeField] Scriptobj_S scj;

    [HideInInspector] bool num;
    [SerializeField] PlayableDirector playable;
    [SerializeField] GameObject Camera;
    [SerializeField] float timer;
    [SerializeField] float maxtimer;

  

    [SerializeField] public bahumaneger Bahumaneger;

    private bool OpenChest;
 // Start is called before the first frame update
    void Start()
    {
         Camera.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!GetMeshBool)
        {
            return;
        }
          if(Input.GetKey(KeyCode.Space)
            ||Input.GetKey(KeyCode.Joystick1Button0)
            &&GetMeshBool
            &&timer < intaractiv.Inc.Maxtimer)
          {
             intaractiv.Inc.Maxtimer = maxtimer;
             timer += Time.deltaTime;
             intaractiv.Inc.Timer(timer);   
            

        }
        if (timer > intaractiv.Inc.Maxtimer&&!OpenChest)
        {
            mesh.mesh = GetMesh;
            Gamemaneger.Instance.Rand = Random.Range(1, 100);
            Debug.Log(Gamemaneger.Instance.Rand);
            scj.Chastcount--;
            
            StartCoroutine(timeline());
            Audio.Play();
            timer = 0;
            intaractiv.Inc.Intaractiv.fillAmount = 0f;
            intaractiv.Inc.panell.SetActive(false);
            intaractiv.Inc.enabled = false;
            OpenChest = true;
        }
       
      
            
            if(Audio.isPlaying)
            {


                //パーティクル色変更
            switch (Gamemaneger.Instance.StatusUPnum)
               {
                case StatusType.AttackUP:
                    var main = system.main;
                    main.startColor = Color.red;
                    break;

                    case StatusType.DefenseUP:
                    var main2 = system.main;
                    main2.startColor = Color.green;
                    break;
                  case StatusType.AttackDown:
                    var main3 = system.main;
                    main3.startColor = Color.blue;
                    break;
                 }
            //再生
            system.Play();
            

            }

     
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Playerhand"))
        {
           
           GetMeshBool = true;
            intaractiv.Inc.panell.SetActive(true);
            if (!Gamemaneger.Instance.Contororar)
            {
                intaractiv.Inc.text.text = "Spaceを押して宝箱を開けよう！！";
               
            }
            else
            {
                intaractiv.Inc.text.text = "Aボタンを押して宝箱を開けよう！！";
            }
           
            intaractiv.Inc.Intaractiv.fillAmount = 0f;


        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag("Playerhand"))
        {
            mesh.mesh = resetmesh;
            GetMeshBool = false;
            intaractiv.Inc.Intaractiv.fillAmount = 0f;
            intaractiv.Inc.panell.SetActive(false);


        }
    }
    IEnumerator timeline()
    {
        playerzanki.Inc.Camera.SetActive(false);
        Playermove.Inc.Anim_player.SetTrigger("FirstSave");
        Playermove.Inc.Anim_player.SetBool("otakaraget", true);
        Playermove.Inc.PlayerMesh.enabled = true;
        playable.Play();

        yield return null;
    }

    public void Desutoroy()
    {
        Bahumaneger.BahuTexton = true;
        playerzanki.Inc.Camera.SetActive(true);
        Playermove.Inc.Anim_player.SetBool("otakaraget", false);
        Playermove.Inc.PlayerMesh.enabled = false;
        Destroy(gameObject);
    }
   
}
