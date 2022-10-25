namespace MMXOnline;

public class HunterState {
	public string sprite;
	public Hunter hunter;
	public float stateTime;
	public Player player => hunter?.player;
	public bool ctrl = false;

	public HunterState() {

	}

	public virtual void preUpdate() {

	}

	public virtual void update() {
		stateTime += Global.spf * 60.0f;
		airTrasition();
	}

	public virtual void postUpdate() {

	}

	public virtual void airTrasition() {

	}

	public virtual void onExit(HunterState newState) {

	}

	public virtual void onEnter(HunterState oldState) {
		if (sprite != null) hunter.changeSprite(sprite, true);
	}
}