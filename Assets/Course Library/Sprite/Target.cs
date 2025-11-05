using System.Collections;
using System.Security;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;

public class Target : MonoBehaviour
{

    private float maxspeed =17.0f;
    private float minspeed = 14.0f;
    private float maxtork = 10.0f;
    private float Spawnposy = -1.0f;
    private float Rangex = 4.0f;
    public  GameManager gamemanager;
    public int point;
    public ParticleSystem particle;


    private Rigidbody targetRb;

    private Vector3 Randomspeed()
    {
        return Vector3.up * Random.Range(minspeed, maxspeed);
    }
    private float RandomTorque()
    {

        return Random.Range(-maxtork, maxtork);
    }

    private Vector3 Spawnpos()
    {

        return new Vector3(Random.Range(-Rangex, Rangex), Spawnposy);
    }


    private void OnMouseDown()
    {
        if (gamemanager.İsGameOver)
        {
            Destroy(gameObject);
            gamemanager.UptadeScore(point);
            Instantiate(particle, transform.position, particle.transform.rotation);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!gameObject.CompareTag("Bad"))
        {
            gamemanager.GameOver();
        }
        Destroy(gameObject);
    }


    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        targetRb.AddForce(Randomspeed(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque());
        transform.position = Spawnpos();
        gamemanager = GameObject.Find("gameManager").GetComponent<GameManager>();
        }

    // Update is called once per frame
    void Update()
    {
    
    }
}

