using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

public class Manager : MonoBehaviour
{
    public double screenSpan = 17.7; // meters
    public double scale = 1.0; // meters per Unity world unit
    public float fixedDt = 0.01f;
    public float maxFrameDt = 0.05f;

    public TMP_InputField scaleInput;
    public TMP_Dropdown scaleDropdown;

    private const double G = 6.67430e-11;
    private const double DefaultViewportWidthUnits = 17.7;

    private readonly List<GameObject> bodies = new List<GameObject>();
    private float accumulator;

    private void Start()
    {
        scale = screenSpan / DefaultViewportWidthUnits;
        RefreshBodies();
    }

    private void Update()
    {
        float frameDt = Mathf.Min(Time.deltaTime, maxFrameDt);
        accumulator += frameDt;

        while (accumulator >= fixedDt)
        {
            SimulateStep(fixedDt);
            accumulator -= fixedDt;
        }
    }

    public void ChangeScale()
    {
        if (scaleInput == null || string.IsNullOrWhiteSpace(scaleInput.text))
        {
            scale = screenSpan / DefaultViewportWidthUnits;
            return;
        }

        if (!double.TryParse(scaleInput.text, NumberStyles.Float, CultureInfo.InvariantCulture, out double inputValue) &&
            !double.TryParse(scaleInput.text, NumberStyles.Float, CultureInfo.CurrentCulture, out inputValue))
        {
            return;
        }

        double multiplier = 1.0;
        if (scaleDropdown != null && scaleDropdown.options != null && scaleDropdown.options.Count > 0)
        {
            string label = scaleDropdown.options[scaleDropdown.value].text;
            string cleaned = label.TrimStart('x', 'X').Replace(",", "").Trim();
            if (double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedMult) && parsedMult > 0)
            {
                multiplier = parsedMult;
            }
        }

        scale = (inputValue * multiplier) / DefaultViewportWidthUnits;
    }

    public void RefreshBodies()
    {
        bodies.Clear();
        GameObject[] found = GameObject.FindGameObjectsWithTag("Planet");
        for (int i = 0; i < found.Length; i++)
        {
            if (found[i] != null && found[i].GetComponent<CelestialBody>() != null)
            {
                bodies.Add(found[i]);
            }
        }
    }

    public void RegisterBody(GameObject body)
    {
        if (body != null && body.GetComponent<CelestialBody>() != null && !bodies.Contains(body))
        {
            bodies.Add(body);
        }
    }

    // Kept for backwards compatibility if UI buttons or other scripts call Simulate()
    public void Simulate()
    {
        RefreshBodies();
    }

    private void SimulateStep(float stepDt)
    {
        if (bodies.Count == 0 || Mathf.Approximately((float)scale, 0f))
        {
            return;
        }

        // Clean up any destroyed objects if bodies were removed at runtime
        bodies.RemoveAll(b => b == null);

        List<CelestialBody> simBodies = new List<CelestialBody>(bodies.Count);
        for (int i = 0; i < bodies.Count; i++)
        {
            CelestialBody cb = bodies[i].GetComponent<CelestialBody>();
            if (cb != null)
            {
                cb.netAcceleration = Vector2.zero;
                simBodies.Add(cb);
            }
        }

        // Initial acceleration k_a1
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody a = simBodies[i];
            for (int j = 0; j < simBodies.Count; j++)
            {
                if (i == j) continue;
                a.netAcceleration += ComputeAcceleration(a.pos, simBodies[j].pos, simBodies[j].mass);
            }
        }

        // Stage 1 -> Stage 2 half-step positions & velocities
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody c = simBodies[i];
            c.kv1 = c.velocity;
            c.ka1 = c.netAcceleration;
            c.posHalf1 = c.pos + c.kv1 * (stepDt * 0.5f);
        }

        // Stage 2 acceleration k_a2 & velocity k_v2
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody a = simBodies[i];
            a.ka2 = Vector2.zero;
            for (int j = 0; j < simBodies.Count; j++)
            {
                if (i == j) continue;
                a.ka2 += ComputeAcceleration(a.posHalf1, simBodies[j].posHalf1, simBodies[j].mass);
            }
            a.kv2 = a.kv1 + a.ka2 * (stepDt * 0.5f);
        }

        // Stage 2 -> Stage 3 half-step positions
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody c = simBodies[i];
            c.posHalf2 = c.pos + c.kv2 * (stepDt * 0.5f);
        }

        // Stage 3 acceleration k_a3 & velocity k_v3
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody a = simBodies[i];
            a.ka3 = Vector2.zero;
            for (int j = 0; j < simBodies.Count; j++)
            {
                if (i == j) continue;
                a.ka3 += ComputeAcceleration(a.posHalf2, simBodies[j].posHalf2, simBodies[j].mass);
            }
            a.kv3 = a.kv1 + a.ka3 * stepDt;
        }

        // Stage 3 -> Stage 4 full-step positions
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody c = simBodies[i];
            c.posFull = c.pos + c.kv3 * stepDt;
        }

        // Stage 4 acceleration k_a4 & velocity k_v4
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody a = simBodies[i];
            a.ka4 = Vector2.zero;
            for (int j = 0; j < simBodies.Count; j++)
            {
                if (i == j) continue;
                a.ka4 += ComputeAcceleration(a.posFull, simBodies[j].posFull, simBodies[j].mass);
            }
            a.kv4 = a.kv1 + a.ka4 * stepDt;
        }

        // Combine RK4 stages and update positions/transforms
        float invScale = 1f / (float)scale;
        for (int i = 0; i < simBodies.Count; i++)
        {
            CelestialBody c = simBodies[i];
            Vector2 aAvg = (c.ka1 + 2f * c.ka2 + 2f * c.ka3 + c.ka4) / 6f;
            Vector2 vAvg = (c.kv1 + 2f * c.kv2 + 2f * c.kv3 + c.kv4) / 6f;

            c.velocity = c.kv1 + aAvg * stepDt;
            c.pos += vAvg * stepDt;
            c.transform.position = new Vector3(c.pos.x * invScale, c.pos.y * invScale, c.transform.position.z);
        }
    }

    private Vector2 ComputeAcceleration(Vector2 fromPos, Vector2 toPos, double otherMass)
    {
        Vector2 delta = toPos - fromPos;
        float distance = Mathf.Max(delta.magnitude, 0.1f);
        double accMag = (G * otherMass) / ((double)distance * distance);
        return delta.normalized * (float)accMag;
    }
}