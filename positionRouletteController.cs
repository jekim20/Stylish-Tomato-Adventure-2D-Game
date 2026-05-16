using UnityEngine;

public class positionRouletteController : MonoBehaviour
{
    float rotSpeed = 0;
    bool isSpinning = false;
    string[] luck = { "첫위치", "통과"};
    GameObject tomato;

    void Start()
    {
        this.tomato = GameObject.Find("tomato");
        this.rotSpeed = 10;
        isSpinning = true;
    }

    void Update()
    {
        if (tomato == null)
        {
            Time.timeScale = 0f;
            return;
        }

        Vector2 p1 = transform.position;
        Vector2 p2 = this.tomato.transform.position;
        Vector2 dir = p1 - p2;
        float d = dir.magnitude;
        float r1 = 1.0f;
        float r2 = 1.0f;

        if (isSpinning && Time.timeScale != 0)
        {
            transform.Rotate(0, 0, this.rotSpeed);


            if (d < r1 + r2)
            {
                GetComponent<AudioSource>().Play();
                this.rotSpeed = 0;  
            }

            if (Mathf.Abs(rotSpeed) < 0.01f)
            {
                isSpinning = false;
                int selectedluck = (int)Mathf.Round(transform.rotation.eulerAngles.z / 60f) % luck.Length;
                Debug.Log(luck[selectedluck]);
                
                if (luck[selectedluck] == "첫위치")
                {
                    this.tomato.transform.position = new Vector3(-8f, -0.55f, 0f);
                }
            }
        }
    }
}
