using UnityEngine;
using UnityEngine.UIElements;
public class CupCollisionTrigger : MonoBehaviour
{
    public GameObject particle;
    private bool isBallInCup = false; 
    public UIDocument uiDocument;
    private Label scoreText;
    private float timePassed = 0;
    private int time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = uiDocument.rootVisualElement.Q<Label>("Time");
    }

    // Update is called once per frame
    void Update()
    {
        if (isBallInCup == false) {
        timePassed += Time.deltaTime;
        time = Mathf.FloorToInt(timePassed);
        scoreText.text = "Time to get into cup: " + time + " seconds";
        }
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
        Instantiate(particle,transform.position,transform.rotation);
        isBallInCup = true;
        }
    }
}
