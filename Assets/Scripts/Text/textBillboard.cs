using UnityEngine;

public class textBillboard : MonoBehaviour
{

    public Transform cam;

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(cam.position);
        transform.Rotate(new Vector3(0f, 180, 0f));
    }
}
