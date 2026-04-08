using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputAssetControll : NetworkBehaviour
{
    public InputActionAsset inputActions;
    private InputAction moveAction;
    //
    // public override void OnNetworkSpawn()
    // {
    //     if (inputActions == null) return;
    //     
    //     inputActions = Instantiate(inputActions);
    //
    //     if (IsOwner) inputActions.FindActionMap("Player", true).Enable();
    //     else inputActions.FindActionMap("Player", true).Disable();
    //     
    //     moveAction = inputActions.FindAction("Move");
    //     if (moveAction == null) return;
    //     
    //     moveAction.Enable();
    // }
}
