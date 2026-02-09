using UnityEngine;
using UnityEngine.InputSystem;
public class SpinScript : MonoBehaviour
{private GameObject mCube;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mCube = GameObject.Find("Cube");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 1f, 0);
        if(Keyboard.current.spaceKey.wasPressedThisFrame){
            var cubeRenderer = mCube.GetComponent<Renderer>();
            cubeRenderer.material.SetColor("_Color", Color.green);}
    }
}
