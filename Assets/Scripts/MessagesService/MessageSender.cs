using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using Zenject;

public class MessageSender : MonoBehaviour
{
    [Inject] IMessagesService _messagesService;
    private float _timeout = 5;    
    private float _currentTime = 5;
    
    private void Update()
    {
        if (!NetworkClient.active && NetworkServer.active || NetworkClient.active && NetworkServer.active)
        {
            if (_currentTime >= _timeout)
            {
                _messagesService.SendMessage("Hi", "Welcome to our server!");
                _messagesService.SendMessage("Sub2", "Ohoho!!! It was sub2");
                _currentTime = 0f;
            }

            _currentTime += Time.deltaTime;
        }
        
    }
}
