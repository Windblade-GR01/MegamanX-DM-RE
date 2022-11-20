namespace MMXOnline;

public class HunterState {
	public string sprite;
	public string airSprite = null;
	public string groundSprite = null;
	public Hunter hunter;
	public float stateTime;
	public Player player => hunter?.player;
	public bool ctrl = false;
	public bool ctrlAlt = false;

	public HunterState() {

	}

	public virtual void preUpdate() {

	}

	public virtual void update() {
		if (Global.crystalSlow == 1) {
			stateTime += 0.75f;
		} else if (Global.crystalSlow == 2) {
			stateTime += 0.5f;
		} else {
			stateTime += 1;
		}
		airTrasition();
	}

	public virtual void postUpdate() {

	}

	public virtual void airTrasition() {
		if (airSprite != null && !hunter.grounded && sprite != airSprite) {
			sprite = airSprite;
			hunter.changeSprite(sprite, false);
		} else if (groundSprite != null && hunter.grounded && sprite != groundSprite) {
			sprite = groundSprite;
			hunter.changeSprite(sprite, false);
		}
	}

	public virtual void onExit(HunterState newState) {

	}

	public virtual void onEnter(HunterState oldState) {
		if (sprite != null) hunter.changeSprite(sprite, true);
	}
}