using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    private float timeCycle;
    // Start is called before the first frame update
    void Start()
    {
        timeCycle = Time.time;
        transform.eulerAngles = new Vector3(0, -90, 0);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.right * 0.75f * Time.deltaTime);
        /*if (Time.time - timeCycle >= 1.5f)
        {
            timeCycle = Time.time;
            transform.rotation = Quaternion.Euler(transform.rotation.x + 1, -90, 0);
        }*/
    }
}
