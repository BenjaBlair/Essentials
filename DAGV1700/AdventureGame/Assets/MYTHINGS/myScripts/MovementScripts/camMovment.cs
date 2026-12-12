using UnityEngine;
using System.Collections;

public class camMovment : MonoBehaviour
{
    public Transform target;
    public float smoothTime; // smaller = slower follow
    public Vector3 offset;

    private float backUpSpeed;
    private Vector3 backUpOffset;

    private Coroutine prevShakeRoutine;

    private void Awake()
    {
        backUpSpeed = smoothTime;
        backUpOffset = offset;
    }

    private void LateUpdate()
    {
        Vector3 targetPos = target.position + offset;
        Vector3 followPos = Vector3.Lerp(transform.position, targetPos, smoothTime);
        transform.position = followPos;
    }

    public void ResetCamOffset()
    {
        smoothTime = backUpSpeed;
        offset = backUpOffset;
    }

    public void QuickShake() // save prev offset and smooth time then set smooth time to 1 and randomly change offset for short duration
    {
        if (!GameManager.Instance.isPaused && !GameManager.Instance.inEvent)
        {
            if (prevShakeRoutine != null)
            {
                StopCoroutine(prevShakeRoutine);
            }

            prevShakeRoutine = StartCoroutine(CameraShake());
        }
    }

    IEnumerator CameraShake()
    {
        smoothTime = 0.25f;
        int i = 0;
        while (i != 6)
        {
            i++;
            offset += new Vector3(
            Random.Range(-0.075f, 0.075f),
            Random.Range(-0.075f, 0.075f),
            -10f //dont change z
            );
            yield return new WaitForSeconds(0.05f);
        }

        if (!GameManager.Instance.isPaused && !GameManager.Instance.inEvent) ResetCamOffset();
    }
}
