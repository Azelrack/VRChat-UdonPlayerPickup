
using System;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common;

namespace Azelrack.PlayerPickup
{
    public class PickupTarget : UdonSharpBehaviour
    {
        #region Fields

        private VRCPlayerApi _grabber;
        private bool _isThrown = false;
        private Vector3 _releaseVelocity;
        private Vector3 _offset;

        #endregion

        #region Properties

        [SerializeField] private PickupCommonConfig _pickupCommonConfig;

        [Header("--- Grab Settings ---")]
        [Tooltip("Speed at which grabbed player will move toward his grabber's limb.")]
        [SerializeField] private float _followBoneSpeed = 20f;

        [Header("--- Debug (do not use unless you understand what it does) ---")]
        [Tooltip("Will automatically follow the current BoneToFollow of the next player that joins.")]
        [SerializeField] private bool _debugMode = false;

        [Tooltip("Exposed only for debug purposes.")]
        [SerializeField] private HumanBodyBones _boneToFollow;

        private VRCPlayerApi LocalPlayer => Networking.LocalPlayer;
        private Vector3 PlayerPosition => LocalPlayer.GetBonePosition(HumanBodyBones.Hips);
        private bool AllowMoveToGetFree => _pickupCommonConfig.AllowMoveToGetFree;
        private float GetFreeThreshold => Mathf.Clamp(_pickupCommonConfig.GetFreeThreshold, 0, 1);
        private bool AllowStealingFromGrab => _pickupCommonConfig.AllowStealingFromGrab;

        #endregion

        #region Unity Messages

        private void FixedUpdate()
        {
            // Fixed velocity following the grabber's limb.
            if (_grabber != null)
            {
                var grabberBonePosition = _grabber.GetBonePosition(_boneToFollow);
                var direction = grabberBonePosition - PlayerPosition - _offset;
                var distanceToBone = Vector3.Distance(grabberBonePosition, PlayerPosition);

                // Limit the speed multiplicator, to avoid crazy follow speed that will inevitably create movement stutter
                var pow = (float)Math.Pow(distanceToBone, 0.4f);
                pow = Math.Max(1, pow);
                LocalPlayer.SetVelocity(_followBoneSpeed * direction * pow);
            }
            // Boosted velocity when grabber releases the target
            else if (_isThrown)
            {
                LocalPlayer.SetVelocity(_releaseVelocity);
                _isThrown = false;
                TryPublishDebug("Grab released and player is now being thrown.");
            }
        }

        private void OnDisable()
        {
            _grabber = null;
            _isThrown = false;
            TryPublishDebug("Pickup Target Disabled");
        }

        #endregion

        #region Udon Methods

        public override void OnPlayerJoined(VRCPlayerApi player)
        {
            base.OnPlayerJoined(player);
            if (_debugMode && !player.isLocal)
            {
                _grabber = player;
                _boneToFollow = HumanBodyBones.LeftHand;
            }
        }

        public override void OnPlayerLeft(VRCPlayerApi player)
        {
            if (_grabber == player)
                _grabber = null;
        }

        public override void InputMoveHorizontal(float value, UdonInputEventArgs args)
        {
            TryToGetFree(value);
        }

        public override void InputMoveVertical(float value, UdonInputEventArgs args)
        {
            TryToGetFree(value);
        }

        #endregion

        private void TryPublishDebug(string message) => _pickupCommonConfig._TryPublishDebug(message);

        [NetworkCallable]
        public void GetGrabbed(int playerGrabbed, int grabberID, int boneToFollow, Vector3 offset)
        {
            if (playerGrabbed != Networking.LocalPlayer.playerId)
                return;

            // Only allow to "steal" from the same player grab, if stealing is not allowed
            if (!AllowStealingFromGrab && _grabber != null && grabberID != _grabber.playerId)
                return;

            _grabber = VRCPlayerApi.GetPlayerById(grabberID);
            _boneToFollow = (HumanBodyBones)boneToFollow;
            _offset = offset;

            TryPublishDebug($"Player is getting grabbed by #{grabberID}'s {(HumanBodyBones)boneToFollow}");
        }

        [NetworkCallable]
        public void GetReleased(int playerToRelease, int grabberID, int boneToFollow, Vector3 releaseVelocity)
        {
            // As a player could have been stolent from its initial grabber,
            // it's important to check current _grabber matches as PickupGrabber is not aware of that.
            if (playerToRelease != LocalPlayer.playerId
                || _grabber == null
                || grabberID != _grabber.playerId
                || boneToFollow != (int)_boneToFollow)
                return;

            _grabber = null;
            _isThrown = true;
            _releaseVelocity = releaseVelocity * 2; // Exagerate a little bit the throw force
            TryPublishDebug($"#{grabberID} released player from grab, applying release velocity: {_releaseVelocity}");
        }

        #region Move to Get Free

        /// <summary>
        /// Defines if a movement intensity will break the player's being grabbed.
        /// </summary>
        private void TryToGetFree(float movementIntensity)
        {
            if (AllowMoveToGetFree && _grabber != null && Mathf.Abs(movementIntensity) >= GetFreeThreshold)
            {
                TryPublishDebug($"Player got out of grab themselves.");
                _grabber = null;
            }
        }

        #endregion
    }
}