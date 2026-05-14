using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using Unity.VisualScripting;
using UnityEngine;


public class Playermove : MonoBehaviour
{
    public static Playermove Inc {  get; private set; }
    [SerializeField] float speed;
    //[SerializeField] Animator Move_anime;
    [SerializeField] Scriptobj_S statacu;
    [SerializeField] AudioSource moveaudio;

    [SerializeField] float maxtime;
    [SerializeField] bool UPmove;
    
    [SerializeField] Rigidbody rs3;

     public Animator  Anim_player;

    public SkinnedMeshRenderer PlayerMesh;
    public GameObject player;
    public Transform viwpoint;
   public bool isstop;
   public bool ismove;

    [HideInInspector] public BoxCollider Bcollider;
    private void Awake()
    {
        if (Inc == null)
        {
            Inc= this;
        }
       Bcollider=player.GetComponent<BoxCollider>();
    }
    void Start()
    {
        PlayerMesh.enabled = false;
      
            this.transform.position = Gamemaneger.Instance.playerpos;
        
       
            this.transform.localEulerAngles = Gamemaneger.Instance.roteto;
        
       
    }

    void Update()
    {
        Vector3 camera;
        float x, z;
        if (Inputsystem.Ins.isstop)
        {
            moveaudio.Stop();
            x = 0;
            z = 0;
            rs3.velocity = Vector3.zero;
            isstop = true;
            ismove = false;
            return;
        }
        if (statacu.playerzannki == 0 || Gamemaneger.Instance.Gamecuria)
        {
            moveaudio.Stop();
            return;
        }
        Gamemaneger.Instance.roteto = this.transform.localEulerAngles;

        
        if (!Gamemaneger.Instance.Contororar)
        {
            x = Input.GetAxis("Horizontal");
            z = Input.GetAxis("Vertical");
        }
        else
        {
            x = Input.GetAxis("L_stick_H");
            z = Input.GetAxis("L_stick_V");
        }

        Gamemaneger.Instance.playerpos = this.transform.position;
        isstop = (x == 0 && z == 0);

        Vector3 move = new Vector3(x, 0, z)  * speed;
        if (Camera.main != null)
        {
             camera = Camera.main.transform.rotation * move;
            rs3.velocity = camera;
            Vector3 cameraEuler = Camera.main.transform.eulerAngles;
            transform.rotation = Quaternion.Euler(0, cameraEuler.y, 0);

        }



       
      
        //Move_anime.SetBool("stop", isstop);
        if (!isstop)
        {
            maxtime += Time.deltaTime;
            if (maxtime > 2 && !Gamemaneger.Instance.Demo)
            {
                statacu.EnemyRandmu = Random.Range(0.0f, 101f);
                maxtime = 0;
            }
            StartCoroutine(Rand());

            Vector3 dir = rs3.velocity.normalized;
            dir.y = 0;
            if (dir != Vector3.zero)
            {
                transform.forward = dir;
            }
            if (!ismove)
            {
                moveaudio.Play();
                ismove = true;
            }
        }
        else
        {
            statacu.EnemyRandmu = 0;
            moveaudio.Stop();
            ismove = false;
        }
       
    }

    IEnumerator Rand()
    {
        yield return null;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("kaidann"))
        {
            UPmove = true;
            Debug.Log("UPMOve");
        }
    }
   
}
