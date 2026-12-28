using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class CelestialBody : MonoBehaviour
{


    //initial conditions
    public float initialSpeed = 2f;

    //variables
    public Vector2 pos;
    public Vector2 velocity;
    public Vector2 acceleration;

    public float mass = 1;
    public Vector2 netAcceleration;
    private double scale = 300000000000.0 / 17.7; //one unity unit is this many meters


    public Vector2 posHalf1;
    public Vector2 posHalf2;
    public Vector2 posFull;

    public Vector2 kv1;
    public Vector2 kv2;
    public Vector2 kv3;
    public Vector2 kv4;

    public Vector2 ka1;
    public Vector2 ka2;
    public Vector2 ka3;
    public Vector2 ka4;
    public GameObject Simulator;
    Manager manager;



    void Start()
    {
        
    }

    public void Created()
    {
        manager = Simulator.GetComponent<Manager>();
        transform.position = pos/ (float)scale;
    }

    void Update()
    {

    }

    void Simulate()
    {
    }
}