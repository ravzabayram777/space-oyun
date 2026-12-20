public class PlayerNormalState : IPlayerState
{
    private readonly PlayerController _player;

    public PlayerNormalState(PlayerController player)
    {
        _player = player;
    }

    public void Enter()
    {
        _player.SetSprite(_player.NormalSprite);
    }

    public void Update()
    {
        if (_player.IsFiringRequested)
        {
            _player.StateMachine.ChangeState(_player.FiringState);
        }
    }

    public void Exit() { }
}