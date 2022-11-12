namespace MMXOnline;

public interface GameObject
{
	string name { get; set; }

	Collider collider { get; }

	Collider triggerCollider { get; }

	void onStart();

	void preUpdate();

	void update();

	void postUpdate();

	void render(float x, float y);

	void onCollision(CollideData other);

	void netUpdate();
}
