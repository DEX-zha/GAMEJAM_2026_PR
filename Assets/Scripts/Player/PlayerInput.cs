using System;
using UnityEngine.InputSystem;

public class PlayerInput : IDisposable
{
    private readonly InputActionMap _map = new InputActionMap("Player");

    public PlayerActions Player { get; }

    public PlayerInput()
    {
        Player = new PlayerActions(_map);
    }

    public void Dispose()
    {
        _map.Dispose();
    }

    public class PlayerActions
    {
        private readonly InputActionMap _map;

        public InputAction Move { get; }
        public InputAction LookAround { get; }
        public InputAction Jump { get; }
        public InputAction Run { get; }
        public InputAction Grab { get; }
        public InputAction Interact { get; }
        public InputAction Hide { get; }
        public InputAction Crouch { get; }

        public PlayerActions(InputActionMap map)
        {
            _map = map;

            Move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            Move.AddBinding("<Gamepad>/leftStick");

            LookAround = map.AddAction("Look Around", InputActionType.PassThrough, expectedControlLayout: "Vector2");
            LookAround.wantsInitialStateCheck = true;
            LookAround.AddBinding("<Mouse>/delta");
            LookAround.AddBinding("<Gamepad>/rightStick");

            Jump = Button(map, "Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth");
            Run = Button(map, "Run", "<Keyboard>/shift");
            Run.AddBinding("<Gamepad>/rightTrigger", interactions: "Hold");
            Grab = Button(map, "Grab", "<Mouse>/leftButton", "<Gamepad>/leftTrigger");
            Interact = Button(map, "Interact", "<Keyboard>/e", "<Gamepad>/buttonWest");
            Hide = Button(map, "Hide", "<Keyboard>/f", "<Gamepad>/buttonNorth");
            Crouch = Button(map, "Crouch", "<Keyboard>/leftCtrl", "<Gamepad>/buttonEast");
        }

        public void Enable() => _map.Enable();

        public void Disable() => _map.Disable();

        public void SetEnabled(bool enabled)
        {
            if (enabled)
                _map.Enable();
            else
                _map.Disable();
        }

        private static InputAction Button(InputActionMap map, string name, params string[] paths)
        {
            InputAction action = map.AddAction(name, InputActionType.Button);
            foreach (string path in paths)
                action.AddBinding(path);
            return action;
        }
    }
}
