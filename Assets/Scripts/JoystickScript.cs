using Unity.VisualScripting;
using Unity.VisualScripting.InputSystem;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class JoystickScript : MonoBehaviour
{

    public GameObject player;
    public UIDocument uIDocument; 
    private VisualElement back;
    private VisualElement handle;
    private Vector2 startpos;
    private float maxradius = 100f;
    private Button restartbutton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        var root = uIDocument.rootVisualElement;
        back = root.Q<VisualElement>("joystickbackground");
        handle = root.Q<VisualElement>("joystickhandle");
        restartbutton = root.Q<Button>("RestartButton");

        back.RegisterCallback<PointerDownEvent>(OnPointerDown);
        back.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        back.RegisterCallback<PointerUpEvent>(OnPointerUp);
        restartbutton.clicked += RestartOnDeath;

    }

    void OnPointerDown(PointerDownEvent evt)
    {
        back.CapturePointer(evt.pointerId);
        startpos = evt.position;
    }

    public Vector2 inputvector;
    void OnPointerMove(PointerMoveEvent evt)
    {
        if (back.HasPointerCapture(evt.pointerId))
        {
            Vector2 diff = (Vector2) evt.position - startpos;
            float distance = Mathf.Min(diff.magnitude,maxradius);
            Vector2 dir = diff.normalized;
            Vector2 finalpos = dir * distance;

            handle.transform.position = new Vector2(finalpos.x,finalpos.y);
            inputvector = finalpos / maxradius;

        }
    }

    void OnPointerUp(PointerUpEvent evt)
    {
        back.ReleasePointer(evt.pointerId);
        handle.transform.position = Vector3.zero;
        inputvector = Vector2.zero;
    }


    void RestartOnDeath()
    {
        if(player.activeSelf == false)
        {
            SceneManager.LoadScene(1);
        }
    }



}
