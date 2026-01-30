using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class ServerMovementInput : NetworkBehaviour
{
    private Movement movement;
    [SerializeField] private InputActionAsset inputActions;

    private InputAction _move;
    private Rigidbody2D _rb;

    private Vector2 _serverMoveInput;

    private InputActionAsset actionsInstance;
    private NetworkPlayerRespawn respawn;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<Movement>();
        respawn = GetComponent<NetworkPlayerRespawn>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }
        
        actionsInstance = Instantiate(inputActions);
        var map = actionsInstance.FindActionMap("Player", true);
        map.Enable();
        _move = actionsInstance.FindAction("Move", true);
        // _move.Enable();
    }

    private void Update()
    {
        if (!IsOwner) return;
        if (respawn != null && !respawn.IsAlive.Value) return;
        if (_move == null) return;

        var v = _move.ReadValue<Vector2>();
        // SubmitMoveServerRpc(v);
        if (IsServer)
        {
            // Host: apply directly (bypasses RPC overhead)
            movement.ServerSetMoveInput(v);
        }
        else
        {
            // Client: RPC to server
            SubmitMoveServerRpc(v);
        }
    }

    [ServerRpc]
    private void SubmitMoveServerRpc(Vector2 move)
    {
        // store on the Movement motor (server-side)
        if (movement != null)
            movement.ServerSetMoveInput(move);
    }
    
    

    private void FixedUpdate()
    {
        if (!IsServer) return;
    }
}