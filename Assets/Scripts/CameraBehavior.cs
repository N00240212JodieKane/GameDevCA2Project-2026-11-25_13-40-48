using UnityEngine;

public class CameraBehavior : MonoBehaviour
{
    public Vector3 CamOffSet = new Vector3(0f, 1.2f, -2.6f);

    private Transform _target;

    void Start()
{
    GameObject player = GameObject.Find("Player");

    if (player != null)
    {
        _target = player.transform;
    }
    else
    {
        Debug.LogError("Player object not found!");
    }
}

void LateUpdate()
{
    if (_target == null) return;

    transform.position = _target.TransformPoint(CamOffSet);
    transform.LookAt(_target);
}
}

