using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using System;

public interface IMessagesService
{
    void SendMessage(string messageType, string message);
    void SubscribeToMessages(string messageType, NetworkConnection listener);
    void SubscribeToMessages<T>(SubscribeData sd, Action<T> callback) where T : struct, NetworkMessage;
    void UnsubscribeFromMessages(string messageType, NetworkConnection listener);
    void UnsubscribeFromMessages<T>(string messageType) where T : struct, NetworkMessage;
    void UnsubscribeToAllMessages(NetworkConnection listener);
}
