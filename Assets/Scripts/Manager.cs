using TMPro;
using UnityEngine;

public class Manager : MonoBehaviour
{
    public double screenSpan = 17.7; //meters
    GameObject[] Bodies;
    public float dt;
    public double scale; //one unity unit is this many meters
    private const double G = 6.67430e-11;
    public float fixedDt = 0.01f;
    float accumulator;
    public TMP_InputField scaleInput;
    public TMP_Dropdown scaleDropdown;
    void Start()
    {
        scale = screenSpan / 17.7; //one unity unit is this many meters
        Simulate();
    }

    void Update()
    {
        dt = Time.deltaTime;

            SimulateStep();


    }

    public void ChangeScale()
    {
        if (scaleInput.text == "")
        {
            scale = 17.7f;
        }
        else
        {
            double mult = int.Parse(scaleDropdown.options[scaleDropdown.value].text.Substring(1).Replace(",", ""));
            scale = (float.Parse(scaleInput.text) * mult) / 17.7;
        }
    }


    void SimulateStep()
    {
        foreach (GameObject body in Bodies)
        {
            CelestialBody celestialBody = body.GetComponent<CelestialBody>();
            celestialBody.netAcceleration = Vector2.zero;
        }

        foreach (GameObject bodyA in Bodies)
        {
            CelestialBody a = bodyA.GetComponent<CelestialBody>();

            foreach (GameObject bodyB in Bodies)
            {
                if (bodyA == bodyB) continue;

                CelestialBody b = bodyB.GetComponent<CelestialBody>();

                Vector2 toB = (b.pos - a.pos);

                float distance = toB.magnitude;
                distance = Mathf.Max(distance, 0.1f);

                float force = (float)((G * a.mass * b.mass) / (distance * distance));

                Vector2 acc = (force / a.mass) * toB.normalized;

                a.netAcceleration += acc;
            }
        }
        //lets set the first half positions of everything
        foreach (GameObject body in Bodies)
        {
            CelestialBody c = body.GetComponent<CelestialBody>();

            c.kv1 = c.velocity;
            c.ka1 = c.netAcceleration;
            c.posHalf1 = c.pos + c.kv1 * (dt / 2);

        }


        foreach (GameObject body in Bodies)
        {
            CelestialBody a = body.GetComponent<CelestialBody>();
            a.ka2 = Vector2.zero;
            foreach (GameObject bodyB in Bodies)
            {
                if (body == bodyB) continue;

                CelestialBody b = bodyB.GetComponent<CelestialBody>();

                Vector2 toB = (b.posHalf1 - a.posHalf1);

                float distance = toB.magnitude;
                distance = Mathf.Max(distance, 0.1f);

                float force = (float)((G * a.mass * b.mass) / (distance * distance));

                Vector2 acc = (force / a.mass) * toB.normalized;

                a.ka2 += acc;
            }
            a.kv2 = a.kv1 + (a.ka2 * (dt / 2));
        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody c = body.GetComponent<CelestialBody>();

            c.posHalf2 = c.pos + c.kv2 * (dt / 2);
        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody a = body.GetComponent<CelestialBody>();
            a.ka3 = Vector2.zero;
            foreach (GameObject bodyB in Bodies)
            {
                if (body == bodyB) continue;

                CelestialBody b = bodyB.GetComponent<CelestialBody>();

                Vector2 toB = (b.posHalf2 - a.posHalf2);

                float distance = toB.magnitude;
                distance = Mathf.Max(distance, 0.1f);

                float force = (float)((G * a.mass * b.mass) / (distance * distance));

                Vector2 acc = (force / a.mass) * toB.normalized;

                a.ka3 += acc;
            }
        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody c = body.GetComponent<CelestialBody>();
            c.kv3 = c.kv1 + c.ka3 * dt;
            c.posFull = c.pos + c.kv3 * dt;

        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody a = body.GetComponent<CelestialBody>();
            a.ka4 = Vector2.zero;
            foreach (GameObject bodyB in Bodies)
            {
                if (body == bodyB) continue;

                CelestialBody b = bodyB.GetComponent<CelestialBody>();

                Vector2 toB = (b.posFull - a.posFull);

                float distance = toB.magnitude;
                distance = Mathf.Max(distance, 0.1f);

                float force = (float)((G * a.mass * b.mass) / (distance * distance));

                Vector2 acc = (force / a.mass) * toB.normalized;

                a.ka4 += acc;
            }
        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody c = body.GetComponent<CelestialBody>();
            c.kv4 = c.kv1 + c.ka4 * dt;
        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody c = body.GetComponent<CelestialBody>();

            Vector2 aAvg = (c.ka1 + 2 * c.ka2 + 2 * c.ka3 + c.ka4) / 6;

            c.velocity = c.kv1 + aAvg * dt;

            Vector2 vAvg = (c.kv1 + 2 * c.kv2 + 2 * c.kv3 + c.kv4) / 6;
            c.pos += vAvg * dt;
            c.transform.position = c.pos / (float)scale;
        }


    }
    /*
    void SimulateStep()
    {
        foreach (GameObject body in Bodies)
        {
            CelestialBody celestialBody = body.GetComponent<CelestialBody>();
            celestialBody.netAcceleration = Vector2.zero;
        }
        foreach (GameObject bodyA in Bodies)
        {
            CelestialBody a = bodyA.GetComponent<CelestialBody>();

            foreach (GameObject bodyB in Bodies)
            {
                if (bodyA == bodyB) continue;

                CelestialBody b = bodyB.GetComponent<CelestialBody>();

                Vector2 toB = (b.pos - a.pos);

                float distance = toB.magnitude;
                distance = Mathf.Max(distance, 0.1f);

                float force = (float)((G * a.mass * b.mass) / (distance * distance));

                Vector2 acc = (force / a.mass) * toB.normalized;

                a.netAcceleration += acc;
            }
        }

        foreach (GameObject body in Bodies)
        {
            CelestialBody c = body.GetComponent<CelestialBody>();

            //THIS IS EULER INTEGRATION
            //c.velocity += c.netAcceleration * dt;
            //c.pos += c.velocity * dt;

            //c.transform.position = (c.pos / (float)scale);

            //velocity has to be the final slope, weighted and averaged

            //start from the beginning, where we find k1 based off off
            Vector2 kv1 = c.velocity;
            Vector2 ka1 = c.netAcceleration;
            Vector2 kv2 = kv1 + ka1 * (dt / 2);
            Vector2 posHalf = c.pos + kv1 * (dt / 2);

            //lets set the actual bodies internal variable to this first posHalf
            c.posHalf1 = posHalf;


            //we need to calculate what the net acceleration would be at this location
            //remember, this net acceleration must be from position of ALL other planets HALF1;'s
            Vector2 ka2 = Vector2.zero;
            foreach (GameObject bodyA in Bodies)
            {
                CelestialBody a = bodyA.GetComponent<CelestialBody>();

                foreach (GameObject bodyB in Bodies)
                {
                    if (bodyA == bodyB) continue;

                    CelestialBody b = bodyB.GetComponent<CelestialBody>();

                    Vector2 toB = (b.posHalf1 - posHalf);

                    float distance = toB.magnitude;
                    distance = Mathf.Max(distance, 0.1f);

                    float force = (float)((G * a.mass * b.mass) / (distance * distance));

                    Vector2 acc = (force / a.mass) * toB.normalized;

                    ka2 += acc;
                }
            }

            Vector2 kv3 = kv1 + ka2 * (dt / 2);
            Vector2 posHalf2 = c.pos + kv3*(dt/ 2);
            
            Vector2 ka3 = Vector2.zero;
            foreach (GameObject bodyA in Bodies)
            {
                CelestialBody a = bodyA.GetComponent<CelestialBody>();

                foreach (GameObject bodyB in Bodies)
                {
                    if (bodyA == bodyB) continue;

                    CelestialBody b = bodyB.GetComponent<CelestialBody>();

                    Vector2 toB = (b.pos - posHalf2);

                    float distance = toB.magnitude;
                    distance = Mathf.Max(distance, 0.1f);

                    float force = (float)((G * a.mass * b.mass) / (distance * distance));

                    Vector2 acc = (force / a.mass) * toB.normalized;

                    ka3 += acc;
                }
            }

            Vector2 kv4 = kv1 + ka3 * dt;
            Vector2 posFinal = c.pos + kv3 * dt;

            Vector2 ka4 = Vector2.zero;
            foreach (GameObject bodyA in Bodies)
            {
                CelestialBody a = bodyA.GetComponent<CelestialBody>();

                foreach (GameObject bodyB in Bodies)
                {
                    if (bodyA == bodyB) continue;

                    CelestialBody b = bodyB.GetComponent<CelestialBody>();

                    Vector2 toB = (b.pos - posFinal);

                    float distance = toB.magnitude;
                    distance = Mathf.Max(distance, 0.1f);

                    float force = (float)((G * a.mass * b.mass) / (distance * distance));

                    Vector2 acc = (force / a.mass) * toB.normalized;

                    ka4 += acc;
                }
            }

            Vector2 aAvg = (ka1 + 2 * ka2 + 2 * ka3 + ka4) / 6;

            c.velocity = kv1 + aAvg * dt;

            Vector2 vAvg = (kv1 + 2 * kv2 + 2 * kv3 + kv4) / 6;
            c.pos += vAvg * dt;
        }
    }

    */
    public void Simulate()
    {
        Bodies = GameObject.FindGameObjectsWithTag("Planet");
    }
}