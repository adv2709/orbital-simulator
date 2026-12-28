using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UserInput : MonoBehaviour
{
    public GameObject AddBodyCanvas;
    private bool isAdding;
    public GameObject Name;
    public GameObject XCoord;
    public GameObject YCoord;
    public GameObject InitSpeed;
    public GameObject InitAngle;
    public GameObject Mass;
    public TMP_Dropdown XMultiplier;
    public TMP_Dropdown YMultiplier;
    public GameObject MassE;
    public GameObject BodyToSpawn;
    private void Start()
    {
        AddBodyCanvas.SetActive(false);
        isAdding = false;
    }

    public void Add()
    {
        Name.GetComponent<TMP_InputField>().text = "";
        AddBodyCanvas.SetActive(true);
        isAdding = false;
        XCoord.GetComponent<TMP_InputField>().text = "";
        YCoord.GetComponent<TMP_InputField>().text = "";
        InitSpeed.GetComponent<TMP_InputField>().text = "";
        InitAngle.GetComponent<TMP_InputField>().text = "";
        Mass.GetComponent<TMP_InputField>().text = "";
        MassE.GetComponent<TMP_InputField>().text = "";
        XMultiplier.value = 0;
        YMultiplier.value = 0;
    }

    public void CloseAddMenu()
    {
        AddBodyCanvas.SetActive(false);
        isAdding = false;
    }

    public bool isAddingBody()
    {
        return isAdding;
    }

    public void AddNewBody()
    {
       
        float x = float.Parse(XCoord.GetComponent<TMP_InputField>().text);
        float y = float.Parse(YCoord.GetComponent<TMP_InputField>().text);

        string xMultiplier = XMultiplier.options[XMultiplier.value].text;
        x*= int.Parse(xMultiplier.Substring(1).Replace(",",""));

        string yMultiplier = YMultiplier.options[YMultiplier.value].text;
        y *= int.Parse(yMultiplier.Substring(1).Replace(",",""));

        float speed = float.Parse(InitSpeed.GetComponent<TMP_InputField>().text);
        float angle = float.Parse(InitAngle.GetComponent<TMP_InputField>().text);


        float mass = float.Parse(Mass.GetComponent<TMP_InputField>().text);
        if (MassE != null)
        {
            float multiplierMass = float.Parse(MassE.GetComponent<TMP_InputField>().text);
            mass = mass * Mathf.Pow(10, multiplierMass);
        }

        Vector2 position = new Vector2(x, y);
        Vector2 velocity = new Vector2(speed * Mathf.Cos(angle * Mathf.Deg2Rad), speed * Mathf.Sin(angle * Mathf.Deg2Rad));
        GameObject newBody = Instantiate(BodyToSpawn);
        CelestialBody celestialBody = newBody.GetComponent<CelestialBody>();
        celestialBody.pos = position;
        celestialBody.Simulator = this.gameObject;
        celestialBody.velocity = velocity;
        celestialBody.mass = mass;
        celestialBody.Created();
        AddBodyCanvas.SetActive(false);
        GetComponent<Manager>().Simulate();
    }
}
