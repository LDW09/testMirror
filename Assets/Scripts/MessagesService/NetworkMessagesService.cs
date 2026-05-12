using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Mirror;

public class NetworkMessagesService : IMessagesService, IInitializable, IDisposable
{   
    private  Dictionary<string,List<NetworkConnection>> _messagesListeners = new Dictionary<string,List<NetworkConnection>>();
    public void Initialize()
    {
        Debug.Log("Network messages services initialized");    
    }

    public void Dispose()
    {
        _messagesListeners.Clear();
    }

    public void SendMessage(string messageType, string message)
    {
        if (_messagesListeners.TryGetValue(messageType, out List<NetworkConnection> listeners)) 
        {
            listeners.ForEach(listener => listener.Send(new MessageData() { MessageType = messageType, Message = message }));            
        }
    }

    public void SubscribeToMessages(string messageType, NetworkConnection listener)
    {
        if (_messagesListeners.TryGetValue(messageType, out List<NetworkConnection> listeners))
        {
            listeners.Add(listener);
        }
        else
        {
            var newListeners = new List<NetworkConnection>();
            newListeners.Add(listener);
            _messagesListeners.Add(messageType, newListeners);
        }
    }

    public void SubscribeToMessages<T>(SubscribeData sd, Action<T> callback) where T: struct, NetworkMessage
    {
        NetworkClient.RegisterHandler<T>(callback);
        NetworkClient.Send(sd);
        
    }

    public void UnsubscribeFromMessages<T>(string messageType) where T : struct, NetworkMessage
    {        
        SubscribeData sd = new SubscribeData() { Command = eSubscribeCommand.Unsubscribe, MessageType = messageType};
        NetworkClient.Send(sd);

    }

    public void UnsubscribeFromMessages(string messageType, NetworkConnection listener)
    {
        if (_messagesListeners.TryGetValue(messageType, out List<NetworkConnection> listeners))
        {
           if(listeners.Contains(listener)) listeners.Remove(listener);
        }
    }

    public void UnsubscribeToAllMessages(NetworkConnection listener)
    {
        foreach (var item in _messagesListeners)
        {
            if (item.Value.Contains(listener))
                item.Value.Remove(listener);
        }
    }
}
