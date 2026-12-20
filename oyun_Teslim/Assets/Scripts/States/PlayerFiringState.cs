using UnityEngine;

public class PlayerFiringState : IPlayerState
{
    private readonly PlayerController _player;
    private float _stateTimer;

    public PlayerFiringState(PlayerController player)
    {
        _player = player;
    }

    public void Enter()
    {
        _player.SetSprite(_player.FiringSprite);
        _stateTimer = _player.FiringStateDuration;
        _player.ConsumeFireRequest();
        _player.TriggerWeaponFire();
    }

    public void Update()
    {
        // Ateş komutu tekrar tetiklenirse süreyi yenile ve yeni mermi klonla
        if (_player.IsFiringRequested)
        {
            _stateTimer = _player.FiringStateDuration;
            _player.ConsumeFireRequest();
            _player.TriggerWeaponFire();
        }

        _stateTimer -= Time.deltaTime;

        if (_stateTimer <= 0f)
        {
            _player.StateMachine.ChangeState(_player.NormalState);
        }
    }

    public void Exit() { }
}