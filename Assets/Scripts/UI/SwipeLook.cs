using UnityEngine;
using UnityEngine.EventSystems;

public class SwipeLook :
    MonoBehaviour,
    IPointerDownHandler,
    IDragHandler
{
    public Transform playerBody;
    public Camera playerCamera;

    public float sensitivity = 0.15f;

    private Vector2 lastPos;
    private float pitch;

    public void OnPointerDown(
        PointerEventData eventData)
    {
        lastPos = eventData.position;
    }

    public void OnDrag(
        PointerEventData eventData)
    {
        Vector2 delta =
            eventData.position - lastPos;

        playerBody.Rotate(
            Vector3.up *
            delta.x *
            sensitivity);

        pitch -=
            delta.y *
            sensitivity;

        pitch =
            Mathf.Clamp(
                pitch,
                -80f,
                80f);

        playerCamera.transform.localRotation =
            Quaternion.Euler(
                pitch,
                0f,
                0f);

        lastPos =
            eventData.position;
    }
}