using Unity.Netcode.Components;

public class ClientNetworkTransform : NetworkTransform
{
    // Esta línea le quita el control exclusivo al servidor y se lo da al cliente
    protected override bool OnIsServerAuthoritative() => false;
}