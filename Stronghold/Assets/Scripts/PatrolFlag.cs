using UnityEngine;
using UnityEngine.EventSystems;

public class PatrolFlag : MonoBehaviour
{
    private Camera mainCamera;

    private bool isDragging;
    private Vector3 dragOffset;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector3 mousePosition = GetMouseWorldPosition();
            Collider2D hit = GetComponent<Collider2D>();

            if (hit != null && hit.OverlapPoint(mousePosition))
            {
                isDragging = true;
                dragOffset = transform.position - mousePosition;
            }
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            transform.position = GetMouseWorldPosition() + dragOffset;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 position = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0f;
        return position;
    }
}
