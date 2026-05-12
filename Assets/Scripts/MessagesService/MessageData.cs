using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public struct MessageData : NetworkMessage
{
    public string MessageType;
    public string Message;
}
