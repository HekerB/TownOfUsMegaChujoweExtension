using Reactor.Utilities.Attributes;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TouMegaChujoweExtension.Modules;

[RegisterInIl2Cpp]
public sealed class InverterCameraBehaviour(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const float RotateSpeed = 8f;
    private static InverterCameraBehaviour? active;

    private float targetZ;
    private bool resetting;

    public static void Apply()
    {
        if (MeetingHud.Instance != null || ExileController.Instance != null)
        {
            return;
        }

        var camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        var behaviour = camera.GetComponent<InverterCameraBehaviour>()
            ?? camera.gameObject.AddComponent<InverterCameraBehaviour>();

        active = behaviour;
        behaviour.targetZ = 180f;
        behaviour.resetting = false;
    }

    public static void ResetCamera()
    {
        if (MeetingHud.Instance != null || ExileController.Instance != null)
        {
            ResetCameraImmediate();
            return;
        }

        var camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        active ??= camera.GetComponent<InverterCameraBehaviour>();
        if (active == null)
        {
            var euler = camera.transform.localEulerAngles;
            camera.transform.localEulerAngles = new Vector3(euler.x, euler.y, 0f);
            return;
        }

        active.targetZ = 0f;
        active.resetting = true;
    }

    public static void ResetCameraImmediate()
    {
        var camera = Camera.main;
        if (camera != null)
        {
            var euler = camera.transform.localEulerAngles;
            camera.transform.localEulerAngles = new Vector3(euler.x, euler.y, 0f);
            active ??= camera.GetComponent<InverterCameraBehaviour>();
        }

        if (active != null)
        {
            var instance = active;
            active = null;
            Object.Destroy(instance);
        }
    }

    private void Update()
    {
        if (MeetingHud.Instance != null || ExileController.Instance != null)
        {
            ResetCameraImmediate();
            return;
        }

        var euler = transform.localEulerAngles;
        var z = Mathf.LerpAngle(euler.z, targetZ, Time.deltaTime * RotateSpeed);
        transform.localEulerAngles = new Vector3(euler.x, euler.y, z);

        if (!resetting || Mathf.Abs(Mathf.DeltaAngle(z, 0f)) >= 0.5f)
        {
            return;
        }

        transform.localEulerAngles = new Vector3(euler.x, euler.y, 0f);
        ClearActive(this);
        Object.Destroy(this);
    }

    private static void ClearActive(InverterCameraBehaviour instance)
    {
        if (active == instance)
        {
            active = null;
        }
    }

    private void OnDestroy()
    {
        ClearActive(this);

        var camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        var euler = camera.transform.localEulerAngles;
        camera.transform.localEulerAngles = new Vector3(euler.x, euler.y, 0f);
    }
}
