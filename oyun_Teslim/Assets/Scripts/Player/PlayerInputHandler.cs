using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerInputHandler : MonoBehaviour
{
    [Header("Varsayılan Hareket Tuşları")]
    [SerializeField] private KeyCode moveLeftKey = KeyCode.A;
    [SerializeField] private KeyCode moveRightKey = KeyCode.D;

    [Header("Varsayılan Aksiyon Tuşları")]
    [SerializeField] private KeyCode fireKey = KeyCode.Space;

    // Önbelleğe alınan referans
    private PlayerController _playerController;

    private Dictionary<KeyCode, ICommand> _continuousCommands;
    private Dictionary<KeyCode, ICommand> _singlePressCommands;

    private ICommand _moveLeftCommand;
    private ICommand _moveRightCommand;
    private ICommand _fireCommand;

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _continuousCommands = new Dictionary<KeyCode, ICommand>();
        _singlePressCommands = new Dictionary<KeyCode, ICommand>();
    }

    private void Start()
    {
        _moveLeftCommand = new MoveLeftCommand(_playerController);
        _moveRightCommand = new MoveRightCommand(_playerController);
        _fireCommand = new FireCommand(_playerController);

        BindContinuousCommand(moveLeftKey, _moveLeftCommand);
        BindContinuousCommand(moveRightKey, _moveRightCommand);
        BindSinglePressCommand(fireKey, _fireCommand);
    }

    private void Update()
    {
        foreach (KeyValuePair<KeyCode, ICommand> binding in _continuousCommands)
        {
            if (Input.GetKey(binding.Key))
            {
                binding.Value.Execute();
            }
        }

        foreach (KeyValuePair<KeyCode, ICommand> binding in _singlePressCommands)
        {
            if (Input.GetKeyDown(binding.Key))
            {
                binding.Value.Execute();
            }
        }
    }

    public void BindContinuousCommand(KeyCode key, ICommand command)
    {
        _continuousCommands[key] = command;
    }

    public void BindSinglePressCommand(KeyCode key, ICommand command)
    {
        _singlePressCommands[key] = command;
    }

    public void RebindMoveLeftKey(KeyCode newKey)
    {
        _continuousCommands.Remove(moveLeftKey);
        moveLeftKey = newKey;
        BindContinuousCommand(moveLeftKey, _moveLeftCommand);
    }

    public void RebindMoveRightKey(KeyCode newKey)
    {
        _continuousCommands.Remove(moveRightKey);
        moveRightKey = newKey;
        BindContinuousCommand(moveRightKey, _moveRightCommand);
    }

    public void RebindFireKey(KeyCode newKey)
    {
        _singlePressCommands.Remove(fireKey);
        fireKey = newKey;
        BindSinglePressCommand(fireKey, _fireCommand);
    }
}