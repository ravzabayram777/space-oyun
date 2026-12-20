public class MoveRightCommand : ICommand
{
    private readonly PlayerController _playerController;

    public MoveRightCommand(PlayerController playerController)
    {
        _playerController = playerController;
    }

    public void Execute()
    {
        _playerController.Move(1f);
    }
}