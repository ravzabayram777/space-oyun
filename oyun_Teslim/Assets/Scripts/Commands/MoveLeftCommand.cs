public class MoveLeftCommand : ICommand
{
    private readonly PlayerController _playerController;

    public MoveLeftCommand(PlayerController playerController)
    {
        _playerController = playerController;
    }

    public void Execute()
    {
        _playerController.Move(-1f);
    }
}