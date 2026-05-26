using UnityEngine;

public class Patron : MonoBehaviour
{
    public float maxExtraHeight;
    [Range(0, 1)]
    public float excitementLevel = 0.1f;

    public float speed = 1;
    public float speedMultiplier = 7.5f;

    public float decaySpeed = 0.5f;

    float offset = 0;

    public AnimationCurve speedcurve;

    float phase;

    public float speedShiftSpeed = 2f;

    public GameObject flagLeft, flagRight;

    public GameObject currentFlag;

    Vector3 original;
    public Allegience allegience;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        original = transform.localPosition;
        offset = Random.Range(0f, 5f);
        allegience = (Allegience)Random.Range(0, 2);

        bool hasFlag = Random.value > 0.95f;
        bool left = Random.value > 0.5f;
        if (hasFlag)
        {
            flagLeft.SetActive(left);
            flagRight.SetActive(!left);
            currentFlag = left ? flagLeft : flagRight;
        }
        else
        {
            flagLeft.SetActive(false);
            flagRight.SetActive(false);
        }

        GetComponent<Renderer>().material.color = RandomColor();
    }

    public void SetExcitementLevel(float level, int playerIndex)
    {
        if ((int)allegience != playerIndex && playerIndex != -1) return;
        excitementLevel = Mathf.Clamp01(level);
        //decaySpeed = Mathf.Clamp(decaySpeed + Random.Range(-0.2f, 0.2f), 0.2f, 10f);
    }

    // Update is called once per frame
    void Update()
    {
        speed = Mathf.Lerp(speed, speedcurve.Evaluate(excitementLevel) * speedMultiplier, Time.deltaTime * speedShiftSpeed);
        phase += Time.deltaTime * speed;
        float additionalHeight = excitementLevel * maxExtraHeight * ((Mathf.Sin(phase + offset) + 1) / 2);
        transform.localPosition = new Vector3(original.x, original.y + additionalHeight, original.z);

        excitementLevel = Mathf.Clamp01(excitementLevel - (Time.deltaTime * decaySpeed));
        if (currentFlag != null)
        {
            ChampionBase champ = PlayerManager.Instance.players[(int)allegience];
            Sprite flag = champ.championData.flag;
            currentFlag.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = flag;
        }
    }

    public Color RandomColor()
    {
        return new Color(Random.value / 2, Random.value / 2, Random.value / 2);
    }
}
