using UnityEngine;

namespace FPRunner
{
	public class PlayerInputMovement
	{
		public PlayerInputMovement(Movement movement)
		{
			_movement = movement;

			speedModifiers = new Modifiers();
		}

		private readonly Movement _movement;

		public readonly Modifiers speedModifiers;

		public void Move(Vector3 moveDelta)
		{
            _movement.Move(moveDelta * speedModifiers.CurrentModifier);
		}
	} 
}