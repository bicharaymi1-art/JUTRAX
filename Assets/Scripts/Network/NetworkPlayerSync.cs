using UnityEngine;

public class NetworkPlayerSync : MonoBehaviour
{
    [Header("Remote Player Interpolation")]
    [SerializeField] private bool isLocalPlayer = true;
    [SerializeField] private float positionLerpSpeed = 14f;
    [SerializeField] private float rotationLerpSpeed = 14f;

    private Vector3 targetNetworkPos;
    private Quaternion targetNetworkRot;
    private float targetMoveSpeed;
    private Animator animator;

    public bool IsLocalPlayer => isLocalPlayer;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        targetNetworkPos = transform.position;
        targetNetworkRot = transform.rotation;
    }

    public void SetAsRemotePlayer()
    {
        isLocalPlayer = false;
        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        MobileInputBridge mib = GetComponent<MobileInputBridge>();
        if (mib != null) mib.enabled = false;
    }

    public void ReceiveNetworkState(Vector3 pos, Quaternion rot, float speed)
    {
        targetNetworkPos = pos;
        targetNetworkRot = rot;
        targetMoveSpeed = speed;
    }

    private void Update()
    {
        if (isLocalPlayer) return;

        transform.position = Vector3.Lerp(transform.position, targetNetworkPos, Time.deltaTime * positionLerpSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetNetworkRot, Time.deltaTime * rotationLerpSpeed);

        if (animator != null)
            animator.SetFloat("Speed", targetMoveSpeed);
    }
}
