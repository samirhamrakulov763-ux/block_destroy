using UnityEngine;
using UnityEngine.EventSystems;

public class DragRotation : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public Transform playerCenter;
    
    private bool isInteractable;
    private readonly float rotationClamp = 83f;

    public void OnPointerDown(PointerEventData data)
    {
        if (playerCenter == null || CtrGame.Instance == null || CtrGame.Instance.IsLock) return;

        isInteractable = true;
        UpdateRotation(data);
    }

    public void OnDrag(PointerEventData data)
    {
        if (playerCenter == null || CtrGame.Instance?.IsLock == true || !isInteractable) return;

        UpdateRotation(data);
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (playerCenter == null || CtrGame.Instance?.IsLock == true || !isInteractable) return;

        isInteractable = false;
        Player.Instance?.ShotBall();
    }

    private void UpdateRotation(PointerEventData data)
    {
        Vector3 diff = Camera.main.ScreenToWorldPoint(data.position) - playerCenter.position;
        diff.Normalize();
        
        float rot_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
        playerCenter.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(rot_z - 90, -rotationClamp, rotationClamp));
    }
}