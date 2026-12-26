using UnityEngine;
using Game.Animations;
using Game.Data;
using Game.Core;

namespace Game.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerBrain : MonoBehaviour
    {
        [SerializeField] private AnimationsControllerDataSo _data;

        PlayerDirectionController _directionController;
        AnimationsController _animationsController;

        private void Awake()
        {
            _directionController = new PlayerDirectionController(this.transform);
            _animationsController = new AnimationsController(_data, GetComponentInChildren<Animator>());
        }

        private void Update()
        {
            _directionController.Tick();

            _animationsController.ChangeAnimation((AnimationStateType.GunIdle, _directionController.CurrentDirection));
        }
    }

}
