using Zenject;

public class ServicesInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<NetworkMessagesService>().AsSingle();
        Container.BindInterfacesTo<MessageHandler>().AsSingle();
    }
}
