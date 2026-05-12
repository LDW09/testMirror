using UnityEngine;
using Mirror;
using Zenject;
using TMPro;
using System;

public class MessageHandler : IMessageHandler, IDisposable
{
    [Inject] IMessagesService _messagesService;
    private UIHolder _uIHolder;


    public void Init(UIHolder ui)
    {
        _uIHolder = ui;
        _uIHolder.Sub2Button.onClick.AddListener(Sub2);
        _uIHolder.UnSub2Button.onClick.AddListener(UnSub2);


        if (NetworkClient.active && !NetworkServer.active || NetworkClient.active && NetworkServer.active)
        {
            _messagesService.SubscribeToMessages<MessageData>(new SubscribeData() { Command = eSubscribeCommand.Subscribe, MessageType = "Hi" }, HandleMessage);
        }   
    }

    private void UnSub2()
    {
        _messagesService.UnsubscribeFromMessages<MessageData>("Sub2");
    }

    private void Sub2()
    {
        _messagesService.SubscribeToMessages<MessageData>(new SubscribeData() { Command = eSubscribeCommand.Subscribe, MessageType = "Sub2" }, HandleMessage);
    }

    private void HandleMessage(MessageData msg)
    {
        var message = $"Получено сообщение {msg.MessageType} : {msg.Message}";
        Debug.Log(message);
        _uIHolder.DebugPanel.text += message + "\n";
    }

    public void Dispose()
    {
        _uIHolder.Sub2Button.onClick.RemoveListener(Sub2);
        _uIHolder.UnSub2Button.onClick.RemoveListener(UnSub2);
    }
}
