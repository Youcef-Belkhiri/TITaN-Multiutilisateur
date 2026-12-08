using UnityEngine;
using Unity.Netcode;

public class CartonSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject cartonPrefab;
    [SerializeField] private Transform spawnPoint;


    public void Test()
    {
        
    }
    public void SpawnCarton()
    {
        if (!IsSpawned)
            return;

        SpawnCartonRpc();
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SpawnCartonRpc()
    {
        GameObject carton = Instantiate(
            cartonPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        carton.GetComponent<NetworkObject>().Spawn();
    }
    
    
    
    
    
    public void TestRPC()
    {
        Debug.Log("[CLIENT] TestRPC() called!");
        Debug.Log("[CLIENT] IsSpawned: " + IsSpawned);
        Debug.Log("[CLIENT] IsClient: " + IsClient);
        Debug.Log("[CLIENT] IsServer: " + IsServer);

        if (!IsSpawned)
        {
            Debug.LogError("[CLIENT] Object is NOT spawned! RPC cancelled.");
            return;
        }

        Debug.Log("[CLIENT] Sending RPC to server...");

        TestRPCRpc();
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void TestRPCRpc(RpcParams rpcParams = default)
    {
        Debug.Log("================================");
        Debug.Log("[SERVER] RPC RECEIVED SUCCESSFULLY!");
        Debug.Log("[SERVER] Sender Client ID: " +
                  rpcParams.Receive.SenderClientId);
        Debug.Log("[SERVER] IsServer: " + IsServer);
        Debug.Log("================================");
    }
}