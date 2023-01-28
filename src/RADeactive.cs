namespace MMXOnline;

public class RADeactive : RideArmorState
{
	public RADeactive(string transitionSprite = "ridearmor_deactivating")
		: base("ridearmor_deactive", "", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		if (rideArmor.character != null)
		{
			rideArmor.character.changeState(new Fall(), forceChange: true);
			rideArmor.removeCharacter();
		}
		rideArmor.consecutiveJumpTimeout = 0f;
		rideArmor.consecutiveJump = 0;
	}

	public override void onExit(RideArmorState newState) {
		base.onExit(newState);
		rideArmor.manualDisabled = false;
	}
}
