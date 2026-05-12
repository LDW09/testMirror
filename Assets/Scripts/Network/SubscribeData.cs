using Mirror;
public struct SubscribeData : NetworkMessage
{
    public eSubscribeCommand Command;
    public string MessageType;
}
