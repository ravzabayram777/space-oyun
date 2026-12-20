public class FireCommand : ICommand
{
    private readonly PlayerController _playerController;

    public FireCommand(PlayerController playerController)
    {
        _playerController = playerController;
    }

    public void Execute()
    {
        _playerController.RequestFire();
    }
}