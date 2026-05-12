using UnityEngine;
using Mirror;
using Zenject;
using TMPro;

public class NetManager : NetworkManager
{
    [Inject] private IMessagesService _messagesService;
    [Inject] private IMessageHandler _messageHandler;

    [SerializeField] private UIHolder _uIHolder;
    public override void OnStartServer()
    {
        base.OnStartServer();
        NetworkServer.RegisterHandler<SubscribeData>(HandleSubscribeMessage);
    }

    public override void OnServerConnect(NetworkConnectionToClient conn)
    {
        base.OnServerConnect(conn);        
        PrintMessage("Client connected: " + conn);
    }

    public override void OnClientConnect()
    {
        base.OnClientConnect();
        
        _messageHandler.Init(_uIHolder);
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        base.OnServerDisconnect(conn);
        
        PrintMessage("Client disconnected: " + conn);

        _messagesService.UnsubscribeToAllMessages(conn);
    }

    public void HandleSubscribeMessage(NetworkConnectionToClient conn, SubscribeData message)
    {
        if (message.Command == eSubscribeCommand.Subscribe)
            _messagesService.SubscribeToMessages(message.MessageType, conn);
        else
            _messagesService.UnsubscribeFromMessages(message.MessageType, conn);
    }

    private void PrintMessage(string message)
    {
        
        Debug.Log(message);
        _uIHolder.DebugPanel.text += message + "\n";
    }
    
}
